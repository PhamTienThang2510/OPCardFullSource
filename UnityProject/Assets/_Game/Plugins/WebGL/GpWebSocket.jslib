// Browser WebSocket bridge for WebGLWsTransport.cs.
// Events are queued per socket and polled from C# each frame (no JS -> C# callbacks needed).
var GpWebSocketLib = {
  $GpWs: { next: 1, sockets: {} },

  GpWsCreate__deps: ['$GpWs'],
  GpWsCreate: function (urlPtr) {
    var url = UTF8ToString(urlPtr);
    var id = GpWs.next++;
    var entry = { q: [], ws: null };
    GpWs.sockets[id] = entry;
    try {
      var ws = new WebSocket(url);
      entry.ws = ws;
      ws.onopen = function () { entry.q.push('O'); };
      ws.onmessage = function (e) { if (typeof e.data === 'string') entry.q.push('M' + e.data); };
      ws.onerror = function () { entry.q.push('Ewebsocket error'); };
      ws.onclose = function (e) { entry.q.push('C' + e.code); };
    } catch (err) {
      entry.q.push('E' + err);
      entry.q.push('C1006');
    }
    return id;
  },

  GpWsSend__deps: ['$GpWs'],
  GpWsSend: function (id, textPtr) {
    var entry = GpWs.sockets[id];
    if (entry && entry.ws && entry.ws.readyState === 1) entry.ws.send(UTF8ToString(textPtr));
  },

  GpWsClose__deps: ['$GpWs'],
  GpWsClose: function (id) {
    var entry = GpWs.sockets[id];
    if (entry && entry.ws && entry.ws.readyState <= 1) {
      try { entry.ws.close(1000, 'bye'); } catch (e) { /* ignore */ }
    }
  },

  GpWsDestroy__deps: ['$GpWs'],
  GpWsDestroy: function (id) {
    var entry = GpWs.sockets[id];
    if (!entry) return;
    if (entry.ws) { entry.ws.onopen = entry.ws.onmessage = entry.ws.onerror = entry.ws.onclose = null; }
    delete GpWs.sockets[id];
  },

  GpWsPoll__deps: ['$GpWs'],
  GpWsPoll: function (id) {
    var entry = GpWs.sockets[id];
    if (!entry || entry.q.length === 0) return 0;
    var s = entry.q.shift();
    var size = lengthBytesUTF8(s) + 1;
    var buf = _malloc(size); // freed by the C# string marshaller
    stringToUTF8(s, buf, size);
    return buf;
  }
};

mergeInto(LibraryManager.library, GpWebSocketLib);
