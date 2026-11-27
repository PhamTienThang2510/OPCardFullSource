using GameProto.Server.Game;
using GameProto.Server.Infrastructure;
using GameProto.Server.Net;
using Microsoft.AspNetCore.StaticFiles;

var builder = WebApplication.CreateBuilder(args);

// ---- Config tables (Configs/*.json) ----
var configDir = builder.Configuration["Game:ConfigDir"]
                ?? ConfigLoader.FindConfigDirectory(builder.Environment.ContentRootPath)
                ?? ConfigLoader.FindConfigDirectory(AppContext.BaseDirectory)
                ?? throw new InvalidOperationException("Configs/ not found; set Game:ConfigDir");
builder.Services.AddSingleton(_ => ConfigLoader.LoadFromDirectory(configDir));

// ---- SQLite ----
var dbPath = builder.Configuration["Game:DbPath"] ?? Path.Combine(builder.Environment.ContentRootPath, "data", "game.db");
builder.Services.AddSingleton(_ =>
{
    var db = new Database(dbPath);
    db.Migrate();
    return db;
});

builder.Services.AddSingleton<IGameRandom, CryptoGameRandom>();
builder.Services.AddSingleton<GameService>();
builder.Services.AddSingleton<WebSocketGateway>();

var app = builder.Build();

// Fail fast on bad config / DB at startup rather than on the first request.
var cfg = app.Services.GetRequiredService<GameProto.Core.Config.GameConfig>();
app.Services.GetRequiredService<Database>();
app.Logger.LogInformation("Loaded config from {Dir}: {Heroes} heroes, {Stages} stages. DB: {Db}",
    configDir, cfg.HeroList.Count, cfg.StageList.Count, dbPath);

// ---- WebSocket endpoint /ws ----
var wsOptions = new WebSocketOptions { KeepAliveInterval = TimeSpan.FromSeconds(30) };
foreach (var origin in app.Configuration.GetSection("Game:AllowedOrigins").Get<string[]>() ?? [])
    wsOptions.AllowedOrigins.Add(origin);
app.UseWebSockets(wsOptions);

app.Map("/ws", async (HttpContext ctx, WebSocketGateway gateway) =>
{
    if (!ctx.WebSockets.IsWebSocketRequest)
    {
        ctx.Response.StatusCode = StatusCodes.Status400BadRequest;
        return;
    }
    using var socket = await ctx.WebSockets.AcceptWebSocketAsync();
    await gateway.RunAsync(socket, ctx.RequestAborted);
});

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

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

app.Run();

public partial class Program;
