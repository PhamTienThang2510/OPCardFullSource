using System;
using System.Collections.Concurrent;

namespace Game.Client.Network
{
    public enum WsEventKind { Open, Message, Error, Closed }

    public struct WsEvent
    {
        public WsEventKind Kind;
        public string Data;

        public WsEvent(WsEventKind kind, string data = null) { Kind = kind; Data = data; }
    }

    /// <summary>
    /// A WebSocket that never calls back on its own: events are queued and drained by
    /// <see cref="TryPoll"/> on the main thread. That keeps one code path for WebGL
    /// (single-threaded, browser WebSocket) and the Editor (ClientWebSocket on the thread pool).
    /// </summary>
    public interface IWsTransport : IDisposable
    {
        void Connect(string url);
        void Send(string text);
        void Close();
        bool TryPoll(out WsEvent evt);
    }

    public static class WsTransportFactory
    {
        public static IWsTransport Create()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return new WebGLWsTransport();
#else
            return new ClientWsTransport();
#endif
        }
    }

    /// <summary>Base with the thread-safe event queue.</summary>
    public abstract class QueuedTransport : IWsTransport
    {
        private readonly ConcurrentQueue<WsEvent> _events = new ConcurrentQueue<WsEvent>();

        protected void Enqueue(WsEventKind kind, string data = null) => _events.Enqueue(new WsEvent(kind, data));

        public bool TryPoll(out WsEvent evt) => _events.TryDequeue(out evt);

        public abstract void Connect(string url);
        public abstract void Send(string text);
        public abstract void Close();
        public virtual void Dispose() => Close();
    }
}
