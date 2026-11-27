#if !UNITY_WEBGL || UNITY_EDITOR
using System;
using System.IO;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Game.Client.Network
{
    /// <summary>Editor / Standalone transport on System.Net.WebSockets. Not compiled for WebGL players.</summary>
    public sealed class ClientWsTransport : QueuedTransport
    {
        private ClientWebSocket _socket;
        private CancellationTokenSource _cts;
        private Task _sendChain = Task.CompletedTask;
        private readonly object _sendLock = new object();
        private volatile int _generation; // events from a socket that was replaced or closed are dropped

        public override void Connect(string url)
        {
            Close();
            _socket = new ClientWebSocket();
            _cts = new CancellationTokenSource();
            _ = RunAsync(_socket, new Uri(url), _cts.Token, _generation);
        }

        private async Task RunAsync(ClientWebSocket socket, Uri uri, CancellationToken ct, int generation)
        {
            void Emit(WsEventKind kind, string data = null)
            {
                if (generation == _generation) Enqueue(kind, data);
            }

            try
            {
                await socket.ConnectAsync(uri, ct).ConfigureAwait(false);
                Emit(WsEventKind.Open);

                var buffer = new byte[16 * 1024];
                using (var message = new MemoryStream())
                {
                    while (socket.State == WebSocketState.Open && !ct.IsCancellationRequested)
                    {
                        message.SetLength(0);
                        WebSocketReceiveResult result;
                        do
                        {
                            result = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), ct).ConfigureAwait(false);
                            if (result.MessageType == WebSocketMessageType.Close)
                            {
                                Emit(WsEventKind.Closed, ((int?)result.CloseStatus)?.ToString() ?? "1000");
                                return;
                            }
                            message.Write(buffer, 0, result.Count);
                        } while (!result.EndOfMessage);

                        Emit(WsEventKind.Message, Encoding.UTF8.GetString(message.GetBuffer(), 0, (int)message.Length));
                    }
                }
                Emit(WsEventKind.Closed, "1000");
            }
            catch (Exception ex)
            {
                if (!ct.IsCancellationRequested) Emit(WsEventKind.Error, ex.Message);
                Emit(WsEventKind.Closed, "1006");
            }
        }

        public override void Send(string text)
        {
            var socket = _socket;
            var ct = _cts?.Token ?? CancellationToken.None;
            if (socket == null || socket.State != WebSocketState.Open) return;
            var bytes = new ArraySegment<byte>(Encoding.UTF8.GetBytes(text));
            lock (_sendLock)
            {
                // ClientWebSocket allows one SendAsync at a time: chain them.
                _sendChain = _sendChain.ContinueWith(_ => socket.SendAsync(bytes, WebSocketMessageType.Text, true, ct), ct,
                    TaskContinuationOptions.None, TaskScheduler.Default).Unwrap();
            }
        }

        public override void Close()
        {
            var socket = _socket;
            var cts = _cts;
            _socket = null;
            _cts = null;
            _generation++;
            if (socket == null) return;
            try
            {
                if (socket.State == WebSocketState.Open)
                    _ = socket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "bye", CancellationToken.None);
            }
            catch (Exception) { /* already closing */ }
            cts?.Cancel();
        }
    }
}
#endif
