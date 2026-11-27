using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using GameProto.Core.Protocol;
using GameProto.Server.Game;

namespace GameProto.Server.Net;

/// <summary>
/// One loop per WebSocket connection: read a JSON envelope {msgId, seq, code, payload},
/// dispatch to <see cref="GameService"/>, reply with the same msgId and seq (CONTRACT §1).
/// Requests on a connection are handled strictly in order.
/// </summary>
public sealed class WebSocketGateway(GameService service, ILogger<WebSocketGateway> log)
{
    public const int MaxMessageBytes = 64 * 1024;

    public async Task RunAsync(WebSocket socket, CancellationToken ct)
    {
        var session = new Session();
        var buffer = new byte[8 * 1024];
        using var message = new MemoryStream();

        while (socket.State == WebSocketState.Open && !ct.IsCancellationRequested)
        {
            message.SetLength(0);
            WebSocketReceiveResult result;
            do
            {
                try
                {
                    result = await socket.ReceiveAsync(buffer, ct);
                }
                catch (Exception ex) when (ex is WebSocketException or OperationCanceledException)
                {
                    return;
                }

                if (result.MessageType == WebSocketMessageType.Close)
                {
                    await CloseQuietly(socket, WebSocketCloseStatus.NormalClosure, "bye");
                    return;
                }
                message.Write(buffer, 0, result.Count);
                if (message.Length > MaxMessageBytes)
                {
                    await CloseQuietly(socket, WebSocketCloseStatus.MessageTooBig, "message too big");
                    return;
                }
            } while (!result.EndOfMessage);

            var reply = Process(session, message.GetBuffer().AsSpan(0, (int)message.Length));
            try
            {
                await socket.SendAsync(reply, WebSocketMessageType.Text, true, ct);
            }
            catch (Exception ex) when (ex is WebSocketException or OperationCanceledException)
            {
                return;
            }
        }
    }

    /// <summary>Turns one raw request into one raw response. Public for tests.</summary>
    public byte[] Process(Session session, ReadOnlySpan<byte> raw)
    {
        int msgId = 0, seq = 0;
        try
        {
            using var doc = JsonDocument.Parse(raw.ToArray());
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object ||
                !root.TryGetProperty("msgId", out var msgIdEl) || msgIdEl.ValueKind != JsonValueKind.Number ||
                !msgIdEl.TryGetInt32(out msgId))
                return Encode(0, 0, ErrorCodes.InvalidParams, new ErrorPayload { Message = "Envelope needs an integer msgId" });

            if (root.TryGetProperty("seq", out var seqEl) && seqEl.ValueKind == JsonValueKind.Number) seqEl.TryGetInt32(out seq);
            root.TryGetProperty("payload", out var payload);

            var result = service.Handle(session, msgId, payload);
            return Encode(msgId, seq, ErrorCodes.Ok, result);
        }
        catch (JsonException)
        {
            return Encode(msgId, seq, ErrorCodes.InvalidParams, new ErrorPayload { Message = "Malformed JSON" });
        }
        catch (GameException ex)
        {
            return Encode(msgId, seq, ex.Code, new ErrorPayload { Message = ex.Message });
        }
        catch (Exception ex)
        {
            log.LogError(ex, "Unhandled error for msgId {MsgId}", msgId);
            return Encode(msgId, seq, ErrorCodes.InternalError, new ErrorPayload { Message = "Internal server error" });
        }
    }

    private static byte[] Encode(int msgId, int seq, int code, object payload)
    {
        var envelope = new Dictionary<string, object> { ["msgId"] = msgId, ["seq"] = seq, ["code"] = code, ["payload"] = payload };
        return JsonSerializer.SerializeToUtf8Bytes<object>(envelope, GameService.Json);
    }

    private static async Task CloseQuietly(WebSocket socket, WebSocketCloseStatus status, string reason)
    {
        try { await socket.CloseAsync(status, reason, CancellationToken.None); } catch { /* peer already gone */ }
    }
}
