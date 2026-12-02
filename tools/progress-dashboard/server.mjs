// Chạy: node tools/progress-dashboard/server.mjs  → mở http://localhost:4545
import http from 'node:http';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const PORT = 4545;
const HOST = '127.0.0.1';
const DATA_FILE = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../../docs/gdd/tien-do.json');

const DEFAULT_LEGEND = { done: 'Xong', doing: 'Đang làm', todo: 'Chưa bắt đầu', blocked: 'Bị chặn' };
const KNOWN_STATUS = new Set(Object.keys(DEFAULT_LEGEND));

const esc = (v) => String(v ?? '').replace(/[&<>"']/g, (c) => (
  { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));

const STYLE = `
  :root { color-scheme: light dark; --bg:#f6f7f9; --card:#fff; --ink:#1c2330; --muted:#667085; --line:#e3e6eb;
          --done:#1f9d55; --doing:#e0a100; --todo:#98a2b3; --blocked:#d92d20; }
  @media (prefers-color-scheme: dark) {
    :root { --bg:#12151b; --card:#1b2029; --ink:#e8ebf0; --muted:#98a2b3; --line:#2c3340; }
  }
  * { box-sizing: border-box; }
  body { margin:0; padding:24px; background:var(--bg); color:var(--ink);
         font:15px/1.5 system-ui, -apple-system, "Segoe UI", sans-serif; }
  main { max-width:1100px; margin:0 auto; }
  h1 { margin:0 0 4px; font-size:22px; }
  .meta { color:var(--muted); margin-bottom:16px; }
  .summary { display:flex; flex-wrap:wrap; gap:8px 16px; margin-bottom:16px; }
  .chip { display:inline-flex; align-items:center; gap:6px; }
  .dot { width:12px; height:12px; border-radius:3px; display:inline-block; }
  .wrap { overflow-x:auto; background:var(--card); border:1px solid var(--line); border-radius:12px; }
  table { border-collapse:collapse; width:100%; min-width:720px; }
  th, td { padding:10px 12px; border-bottom:1px solid var(--line); text-align:left; vertical-align:top; }
  tr:last-child td { border-bottom:0; }
  th { font-size:13px; color:var(--muted); font-weight:600; white-space:nowrap; }
  td.id { color:var(--muted); width:40px; font-variant-numeric:tabular-nums; }
  .name { font-weight:600; }
  .note { color:var(--muted); font-size:13px; margin-top:2px; }
  td.st { text-align:center; width:120px; }
  .badge { display:inline-block; min-width:96px; padding:4px 10px; border-radius:6px; color:#fff;
           font-size:13px; font-weight:600; white-space:nowrap; }
  .done { background:var(--done); } .doing { background:var(--doing); color:#1c1400; }
  .todo { background:var(--todo); color:#101828; } .blocked { background:var(--blocked); }
  .err { background:var(--card); border:1px solid var(--blocked); border-radius:12px; padding:16px; }
  .err code { word-break:break-all; }
`;

function page(body) {
  return `<!doctype html>
<html lang="vi">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>Tiến độ OPCard</title>
<style>${STYLE}</style>
</head>
<body>
<main>
${body}
</main>
<script>setTimeout(() => location.reload(), 5000);</script>
</body>
</html>
`;
}

function renderData(data) {
  const roles = Array.isArray(data.roles) ? data.roles : [];
  const packages = Array.isArray(data.packages) ? data.packages : [];
  const legend = { ...DEFAULT_LEGEND, ...(data.statusLegend || {}) };
  const counts = { done: 0, doing: 0, todo: 0, blocked: 0 };

  const rows = packages.map((p) => {
    const cells = roles.map((role) => {
      const raw = (p.status || {})[role];
      const st = KNOWN_STATUS.has(raw) ? raw : 'todo';
      counts[st] += 1;
      const label = KNOWN_STATUS.has(raw) ? legend[st] : (raw ? String(raw) : legend.todo);
      return `<td class="st"><span class="badge ${st}">${esc(label)}</span></td>`;
    }).join('');
    return `<tr><td class="id">${esc(p.id)}</td><td><div class="name">${esc(p.name)}</div>`
      + `<div class="note">${esc(p.note)}</div></td>${cells}</tr>`;
  }).join('\n');

  const summary = Object.keys(counts).map((st) =>
    `<span class="chip"><span class="dot ${st}"></span>${esc(legend[st])}: <b>${counts[st]}</b></span>`).join('');

  return `<h1>Tiến độ ${packages.length} gói việc OPCard</h1>
<div class="meta">Cập nhật lần cuối: <b>${esc(data.updatedAt)}</b>${data.updatedBy ? ` · bởi ${esc(data.updatedBy)}` : ''} · trang tự tải lại mỗi 5 giây</div>
<div class="summary">${summary}</div>
<div class="wrap"><table>
<thead><tr><th>#</th><th>Gói</th>${roles.map((r) => `<th style="text-align:center">${esc(r)}</th>`).join('')}</tr></thead>
<tbody>
${rows}
</tbody>
</table></div>`;
}

function renderError(err) {
  return `<h1>Tiến độ OPCard</h1>
<div class="err"><b>Không đọc được dữ liệu tiến độ.</b><br>File: <code>${esc(DATA_FILE)}</code><br>Lỗi: <code>${esc(err.message)}</code><br>Trang sẽ tự thử lại sau 5 giây.</div>`;
}

const server = http.createServer((req, res) => {
  const url = (req.url || '/').split('?')[0];
  if (req.method !== 'GET' && req.method !== 'HEAD') {
    res.writeHead(405, { 'Content-Type': 'text/plain; charset=utf-8', Allow: 'GET, HEAD' });
    return res.end('Method Not Allowed');
  }
  if (url !== '/' && url !== '/index.html') {
    res.writeHead(404, { 'Content-Type': 'text/plain; charset=utf-8' });
    return res.end('Not Found');
  }
  let status = 200;
  let body;
  try {
    // Đọc lại file mỗi request (không cache) để luôn có dữ liệu mới nhất.
    body = renderData(JSON.parse(fs.readFileSync(DATA_FILE, 'utf8').replace(/^﻿/, '')));
  } catch (err) {
    status = 500;
    body = renderError(err);
  }
  res.writeHead(status, { 'Content-Type': 'text/html; charset=utf-8', 'Cache-Control': 'no-store' });
  res.end(req.method === 'HEAD' ? undefined : page(body));
});

server.on('error', (err) => {
  console.error(err.code === 'EADDRINUSE'
    ? `Cổng ${PORT} đang được dùng — có thể dashboard đã chạy sẵn: http://localhost:${PORT}`
    : `Lỗi server: ${err.message}`);
  process.exit(1);
});

server.listen(PORT, HOST, () => {
  console.log(`Dashboard tiến độ: http://localhost:${PORT}  (dữ liệu: ${DATA_FILE})`);
});
