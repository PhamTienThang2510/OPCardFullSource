using System;
using System.Collections.Generic;
using Game.Client.Core;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Game.Client.Network
{
    /// <summary>One server reply (docs/CONTRACT.md §1 envelope). Negative codes are client-side failures.</summary>
    public sealed class Response
    {
        public const int Timeout = -1;
        public const int Disconnected = -2;

        public int MsgId;
        public int Seq;
        public int Code;
        public JToken Payload;

        public bool Ok => Code == 0;

        public string Message => Payload is JObject o && o["message"] != null ? (string)o["message"] : ErrorText(Code);

        public T As<T>() => Json.ToObject<T>(Payload);

        public static string ErrorText(int code)
        {
            switch (code)
            {
                case Timeout: return "Hết thời gian chờ server";
                case Disconnected: return "Mất kết nối server";
                case 1001: return "Phiên đăng nhập không hợp lệ";
                case 1002: return "Tham số không hợp lệ";
                case 2001: return "Không đủ tài nguyên";
                case 2002: return "Không tìm thấy tướng";
                case 2003: return "Đã đạt mức tối đa";
                case 2004: return "Cần đạt cấp tối đa trước khi đột phá";
                case 2005: return "Không tìm thấy trang bị";
                case 3001: return "Ải chưa mở khoá";
                default: return "Lỗi " + code;
            }
        }
    }

    /// <summary>
    /// Request/response over a WebSocket with seq correlation and timeouts. Single-threaded:
    /// call <see cref="Tick"/> every frame; all callbacks run inside Tick (or immediately on a
    /// send failure), so it behaves the same on WebGL and in the Editor.
    /// </summary>
    public sealed class NetworkClient
    {
        private sealed class Pending
        {
            public int MsgId;
            public float SentAt;
            public Action<Response> Callback;
        }

        private readonly Func<IWsTransport> _transportFactory;
        private readonly Func<float> _clock;
        private readonly Dictionary<int, Pending> _pending = new Dictionary<int, Pending>();
        private IWsTransport _transport;
        private int _seq;

        public float TimeoutSeconds { get; set; } = 10f;
        public bool IsConnected { get; private set; }
        public bool IsConnecting { get; private set; }
        public string LastError { get; private set; }

        public event Action Connected;
        public event Action<string> Disconnected;

        public NetworkClient(Func<IWsTransport> transportFactory, Func<float> clock)
        {
            _transportFactory = transportFactory;
            _clock = clock;
        }

        public void Connect(string url)
        {
            Shutdown(null);
            LastError = null;
            IsConnecting = true;
            _transport = _transportFactory();
            _transport.Connect(url);
        }

        /// <summary>Closes on purpose: pending requests fail, no Disconnected event.</summary>
        public void Close() => Shutdown(null);

        public int Request(int msgId, object payload, Action<Response> callback)
        {
            int seq = ++_seq;
            if (!IsConnected || _transport == null)
            {
                callback?.Invoke(new Response { MsgId = msgId, Seq = seq, Code = Response.Disconnected });
                return seq;
            }

            var envelope = new JObject
            {
                ["msgId"] = msgId,
                ["seq"] = seq,
                ["code"] = 0,
                ["payload"] = Json.ToToken(payload),
            };
            _pending[seq] = new Pending { MsgId = msgId, SentAt = _clock(), Callback = callback };
            _transport.Send(envelope.ToString(Newtonsoft.Json.Formatting.None));
            return seq;
        }

        public int PendingCount => _pending.Count;

        public void Tick()
        {
            if (_transport != null)
            {
                while (_transport != null && _transport.TryPoll(out var evt)) Handle(evt);
            }

            if (_pending.Count == 0) return;
            float now = _clock();
            List<int> expired = null;
            foreach (var kv in _pending)
                if (now - kv.Value.SentAt > TimeoutSeconds) (expired ??= new List<int>()).Add(kv.Key);
            if (expired == null) return;
            foreach (var seq in expired)
            {
                var p = _pending[seq];
                _pending.Remove(seq);
                p.Callback?.Invoke(new Response { MsgId = p.MsgId, Seq = seq, Code = Response.Timeout });
            }
        }

        private void Handle(WsEvent evt)
        {
            switch (evt.Kind)
            {
                case WsEventKind.Open:
                    IsConnecting = false;
                    IsConnected = true;
                    Connected?.Invoke();
                    break;
                case WsEventKind.Message:
                    HandleMessage(evt.Data);
                    break;
                case WsEventKind.Error:
                    LastError = evt.Data;
                    break;
                case WsEventKind.Closed:
                    var reason = LastError ?? ("closed " + evt.Data);
                    Shutdown(reason);
                    Disconnected?.Invoke(reason);
                    break;
            }
        }

        private void HandleMessage(string text)
        {
            JObject root;
            try
            {
                root = JObject.Parse(text);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[Net] Bad frame from server: {ex.Message}");
                return;
            }

            var resp = new Response
            {
                MsgId = (int?)root["msgId"] ?? 0,
                Seq = (int?)root["seq"] ?? 0,
                Code = (int?)root["code"] ?? 0,
                Payload = root["payload"],
            };
            if (!_pending.TryGetValue(resp.Seq, out var p))
            {
                Debug.LogWarning($"[Net] Unmatched reply seq={resp.Seq} msgId={resp.MsgId} code={resp.Code}");
                return;
            }
            _pending.Remove(resp.Seq);
            p.Callback?.Invoke(resp);
        }

        private void Shutdown(string reason)
        {
            var t = _transport;
            _transport = null;
            IsConnected = false;
            IsConnecting = false;
            t?.Dispose();

            if (_pending.Count == 0) return;
            var failed = new List<KeyValuePair<int, Pending>>(_pending);
            _pending.Clear();
            foreach (var kv in failed)
                kv.Value.Callback?.Invoke(new Response { MsgId = kv.Value.MsgId, Seq = kv.Key, Code = Response.Disconnected });
        }
    }
}
