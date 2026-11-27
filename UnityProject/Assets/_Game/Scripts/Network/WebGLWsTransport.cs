#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;

namespace Game.Client.Network
{
    /// <summary>
    /// WebGL transport backed by the browser WebSocket (Plugins/WebGL/GpWebSocket.jslib).
    /// The JS side queues events; <see cref="TryPoll"/> pulls them one at a time, encoded as
    /// one leading kind char ('O' open, 'M' message, 'E' error, 'C' closed) followed by data.
    /// </summary>
    public sealed class WebGLWsTransport : IWsTransport
    {
        [DllImport("__Internal")] private static extern int GpWsCreate(string url);
        [DllImport("__Internal")] private static extern void GpWsSend(int id, string text);
        [DllImport("__Internal")] private static extern void GpWsClose(int id);
        [DllImport("__Internal")] private static extern void GpWsDestroy(int id);
        [DllImport("__Internal")] private static extern string GpWsPoll(int id);

        private int _id;

        public void Connect(string url)
        {
            Close();
            _id = GpWsCreate(url);
        }

        public void Send(string text)
        {
            if (_id != 0) GpWsSend(_id, text);
        }

        public void Close()
        {
            if (_id != 0) GpWsClose(_id);
        }

        public bool TryPoll(out WsEvent evt)
        {
            evt = default;
            if (_id == 0) return false;
            var raw = GpWsPoll(_id);
            if (string.IsNullOrEmpty(raw)) return false;

            var data = raw.Length > 1 ? raw.Substring(1) : "";
            switch (raw[0])
            {
                case 'O': evt = new WsEvent(WsEventKind.Open); break;
                case 'M': evt = new WsEvent(WsEventKind.Message, data); break;
                case 'E': evt = new WsEvent(WsEventKind.Error, data); break;
                default:
                    evt = new WsEvent(WsEventKind.Closed, data);
                    GpWsDestroy(_id);
                    _id = 0;
                    break;
            }
            return true;
        }

        public void Dispose()
        {
            if (_id == 0) return;
            GpWsClose(_id);
            GpWsDestroy(_id);
            _id = 0;
        }
    }
}
#endif
