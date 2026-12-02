// Chạy: node tools/gen-monsters.mjs   → sinh Configs/monsters.json từ markdown/monsters.md (TAB_Monster)
// Gói 9 (Q30 A, 2026-12-02): chỉ số trận của quái = u_InitialAttribute, dùng nguyên số, không qua công thức tướng.
// KHÔNG sửa tay Configs/monsters.json — sửa markdown/monsters.md rồi chạy lại script này.
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const SRC = path.join(ROOT, 'markdown/monsters.md');
const HEROES = path.join(ROOT, 'Configs/heroes.json');
const OUT = path.join(ROOT, 'Configs/monsters.json');

// Mã thuộc tính gốc → trường chỉ số trận OPCard (chỉ những mã mà công thức trận hiện có dùng tới).
const STAT_BY_CODE = { 2: 'hp', 3: 'atk', 4: 'def', 5: 'spd', 102: 'critRate', 104: 'dodge', 106: 'critDmg' };
const STAT_ORDER = ['hp', 'atk', 'def', 'spd', 'critRate', 'critDmg', 'dodge'];
const REQUIRED = ['hp', 'atk', 'def', 'spd', 'critDmg'];

const fail = (msg) => { console.error(`LỖI: ${msg}`); process.exit(1); };

const text = fs.readFileSync(SRC, 'utf8');
const heroIds = new Set(JSON.parse(fs.readFileSync(HEROES, 'utf8').replace(/^﻿/, '')).map((h) => h.id));

// Phần "JSON đầy đủ" (2.001 bản ghi gốc) có RoleShapesID; 1.630 dòng Impel Down 301-626 chỉ có trong bảng.
const jsonMatch = text.match(/~~~json\r?\n([\s\S]*?)\r?\n~~~/);
if (!jsonMatch) fail('không tìm thấy khối JSON trong monsters.md');
const full = JSON.parse(jsonMatch[1]);

// RoleShapesID không có trong bảng → suy từ NormalAttID: floor(NormalAttID / 1000) × 10.
// Quy tắc này được kiểm lại trên MỌI bản ghi có RoleShapesID; lệch 1 dòng là dừng.
const deriveHeroId = (normalAttId) => Math.floor(normalAttId / 1000) * 10;

const rows = text.split(/\r?\n/).filter((l) => /^\| \d+ \|/.test(l));
const seen = new Set();
const unmappedCodes = {};
let derived = 0;

const monsters = rows.map((line) => {
  const cells = line.split('|').slice(1, -1).map((s) => s.trim());
  if (cells.length !== 7) fail(`dòng không đủ 7 cột: ${line.slice(0, 80)}`);
  const [idS, name, levelS, normalAttS, , fightS, attrS] = cells;
  const id = Number(idS);
  if (seen.has(id)) fail(`trùng ID ${id}`);
  seen.add(id);

  const normalAttId = Number(normalAttS);
  const rec = full[idS];
  let heroId = deriveHeroId(normalAttId);
  if (rec) {
    if (rec.RoleShapesID !== heroId) fail(`ID ${id}: RoleShapesID ${rec.RoleShapesID} ≠ suy từ NormalAttID ${heroId}`);
    if (rec.Level !== Number(levelS) || rec.MonsterFightValue !== Number(fightS)
      || JSON.stringify(rec.u_InitialAttribute) !== JSON.stringify(JSON.parse(attrS))) {
      fail(`ID ${id}: bảng và khối JSON trong monsters.md không khớp`);
    }
    heroId = rec.RoleShapesID;
  } else {
    derived += 1;
  }
  if (!heroIds.has(heroId)) fail(`ID ${id}: heroId ${heroId} không có trong heroes.json`);

  const stats = { hp: 0, atk: 0, def: 0, spd: 0, critRate: 0, critDmg: 0, dodge: 0 };
  const got = new Set();
  const unmapped = [];
  for (const [code, value] of JSON.parse(attrS)) {
    if (!Number.isInteger(code) || !Number.isInteger(value)) fail(`ID ${id}: thuộc tính không phải số nguyên`);
    const key = STAT_BY_CODE[code];
    if (key) {
      if (got.has(key)) fail(`ID ${id}: mã thuộc tính ${code} lặp lại`);
      got.add(key);
      stats[key] = value;
    } else {
      unmapped.push([code, value]);
      const u = unmappedCodes[code] ??= { count: 0, min: value, max: value };
      u.count += 1; u.min = Math.min(u.min, value); u.max = Math.max(u.max, value);
    }
  }
  for (const k of REQUIRED) if (!got.has(k)) fail(`ID ${id}: thiếu chỉ số ${k}`);

  return { id, name, heroId, level: Number(levelS), fightValue: Number(fightS), stats, unmapped };
});

for (const id of Object.keys(full)) if (!seen.has(Number(id))) fail(`ID ${id} có trong khối JSON nhưng thiếu trong bảng`);

// Mỗi quái 1 dòng để diff dễ đọc.
const fmt = (m) => {
  const stats = `{ ${STAT_ORDER.map((k) => `"${k}": ${m.stats[k]}`).join(', ')} }`;
  const extra = m.unmapped.length ? `, "unmapped": ${JSON.stringify(m.unmapped)}` : '';
  return `  { "id": ${m.id}, "name": ${JSON.stringify(m.name)}, "heroId": ${m.heroId}, "level": ${m.level}, `
    + `"fightValue": ${m.fightValue}, "stats": ${stats}${extra} }`;
};
fs.writeFileSync(OUT, `[\n${monsters.map(fmt).join(',\n')}\n]\n`, 'utf8');

console.log(`Đã ghi ${path.relative(ROOT, OUT)}: ${monsters.length} quái (${derived} quái suy heroId từ NormalAttID).`);
console.log('Mã thuộc tính gốc CHƯA ánh xạ (giữ nguyên trong "unmapped", không dùng trong trận):');
for (const [code, u] of Object.entries(unmappedCodes)) console.log(`  ${code}: ${u.count} quái, giá trị ${u.min}..${u.max}`);
