// Trang "Chốt ngày" chạy trên localhost: tổng hợp git, test, compile Unity, kiểm tra kiến trúc,
// milestone và ghi chú cuối ngày; lưu báo cáo mỗi ngày vào reports/daily/YYYY-MM-DD.{json,md}.
//   node tools/daily-report/server.mjs [--open] [--port 4321]
// Chỉ dùng module có sẵn của Node, không cần npm install. Chỉ lắng nghe 127.0.0.1.
import http from "node:http";
import fs from "node:fs";
import path from "node:path";
import { spawn } from "node:child_process";
import { fileURLToPath } from "node:url";

const here = path.dirname(fileURLToPath(import.meta.url));
const root = path.resolve(here, "..", "..");
const reportsDir = path.join(root, "reports", "daily");
const cacheDir = path.join(reportsDir, "_cache");
const argv = process.argv.slice(2);
const portArg = argv.includes("--port") ? Number(argv[argv.indexOf("--port") + 1]) : 0;
const port = portArg > 0 ? portArg : Number(process.env.DAILY_PORT || 4321);
const unityExe = process.env.UNITY_EXE || "C:/Program Files/Unity/Hub/Editor/6000.3.12f1/Editor/Unity.exe";
const editorLog = path.join(process.env.LOCALAPPDATA || "", "Unity", "Editor", "Editor.log");

fs.mkdirSync(cacheDir, { recursive: true });

// ---------------------------------------------------------------- helpers
function run(cmd, args, { timeout = 120000, cwd = root } = {}) {
  return new Promise(resolve => {
    let out = "";
    let child;
    try { child = spawn(cmd, args, { cwd, windowsHide: true }); }
    catch (e) { return resolve({ code: -1, out: String(e) }); }
    const timer = setTimeout(() => { out += "\n[hết thời gian chờ]"; child.kill(); }, timeout);
    child.stdout.on("data", d => (out += d));
    child.stderr.on("data", d => (out += d));
    child.on("error", e => { clearTimeout(timer); resolve({ code: -1, out: out + String(e) }); });
    child.on("close", code => { clearTimeout(timer); resolve({ code, out }); });
  });
}
const git = async (...args) => (await run("git", ["-c", "core.quotepath=off", ...args])).out;
const read = p => { try { return fs.readFileSync(path.join(root, p), "utf8"); } catch { return ""; } };
const today = () => new Date().toLocaleDateString("sv-SE");
const validDate = d => /^\d{4}-\d{2}-\d{2}$/.test(d || "");
const nowIso = () => new Date().toISOString();

function walk(dir, filter, out = []) {
  let entries = [];
  try { entries = fs.readdirSync(dir, { withFileTypes: true }); } catch { return out; }
  for (const e of entries) {
    const full = path.join(dir, e.name);
    if (e.isDirectory()) { if (!["bin", "obj", "Library", "Temp"].includes(e.name)) walk(full, filter, out); }
    else if (filter(e.name)) out.push(full);
  }
  return out;
}

// ---------------------------------------------------------------- day storage
const dayFile = d => path.join(reportsDir, `${d}.json`);
function loadDay(d) {
  try { return JSON.parse(fs.readFileSync(dayFile(d), "utf8")); }
  catch { return { date: d, notes: { done: "", tomorrow: "", blockers: "" }, checks: {}, finalized: null }; }
}
function saveDay(day) { fs.writeFileSync(dayFile(day.date), JSON.stringify(day, null, 2)); }

// ---------------------------------------------------------------- git
async function gitInfo(date) {
  const log = await git("log", `--since=${date} 00:00:00`, `--until=${date} 23:59:59`,
    "--date=format:%H:%M", "--format=@@%h%x09%ad%x09%an%x09%s", "--shortstat");
  const commits = [];
  for (const line of log.split(/\r?\n/)) {
    if (line.startsWith("@@")) {
      const [hash, time, author, ...subject] = line.slice(2).split("\t");
      commits.push({ hash, time, author, subject: subject.join("\t"), files: 0, add: 0, del: 0 });
    } else if (line.includes("changed") && commits.length) {
      const c = commits[commits.length - 1];
      c.files = +(line.match(/(\d+) files? changed/) || [0, 0])[1];
      c.add = +(line.match(/(\d+) insertions?/) || [0, 0])[1];
      c.del = +(line.match(/(\d+) deletions?/) || [0, 0])[1];
    }
  }
  commits.reverse();

  const branch = (await git("rev-parse", "--abbrev-ref", "HEAD")).trim();
  const porcelain = await git("status", "--porcelain=v1", "-z");
  const entries = [];
  const parts = porcelain.split("\0").filter(Boolean);
  for (let i = 0; i < parts.length; i++) {
    const st = parts[i].slice(0, 2), p = parts[i].slice(3);
    if (st[0] === "R" || st[0] === "C") i++; // bỏ qua tên cũ đi kèm
    entries.push({ status: st, path: p });
  }
  const stat = await git("diff", "HEAD", "--shortstat");
  return {
    branch,
    commits,
    uncommitted: {
      modified: entries.filter(e => e.status !== "??").length,
      untracked: entries.filter(e => e.status === "??").length,
      add: +(stat.match(/(\d+) insertions?/) || [0, 0])[1],
      del: +(stat.match(/(\d+) deletions?/) || [0, 0])[1],
      entries,
    },
  };
}

// Một thư mục nhưng khác hoa/thường giữa đường dẫn git đang theo dõi, mục mới và tên thật trên đĩa.
// Windows coi là một, Linux/CI coi là hai thư mục khác nhau.
async function caseMismatches(entries) {
  const tracked = (await git("ls-files", "-z")).split("\0").filter(Boolean);
  const spellings = new Map(); // tiền tố viết thường -> Map(cách viết -> {tracked, pending})
  const note = (p, kind) => {
    const segs = p.replace(/\/$/, "").split("/");
    for (let i = 1; i < segs.length; i++) {
      const pre = segs.slice(0, i).join("/");
      const key = pre.toLowerCase();
      if (!spellings.has(key)) spellings.set(key, new Map());
      const m = spellings.get(key);
      const v = m.get(pre) || { tracked: 0, pending: 0 };
      v[kind]++;
      m.set(pre, v);
    }
  };
  tracked.forEach(p => note(p, "tracked"));
  entries.filter(e => e.status === "??" || e.status[0] === "A").forEach(e => note(e.path, "pending"));
  const conflicts = [];
  for (const [key, m] of spellings) {
    if (m.size < 2) continue;
    if (conflicts.some(c => key.startsWith(c.key + "/"))) continue; // chỉ báo cấp cao nhất bị lệch
    conflicts.push({ key, variants: [...m].map(([name, v]) => ({ name, ...v })) });
  }
  const disk = fs.readdirSync(root);
  const tops = new Set(tracked.filter(p => p.includes("/")).map(p => p.split("/")[0]));
  const diskDiff = [...tops].map(t => ({ git: t, disk: disk.find(n => n.toLowerCase() === t.toLowerCase()) }))
    .filter(x => x.disk && x.disk !== x.git);
  return { conflicts, diskDiff };
}

// ---------------------------------------------------------------- milestones
function milestones() {
  const md = read("docs/MILESTONES.md");
  const table = new Map();
  for (const m of md.matchAll(/^\|\s*(M\d+)\s*—[^|]*\|\s*([^|]+?)\s*\|\s*([^|]*?)\s*\|/gm)) table.set(m[1], { status: m[2], check: m[3] });
  const list = [];
  const lines = md.split(/\r?\n/);
  lines.forEach((line, i) => {
    const h = line.match(/^## (M\d+)\s*—\s*(.+)$/);
    if (!h) return;
    const segs = h[2].split(/\s+—\s+/);
    let title = h[2], status = table.get(h[1])?.status || "";
    if (segs.length > 1 && /[✅⚠❌⏳]|Xong|Chưa|Đang/.test(segs[segs.length - 1])) {
      status = segs.pop(); title = segs.join(" — ");
    }
    let check = table.get(h[1])?.check || "";
    for (let j = i + 1; j < lines.length && !/^#/.test(lines[j]); j++) {
      const k = lines[j].match(/^- \*\*Kiểm tra:\*\*\s*(.+)$|^- Kiểm tra:\s*(.+)$/);
      if (k) { check = k[1] || k[2]; break; }
    }
    const state = /✅/.test(status) ? (/trừ|phần lõi/.test(status) ? "partial" : "done") : /⚠|Đang/.test(status) ? "partial" : "todo";
    list.push({ id: h[1], title: title.trim(), status: status.trim() || "Chưa bắt đầu", check: check.replace(/`/g, ""), state });
  });
  return list;
}

function remaining() {
  const md = read("docs/MILESTONES.md");
  const items = [];
  let section = "";
  for (const line of md.split(/\r?\n/)) {
    const h = line.match(/^##\s+(.+)$/);
    if (h) section = h[1].split(/\s+—\s+/)[0];
    const m = line.match(/\*\*(Còn lại|PostgreSQL chưa làm)[:：]?\*\*:?\s*(.+)/);
    if (m) items.push({ from: section, text: (m[1].startsWith("PostgreSQL") ? "PostgreSQL chưa làm: " : "") + m[2].replace(/\*\*/g, "") });
    if (/^\(?Unity CI cần license/.test(line) || /Unity CI cần license riêng/.test(line)) items.push({ from: section, text: "CI cho Unity cần license riêng (đang để tuỳ chọn)." });
  }
  const out = md.match(/## Ngoài phạm vi[^\n]*\n([^\n]+)/);
  if (out) items.push({ from: "Ngoài phạm vi", text: out[1].replace(/`/g, "") });
  return items;
}

// ---------------------------------------------------------------- architecture
function architecture() {
  const checks = [];
  const csIn = rel => walk(path.join(root, rel), n => n.endsWith(".cs"));

  const leaks = [...csIn("Server/src/GameProto.Core"), ...csIn("UnityProject/Assets/_Game/Scripts/Shared")]
    .filter(f => /\busing\s+(UnityEngine|Microsoft\.AspNetCore)|\bUnityEngine\./.test(fs.readFileSync(f, "utf8")))
    .map(f => path.relative(root, f).replace(/\\/g, "/"));
  checks.push({ name: "Lõi tách khỏi UnityEngine / ASP.NET", rule: "CLAUDE.md quy tắc 2", ok: leaks.length === 0,
    detail: leaks.length ? `Dính phụ thuộc: ${leaks.join(", ")}` : "GameProto.Core và Scripts/Shared thuần C#, chạy test headless được." });

  const contract = read("docs/CONTRACT.md");
  const msgs = read("Server/src/GameProto.Core/Protocol/Messages.cs");
  const block = name => (msgs.match(new RegExp(`class ${name}\\s*\\{([\\s\\S]*?)\\}`)) || [, ""])[1];
  const nums = s => new Set([...s.matchAll(/=\s*(\d+)\s*;/g)].map(m => m[1]));
  const cMsg = new Set([...contract.matchAll(/^\|\s*(\d{4})\s*\|\s*`[A-Z_]+_REQ`/gm)].map(m => m[1]));
  const cErr = new Set([...contract.matchAll(/^\s*-\s*`(\d+)`:\s*`[A-Z_]+`/gm)].map(m => m[1]));
  const diff = (a, b) => [...a].filter(x => !b.has(x));
  const codeMsg = nums(block("MsgIds")), codeErr = nums(block("ErrorCodes"));
  const msgProblems = [...diff(cMsg, codeMsg).map(x => `${x} có trong Contract nhưng thiếu trong code`), ...diff(codeMsg, cMsg).map(x => `${x} có trong code nhưng chưa ghi vào Contract`)];
  const errProblems = [...diff(cErr, codeErr).map(x => `mã lỗi ${x} thiếu trong code`), ...diff(codeErr, cErr).map(x => `mã lỗi ${x} chưa ghi vào Contract`)];
  checks.push({ name: "MSGID khớp Contract", rule: "CLAUDE.md quy tắc 1", ok: msgProblems.length === 0 && cMsg.size > 0,
    detail: msgProblems.length ? msgProblems.join("; ") : `${cMsg.size}/${cMsg.size} MSGID khớp giữa CONTRACT.md và Messages.cs.` });
  checks.push({ name: "Mã lỗi khớp Contract", rule: "CLAUDE.md quy tắc 1", ok: errProblems.length === 0 && cErr.size > 0,
    detail: errProblems.length ? errProblems.join("; ") : `${cErr.size}/${cErr.size} mã lỗi khớp.` });

  const clientSim = csIn("UnityProject/Assets/_Game/Scripts")
    .filter(f => !/[\\/]Shared[\\/]/.test(f) && /\bBattleEngine\b/.test(fs.readFileSync(f, "utf8")))
    .map(f => path.relative(root, f).replace(/\\/g, "/"));
  checks.push({ name: "Server-Authoritative: client không tự mô phỏng trận", rule: "ARCHITECTURE", ok: clientSim.length === 0,
    detail: clientSim.length ? `Client gọi BattleEngine: ${clientSim.join(", ")}` : "Client chỉ phát lại BattleReport do server gửi (test được phép dùng để kiểm parity)." });

  const randomUse = csIn("Server/src/GameProto.Core")
    .filter(f => /new\s+(System\.)?Random\s*\(|Guid\.NewGuid|DateTime\.Now/.test(fs.readFileSync(f, "utf8")))
    .map(f => path.relative(root, f).replace(/\\/g, "/"));
  checks.push({ name: "Engine tất định (không Random/DateTime.Now ẩn trong lõi)", rule: "Parity client–server", ok: randomUse.length === 0,
    detail: randomUse.length ? `Cần kiểm tra: ${randomUse.join(", ")}` : "Lõi nhận seed từ ngoài, không tự sinh ngẫu nhiên." });

  const cfgs = fs.readdirSync(path.join(root, "Configs")).filter(n => n.endsWith(".json"));
  const unsynced = cfgs.filter(n => {
    try { return !fs.readFileSync(path.join(root, "Configs", n)).equals(fs.readFileSync(path.join(root, "UnityProject/Assets/StreamingAssets/Configs", n))); }
    catch { return true; }
  });
  const coreFiles = csIn("Server/src/GameProto.Core");
  const coreUnsynced = coreFiles.filter(f => {
    const rel = path.relative(path.join(root, "Server/src/GameProto.Core"), f);
    try { return !fs.readFileSync(f).equals(fs.readFileSync(path.join(root, "UnityProject/Assets/_Game/Scripts/Shared", rel))); }
    catch { return true; }
  }).map(f => path.basename(f));
  const badJson = cfgs.filter(n => { try { JSON.parse(fs.readFileSync(path.join(root, "Configs", n), "utf8")); return false; } catch { return true; } });
  checks.push({ name: "Config-Driven: JSON hợp lệ và đã đồng bộ sang Unity", rule: "CLAUDE.md tổng quan", ok: !unsynced.length && !coreUnsynced.length && !badJson.length,
    detail: [badJson.length && `JSON lỗi: ${badJson.join(", ")}`, unsynced.length && `Config chưa sync: ${unsynced.join(", ")}`,
      coreUnsynced.length && `Code lõi chưa sync: ${coreUnsynced.join(", ")}`].filter(Boolean).join("; ")
      || `${cfgs.length} file config và ${coreFiles.length} file lõi giống hệt bản trong Unity.` });

  return { checks };
}

// ---------------------------------------------------------------- checks (chạy theo yêu cầu)
async function checkTests() {
  const started = Date.now();
  const r = await run("dotnet", ["test", "Server", "--nologo"], { timeout: 600000 });
  const suites = [...r.out.matchAll(/(Passed|Failed)!\s*-\s*Failed:\s*(\d+),\s*Passed:\s*(\d+),\s*Skipped:\s*(\d+),\s*Total:\s*(\d+).*?-\s*([\w.]+\.dll)/g)]
    .map(m => ({ name: m[6].replace(/\.dll$/, ""), failed: +m[2], passed: +m[3], skipped: +m[4], total: +m[5] }));
  const failures = [...new Set([...r.out.matchAll(/^\s*Failed\s+([\w.]+(?:\([^)]*\))?)\s*\[/gm)].map(m => m[1]))];
  const buildErrors = [...new Set([...r.out.matchAll(/error\s+(CS\d+|MSB\d+):[^\r\n]*/g)].map(m => m[0]))].slice(0, 20);
  const passed = suites.reduce((a, s) => a + s.passed, 0), total = suites.reduce((a, s) => a + s.total, 0);
  const ok = r.code === 0 && suites.length > 0 && suites.every(s => s.failed === 0);
  return { ok, at: nowIso(), seconds: Math.round((Date.now() - started) / 1000), passed, total, suites, failures, buildErrors,
    summary: suites.length ? `${passed}/${total} pass` : buildErrors.length ? "Build lỗi" : "Không chạy được", tail: r.out.slice(-4000) };
}

async function checkSync() {
  const r = await run("node", ["tools/sync-client.mjs"]);
  const lines = [...r.out.matchAll(/^(.+?): (\d+) files, (\d+) updated, (\d+) removed/gm)].map(m => ({ what: m[1], files: +m[2], updated: +m[3], removed: +m[4] }));
  const changed = lines.reduce((a, l) => a + l.updated + l.removed, 0);
  return { ok: r.code === 0, at: nowIso(), changed, lines,
    summary: r.code !== 0 ? "Lỗi khi chạy" : changed ? `Đã đồng bộ ${changed} file bị lệch` : "Đã khớp, không có gì thay đổi", tail: r.out.slice(-2000) };
}

function newestScriptTime() {
  return walk(path.join(root, "UnityProject", "Assets"), n => n.endsWith(".cs") || n.endsWith(".asmdef"))
    .reduce((t, f) => Math.max(t, fs.statSync(f).mtimeMs), 0);
}

function readEditorLog() {
  let text;
  try { text = fs.readFileSync(editorLog, "utf8"); } catch { return null; }
  const mtime = fs.statSync(editorLog).mtimeMs;
  if (!/OPCardFullSource/i.test(text)) return { foreign: true };
  const lastOk = Math.max(text.lastIndexOf("Tundra build success"), text.lastIndexOf("CompileScripts:"));
  const lastErr = text.lastIndexOf("error CS");
  const failedAfterOk = lastErr > text.lastIndexOf("Tundra build success");
  const errors = failedAfterOk
    ? [...new Set(text.slice(text.lastIndexOf("Tundra build success") + 1).match(/^.*error CS\d+.*$/gm) || [])].slice(0, 20) : [];
  return { mtime, ok: !failedAfterOk && lastOk >= 0, errors };
}

async function checkUnity() {
  const started = Date.now();
  const log = path.join(cacheDir, "unity_check.log");
  if (!fs.existsSync(unityExe)) return { ok: false, at: nowIso(), mode: "none", summary: `Không thấy Unity tại ${unityExe} (đặt biến UNITY_EXE)` };
  // Editor đang mở project: có Temp/UnityLockfile và tiến trình Unity.exe đang chạy -> khỏi thử batchmode.
  const lockfile = fs.existsSync(path.join(root, "UnityProject", "Temp", "UnityLockfile"));
  const editorRunning = lockfile && /Unity\.exe/i.test((await run("tasklist", ["/FI", "IMAGENAME eq Unity.exe", "/NH"])).out);
  let r = { code: 0, out: "" }, text = "";
  if (!editorRunning) {
    try { fs.rmSync(log, { force: true }); } catch {}
    r = await run(unityExe, ["-batchmode", "-quit", "-nographics", "-projectPath", path.join(root, "UnityProject"), "-logFile", log], { timeout: 900000 });
    text = fs.existsSync(log) ? fs.readFileSync(log, "utf8") : "";
  }
  if (editorRunning || /another Unity instance is running/i.test(text + r.out)) {
    // Editor đang mở project: đọc kết quả compile của chính Editor.
    const e = readEditorLog();
    const scripts = newestScriptTime();
    if (!e || e.foreign) return { ok: false, at: nowIso(), mode: "editor", summary: "Editor đang mở nhưng không đọc được Editor.log của project này" };
    const stale = scripts > e.mtime;
    return { ok: e.ok && !stale, at: nowIso(), mode: "editor", errors: e.errors, warnings: 0,
      summary: stale ? "Editor chưa compile lại sau lần sửa script cuối (hãy focus cửa sổ Unity rồi chạy lại)"
        : e.ok ? "Compile sạch (đọc từ Editor đang mở)" : `${e.errors.length} lỗi compile (Editor đang mở)`,
      note: "Batchmode không chạy được vì Unity Editor đang mở project; kết quả lấy từ Editor.log." };
  }
  const errors = [...new Set(text.match(/^.*error CS\d+.*$/gm) || [])].slice(0, 30);
  const warnings = new Set(text.match(/^.*warning CS\d+.*$/gm) || []).size;
  const ok = r.code === 0 && errors.length === 0;
  return { ok, at: nowIso(), mode: "batchmode", seconds: Math.round((Date.now() - started) / 1000), errors, warnings,
    summary: ok ? `Compile sạch (${warnings} cảnh báo)` : errors.length ? `${errors.length} lỗi compile` : `Unity thoát với mã ${r.code}`,
    tail: ok ? "" : text.slice(-3000) };
}

const CHECKS = { tests: checkTests, sync: checkSync, unity: checkUnity };
const running = new Set();

// ---------------------------------------------------------------- live summary
async function live(date) {
  const g = await gitInfo(date);
  const arch = architecture();
  const warnings = [];
  const cm = await caseMismatches(g.uncommitted.entries);
  for (const c of cm.conflicts)
    warnings.push({ level: "high", text: `Sai hoa/thường trong git: ${c.variants.map(v => `"${v.name}/" (${v.tracked} file đang theo dõi, ${v.pending} mục mới)`).join(" và ")}. Trên Linux/CI đây là 2 thư mục khác nhau, file mới sẽ không nằm trong project. Hãy add bằng đúng tên đang theo dõi.` });
  for (const d of cm.diskDiff)
    warnings.push({ level: "mid", text: `Thư mục trên đĩa tên "${d.disk}" nhưng git theo dõi là "${d.git}", nên file mới dễ bị add sai tên. Nên đổi tên thư mục trên đĩa thành "${d.git}".` });
  if (g.uncommitted.modified + g.uncommitted.untracked)
    warnings.push({ level: g.uncommitted.add > 500 ? "high" : "mid", text: `${g.uncommitted.modified} file đã sửa và ${g.uncommitted.untracked} mục mới chưa commit (+${g.uncommitted.add}/−${g.uncommitted.del} dòng).` });
  const untrackedDirs = g.uncommitted.entries.filter(e => e.status === "??" && /^[^/]+\/$/.test(e.path)).map(e => e.path);
  if (untrackedDirs.length) warnings.push({ level: "low", text: `Thư mục gốc chưa theo dõi: ${untrackedDirs.join(", ")}. Cần commit hoặc thêm vào .gitignore.` });
  const touched = g.uncommitted.entries.map(e => e.path);
  const protocolChanged = touched.some(p => /Protocol\/Messages\.cs|Configs\/.*\.json$/.test(p));
  if (protocolChanged && !touched.includes("docs/CONTRACT.md"))
    warnings.push({ level: "high", text: "Đã sửa Messages.cs hoặc Configs nhưng chưa cập nhật docs/CONTRACT.md (CLAUDE.md quy tắc 1)." });
  for (const c of arch.checks) if (!c.ok) warnings.push({ level: "high", text: `Kiến trúc: ${c.name}: ${c.detail}` });
  return { date, generatedAt: nowIso(), git: g, milestones: milestones(), remaining: remaining(), arch: arch.checks, warnings };
}

// ---------------------------------------------------------------- markdown
function toMarkdown(day) {
  const s = day.finalized.snapshot, c = day.checks || {};
  const L = [];
  L.push(`# Chốt ngày ${day.date}`, "", `Nhánh \`${s.git.branch}\` · chốt lúc ${new Date(day.finalized.at).toLocaleString("vi-VN")}`, "");
  L.push("## Đã làm được", "");
  if (day.notes.done.trim()) L.push(day.notes.done.trim(), "");
  L.push(`**Commit trong ngày (${s.git.commits.length}):**`, "");
  for (const k of s.git.commits) L.push(`- \`${k.hash}\` ${k.time} ${k.subject} (${k.files} file, +${k.add}/−${k.del})`);
  if (!s.git.commits.length) L.push("- (không có commit)");
  const u = s.git.uncommitted;
  L.push("", `**Chưa commit:** ${u.modified} file sửa, ${u.untracked} mục mới (+${u.add}/−${u.del})`, "");
  L.push("## Milestone", "", "| Mốc | Nội dung | Trạng thái |", "|---|---|---|");
  for (const m of s.milestones) L.push(`| ${m.id} | ${m.title} | ${m.status} |`);
  L.push("", "## Kiểm tra", "", "| Hạng mục | Kết quả | Lúc |", "|---|---|---|");
  const row = (name, x) => L.push(`| ${name} | ${x ? (x.ok ? "✅ " : "❌ ") + x.summary : "— chưa chạy"} | ${x ? new Date(x.at).toLocaleTimeString("vi-VN") : ""} |`);
  row("dotnet test", c.tests); row("Đồng bộ client", c.sync); row("Compile Unity", c.unity);
  L.push("", "## Kiến trúc", "");
  for (const a of s.arch) L.push(`- ${a.ok ? "✅" : "❌"} **${a.name}**: ${a.detail}`);
  L.push("", "## Cảnh báo", "");
  for (const w of s.warnings) L.push(`- ${w.level === "high" ? "🔴" : w.level === "mid" ? "🟠" : "⚪"} ${w.text}`);
  if (!s.warnings.length) L.push("- Không có");
  L.push("", "## Còn lại / tương lai", "");
  if (day.notes.tomorrow.trim()) L.push("**Kế hoạch ngày mai:**", "", day.notes.tomorrow.trim(), "");
  for (const r of s.remaining) L.push(`- (${r.from}) ${r.text}`);
  if (day.notes.blockers.trim()) L.push("", "## Vướng mắc", "", day.notes.blockers.trim());
  return L.join("\n") + "\n";
}

// ---------------------------------------------------------------- http
function send(res, status, body, type = "application/json; charset=utf-8") {
  res.writeHead(status, { "Content-Type": type, "Cache-Control": "no-store" });
  res.end(typeof body === "string" ? body : JSON.stringify(body));
}
const readBody = req => new Promise(r => { let b = ""; req.on("data", d => (b += d)); req.on("end", () => { try { r(JSON.parse(b || "{}")); } catch { r({}); } }); });

const server = http.createServer(async (req, res) => {
  try {
    const url = new URL(req.url, "http://localhost");
    const date = validDate(url.searchParams.get("date")) ? url.searchParams.get("date") : today();
    const p = url.pathname;

    if (req.method === "GET" && (p === "/" || p === "/index.html"))
      return send(res, 200, fs.readFileSync(path.join(here, "index.html"), "utf8"), "text/html; charset=utf-8");

    // Chặn trang web khác gọi API qua trình duyệt (chỉ chấp nhận cùng origin).
    const origin = req.headers.origin;
    if (req.method === "POST" && origin && !/^http:\/\/(127\.0\.0\.1|localhost):\d+$/.test(origin)) return send(res, 403, { error: "forbidden" });

    if (req.method === "GET" && p === "/api/live") return send(res, 200, await live(date));
    if (req.method === "GET" && p === "/api/day") return send(res, 200, { ...loadDay(date), running: [...running], today: today() });
    if (req.method === "POST" && p === "/api/notes") {
      const body = await readBody(req);
      const day = loadDay(date);
      for (const k of ["done", "tomorrow", "blockers"]) if (typeof body[k] === "string") day.notes[k] = body[k];
      saveDay(day);
      return send(res, 200, { ok: true });
    }
    const m = p.match(/^\/api\/check\/(tests|sync|unity)$/);
    if (req.method === "POST" && m) {
      if (running.has(m[1])) return send(res, 409, { error: "Đang chạy" });
      running.add(m[1]);
      try {
        const result = await CHECKS[m[1]]();
        const day = loadDay(date);
        day.checks[m[1]] = result;
        saveDay(day);
        return send(res, 200, result);
      } finally { running.delete(m[1]); }
    }
    if (req.method === "POST" && p === "/api/finalize") {
      const day = loadDay(date);
      day.finalized = { at: nowIso(), snapshot: await live(date) };
      saveDay(day);
      fs.writeFileSync(path.join(reportsDir, `${date}.md`), toMarkdown(day));
      return send(res, 200, { ok: true, markdown: `reports/daily/${date}.md` });
    }
    if (req.method === "POST" && p === "/api/unfinalize") {
      const day = loadDay(date);
      day.finalized = null;
      saveDay(day);
      return send(res, 200, { ok: true });
    }
    if (req.method === "GET" && p === "/api/history") {
      const days = fs.readdirSync(reportsDir).filter(n => /^\d{4}-\d{2}-\d{2}\.json$/.test(n)).sort().reverse().map(n => {
        const d = loadDay(n.slice(0, 10)), c = d.checks || {};
        return { date: d.date, finalized: !!d.finalized, commits: d.finalized?.snapshot.git.commits.length,
          tests: c.tests?.summary, testsOk: c.tests?.ok, unityOk: c.unity?.ok };
      });
      return send(res, 200, days);
    }
    if (req.method === "GET" && p === "/api/markdown") {
      const f = path.join(reportsDir, `${date}.md`);
      return fs.existsSync(f) ? send(res, 200, fs.readFileSync(f, "utf8"), "text/markdown; charset=utf-8") : send(res, 404, { error: "Chưa chốt ngày này" });
    }
    send(res, 404, { error: "not found" });
  } catch (e) {
    console.error(e);
    send(res, 500, { error: String(e?.message || e) });
  }
});

server.listen(port, "127.0.0.1", () => {
  const url = `http://localhost:${port}/`;
  console.log(`Chốt ngày đang chạy: ${url}  (Ctrl+C để dừng)`);
  if (argv.includes("--open")) spawn("cmd", ["/c", "start", "", url], { detached: true, stdio: "ignore", windowsHide: true }).unref();
});
