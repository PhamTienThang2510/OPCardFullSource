// Copies shared sources into the Unity project. Run from anywhere: `node tools/sync-client.mjs`.
//  - Server/src/GameProto.Core/**/*.cs  -> UnityProject/Assets/_Game/Scripts/Shared/   (byte-identical)
//  - Configs/*.json                     -> UnityProject/Assets/StreamingAssets/Configs/
// Never edit the copies by hand: Server test SharedCopyTests fails when they drift.
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "..");
const coreSrc = path.join(root, "Server", "src", "GameProto.Core");
const sharedDst = path.join(root, "UnityProject", "Assets", "_Game", "Scripts", "Shared");
const configSrc = path.join(root, "Configs");
const configDst = path.join(root, "UnityProject", "Assets", "StreamingAssets", "Configs");

function walk(dir, filter, base = dir, out = []) {
  for (const e of fs.readdirSync(dir, { withFileTypes: true })) {
    const full = path.join(dir, e.name);
    if (e.isDirectory()) { if (e.name !== "bin" && e.name !== "obj") walk(full, filter, base, out); }
    else if (filter(e.name)) out.push(path.relative(base, full));
  }
  return out;
}

function mirror(src, dst, filter) {
  fs.mkdirSync(dst, { recursive: true });
  const wanted = new Set(walk(src, filter));
  let copied = 0, removed = 0;
  for (const rel of wanted) {
    const from = path.join(src, rel), to = path.join(dst, rel);
    fs.mkdirSync(path.dirname(to), { recursive: true });
    const data = fs.readFileSync(from);
    if (!fs.existsSync(to) || !fs.readFileSync(to).equals(data)) { fs.writeFileSync(to, data); copied++; }
  }
  for (const rel of walk(dst, filter)) {
    if (!wanted.has(rel)) {
      fs.rmSync(path.join(dst, rel));
      fs.rmSync(path.join(dst, rel) + ".meta", { force: true });
      removed++;
    }
  }
  console.log(`${path.relative(root, src)} -> ${path.relative(root, dst)}: ${wanted.size} files, ${copied} updated, ${removed} removed`);
}

mirror(coreSrc, sharedDst, n => n.endsWith(".cs"));
mirror(configSrc, configDst, n => n.endsWith(".json"));
