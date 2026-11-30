using GameProto.Server.Game;
using GameProto.Server.Infrastructure;
using GameProto.Server.Net;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.StaticFiles;

var builder = WebApplication.CreateBuilder(args);

// ---- Config tables (Configs/*.json) ----
var configDir = builder.Configuration["Game:ConfigDir"]
                ?? ConfigLoader.FindConfigDirectory(builder.Environment.ContentRootPath)
                ?? ConfigLoader.FindConfigDirectory(AppContext.BaseDirectory)
                ?? throw new InvalidOperationException("Configs/ not found; set Game:ConfigDir");
builder.Services.AddSingleton(_ => ConfigLoader.LoadFromDirectory(configDir));

// ---- Database: Game:Db:Provider = sqlite (default, Game:DbPath) | postgres (Game:Db:ConnectionString) ----
builder.Services.AddSingleton(sp =>
{
    var db = Database.FromConfiguration(builder.Configuration, builder.Environment.ContentRootPath);
    db.Migrate(sp.GetRequiredService<GameProto.Core.Config.GameConfig>());
    return db;
});

builder.Services.AddSingleton<IGameRandom, CryptoGameRandom>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<GameService>();
builder.Services.AddSingleton<WebSocketGateway>();
builder.Services.Configure<LimitOptions>(builder.Configuration.GetSection("Game:Limits"));
builder.Services.AddSingleton<ConnectionTracker>();

// Behind a TLS-terminating reverse proxy (nginx, Caddy, a cloud LB): trust X-Forwarded-For/Proto so
// per-IP limits see the real client and the page/wss scheme is right. Off by default.
bool trustProxy = builder.Configuration.GetValue("Game:TrustForwardedHeaders", false);
if (trustProxy)
{
    builder.Services.Configure<ForwardedHeadersOptions>(o =>
    {
        o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
        o.KnownIPNetworks.Clear(); // proxy addresses vary per deployment; restrict at the network level instead
        o.KnownProxies.Clear();
    });
}

var app = builder.Build();
var startedAt = DateTimeOffset.UtcNow;

if (trustProxy) app.UseForwardedHeaders();
// Direct TLS: configure Kestrel:Endpoints:Https (see docs/DEPLOY.md), then optionally redirect http → https.
if (app.Configuration.GetValue("Game:HttpsRedirect", false)) app.UseHttpsRedirection();

// Fail fast on bad config / DB at startup rather than on the first request.
var cfg = app.Services.GetRequiredService<GameProto.Core.Config.GameConfig>();
var database = app.Services.GetRequiredService<Database>();
app.Logger.LogInformation("Loaded config from {Dir}: {Heroes} heroes, {Stages} stages. DB: {Db}",
    configDir, cfg.HeroList.Count, cfg.StageList.Count, database.Describe);

// ---- WebSocket endpoint /ws ----
var wsOptions = new WebSocketOptions { KeepAliveInterval = TimeSpan.FromSeconds(30) };
foreach (var origin in app.Configuration.GetSection("Game:AllowedOrigins").Get<string[]>() ?? [])
    wsOptions.AllowedOrigins.Add(origin);
app.UseWebSockets(wsOptions);

app.Map("/ws", async (HttpContext ctx, WebSocketGateway gateway, ConnectionTracker tracker,
    Microsoft.Extensions.Options.IOptions<LimitOptions> limits, ILogger<WebSocketGateway> log) =>
{
    if (!ctx.WebSockets.IsWebSocketRequest)
    {
        ctx.Response.StatusCode = StatusCodes.Status400BadRequest;
        return;
    }
    var ip = ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    if (!tracker.TryAcquire(ip, limits.Value.MaxConnectionsPerIp))
    {
        log.LogWarning("Refused WebSocket from {Ip}: {Count} connections already open", ip, tracker.For(ip));
        ctx.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        return;
    }
    try
    {
        using var socket = await ctx.WebSockets.AcceptWebSocketAsync();
        await gateway.RunAsync(socket, ctx.RequestAborted, ip);
    }
    finally
    {
        tracker.Release(ip);
    }
});

app.MapGet("/health", (Database db, GameProto.Core.Config.GameConfig config, ConnectionTracker tracker, ILogger<Database> log) =>
{
    try
    {
        db.Ping();
    }
    catch (Exception ex)
    {
        log.LogError(ex, "Health check: database unavailable");
        return Results.Json(new { status = "degraded", db = "error" }, statusCode: StatusCodes.Status503ServiceUnavailable);
    }
    return Results.Ok(new
    {
        status = "ok",
        db = "ok",
        heroes = config.HeroList.Count,
        stages = config.StageList.Count,
        connections = tracker.Total,
        uptimeSeconds = (long)(DateTimeOffset.UtcNow - startedAt).TotalSeconds,
    });
});

// ---- Unity WebGL build (wwwroot/) ----
// Unity emits Build/*.data|.wasm|.js, optionally pre-compressed as .br / .gz.
var types = new FileExtensionContentTypeProvider();
types.Mappings[".data"] = "application/octet-stream";
types.Mappings[".wasm"] = "application/wasm";
types.Mappings[".unityweb"] = "application/octet-stream";
types.Mappings[".br"] = "application/octet-stream";
types.Mappings[".gz"] = "application/octet-stream";

app.UseDefaultFiles();
app.UseStaticFiles(new StaticFileOptions
{
    ContentTypeProvider = types,
    OnPrepareResponse = ctx =>
    {
        var name = ctx.File.Name;
        string? encoding = name.EndsWith(".br", StringComparison.OrdinalIgnoreCase) ? "br"
            : name.EndsWith(".gz", StringComparison.OrdinalIgnoreCase) ? "gzip" : null;
        if (encoding == null) return;
        ctx.Context.Response.Headers.ContentEncoding = encoding;
        var inner = name[..name.LastIndexOf('.')];
        if (types.TryGetContentType(inner, out var innerType)) ctx.Context.Response.ContentType = innerType;
    },
});

// Middleware, not an endpoint: a matched endpoint would make the static file middleware skip "/".
// Runs only when wwwroot has no index.html (no WebGL build yet).
app.Use(async (ctx, next) =>
{
    if (ctx.Request.Path == "/" && ctx.GetEndpoint() == null)
    {
        ctx.Response.ContentType = "text/html; charset=utf-8";
        await ctx.Response.WriteAsync("""
            <!DOCTYPE html>
            <html lang="vi"><head><meta charset="utf-8"><title>Game server</title></head>
            <body>
              <h1>Game server is running</h1>
              <p>No WebGL build in wwwroot/ yet. Build it from Unity: menu GameProto &rarr; Build WebGL into Server wwwroot.</p>
              <p>WebSocket endpoint: <code>/ws</code> &middot; Health: <a href="/health">/health</a></p>
            </body></html>
            """);
        return;
    }
    await next();
});

app.Run();

public partial class Program;
