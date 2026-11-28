"""Hero skills: AssetResources Lua tables -> markdown/hero_skills.md -> Configs/skills.json.

    python tools/gen-hero-skills.py            # regenerate markdown/hero_skills.md from the Lua tables
    python tools/gen-hero-skills.py --configs  # rewrite hero skills in Configs/skills.json + skillIds in Configs/heroes.json from markdown/hero_skills.md

Mapping found 2026-11-28: a hero's NormalAttID / u_SkillID is a TAB_Skill GroupID; the skill row is GroupID * 10 + Level
(hero 108801 lists row ids directly). Level 1 is used (no skill upgrade system yet). The damage / heal of a skill is in the
TAB_Effect rows named after "#" in s_Script; the number after "$" is the target selector.
"""
import importlib.util
import json
import os
import re
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
LUA = os.path.join(ROOT, "UnityProject", "Assets", "AssetResources", "_Config", "Lua", "lua", "src", "dataen")
MD = os.path.join(ROOT, "markdown", "hero_skills.md")
SKILLS_JSON = os.path.join(ROOT, "Configs", "skills.json")

_spec = importlib.util.spec_from_file_location("luadump", os.path.join(ROOT, "tools", "lua-config-dump.py"))
luadump = importlib.util.module_from_spec(_spec)
_spec.loader.exec_module(luadump)

# "$code" -> (targetRule, targetCount). Inferred from s_Describe of the skills using each code (see the markdown).
TARGETS = {
    1: ("front_single", 0), 2: ("front_single", 0), 121: ("front_single", 0), 208: ("front_single", 0),
    220: ("front_single", 0),
    5: ("front_row", 0), 6: ("back_row", 0), 205: ("largest_row", 0),
    15: ("random_enemies", 1), 16: ("random_enemies", 2), 17: ("random_enemies", 3), 18: ("random_enemies", 4),
    57: ("random_enemies", 3), 118: ("random_enemies", 3), 119: ("random_enemies", 3), 204: ("random_enemies", 2),
    217: ("random_enemies", 3),
    19: ("all_enemies", 0),
    20: ("highest_atk", 1), 21: ("highest_atk", 2), 22: ("highest_atk", 3),
    24: ("lowest_hp", 1), 25: ("lowest_hp", 2), 26: ("lowest_hp", 3),
    201: ("lowest_def", 1),
    37: ("all_allies", 0),
    39: ("ally_highest_atk", 2), 41: ("ally_highest_atk", 4),
    42: ("ally_lowest_hp", 1), 43: ("ally_lowest_hp", 2), 93: ("ally_lowest_hp", 2), 44: ("ally_lowest_hp", 3),
    94: ("ally_lowest_hp", 3), 207: ("ally_lowest_hp", 3),
}
TARGET_TEXT = {
    1: "an enemy ahead", 2: "đánh thường, địch phía trước", 121: "the first enemy", 208: "1 enemy (ưu tiên mục tiêu có hiệu ứng)",
    220: "ưu tiên lớp Support/Warrior (nhiều nhịp)", 22: "3 enemies with the highest ATK", 25: "2 enemies with the lowest HP",
    43: "2 allies with the lowest HP", 93: "2 allies with the lowest HP", 94: "3 allies with the lowest HP",
    5: "front-row enemies", 6: "enemies in the back row", 205: "the most populated enemy row",
    15: "1 random enemies", 16: "2 random enemies", 17: "3 random enemies", 18: "4 random enemies",
    57: "3 random enemies (ưu tiên Bleeding)", 118: "3 random enemies (ưu tiên hàng trước)",
    119: "3 random enemies (ưu tiên hàng sau)", 204: "2 random enemies (ưu tiên hàng sau)", 217: "3 random enemies (ưu tiên Sword Scar)",
    19: "all enemies", 20: "the enemy with the highest ATK", 21: "2 enemies with the highest ATK",
    24: "the enemy with the lowest HP", 26: "3 enemies with the lowest HP", 201: "the enemy with the lowest DEF",
    37: "all allies", 39: "2 allies with the highest ATK", 41: "4 allies with the highest ATK",
    42: "the ally with the lowest HP", 44: "3 allies with the lowest HP", 207: "3 teammates with the lowest HP",
}
# attributes.md id -> (engine attrId, percent). Engine ids: 1 HP, 2 ATK, 3 DEF, 4 SPD, 101 Crit, 102 Crit DMG, 103 Dodge.
STATS = {
    6: (1, False), 7: (2, False), 8: (3, False), 5: (4, False), 9: (4, False),
    10: (1, True), 11: (2, True), 12: (3, True), 13: (4, True),
    102: (101, False), 106: (102, False), 104: (103, False),
}
DAMAGE_TYPES = (0, 1)   # TAB_Effect Type 0 = P.DMG, 1 = M.DMG; u_ParamVal1 = [1, 1, 19 (ATK), bp]
HEAL_TYPE = 2           # heal: u_ParamVal1 = [1, 1, 19 (ATK), bp]
ATK_PARAM = 19


def load_table(name, files):
    paths = [os.path.join(LUA, f"TAB_{name}_{i}.lua.bytes") for i in range(1, files + 1)]
    return luadump.dump([p for p in paths if os.path.exists(p)])[1]


def spec_json(file):
    text = open(os.path.join(ROOT, "markdown", file), encoding="utf-8").read()
    return json.loads(re.search(r"~~~json\n(.*?)\n~~~", text, re.S).group(1))


def segments(script):
    """[(code, [effect ids after '#'])] for every "$code..." segment of s_Script."""
    out = []
    for m in re.finditer(r"\$(\d+)([^$()]*)", script or ""):
        body = m.group(2)
        hit = re.search(r"#([\d_]+)", body)
        out.append((int(m.group(1)), [int(x) for x in hit.group(1).split("_") if x] if hit else []))
    return out


def derive(row, effects):
    """The engine fields for one level-1 TAB_Skill row (documented in markdown/hero_skills.md)."""
    kind = {1: "normal", 2: "active", 3: "passive"}[row["Type"]]
    d = {"type": kind, "targetRule": "front_single", "targetCount": 0, "dmgCoeff": 0.0, "healCoeff": 0.0,
         "cooldown": 0, "startRound": 0, "priority": 0, "statBonuses": [], "notes": []}
    if kind == "passive":
        d["targetRule"] = "self"
        d["trigger"] = "always"
        for attr, value in row.get("u_Attribute") or []:
            if attr in STATS:
                eng, pct = STATS[attr]
                d["statBonuses"].append({"attrId": eng, "value": value, "percent": pct})
            else:
                d["notes"].append(f"thuộc tính {attr} chưa có trong engine")
        if row.get("s_Script") not in (None, "null"):
            d["notes"].append("kịch bản bị động chưa hỗ trợ")
        return d

    d["cooldown"] = row.get("CoolDown", 0)
    d["startRound"] = row.get("StartRound", 0) if kind == "active" else 0
    d["priority"] = row.get("Priority", 0) if kind == "active" else 0
    script = row.get("s_Script") or ""
    segs = segments(script)
    if script.startswith("&") and len(segs) > 1:
        # "&id(...)(...)": every segment runs in sequence (multi-hit) → merge the segments that share the first code.
        first = segs[0][0]
        segs = [(first, [i for c, ids in segs if c == first for i in ids])] + [x for x in segs if x[0] != first]
    chosen = None
    for code, ids in segs:
        dmg = sum(effects[str(i)]["u_ParamVal1"][3] for i in dict.fromkeys(ids)
                  if str(i) in effects and effects[str(i)]["Type"] in DAMAGE_TYPES
                  and effects[str(i)]["u_ParamVal1"][2:3] == [ATK_PARAM])
        heal = sum(effects[str(i)]["u_ParamVal1"][3] for i in dict.fromkeys(ids)
                   if str(i) in effects and effects[str(i)]["Type"] == HEAL_TYPE
                   and effects[str(i)]["u_ParamVal1"][2:3] == [ATK_PARAM])
        if dmg or heal:
            chosen = (code, dmg, heal)
            break
    if chosen is None:
        d["notes"].append("không có sát thương/hồi máu theo ATK trong kịch bản")
        return d
    code, dmg, heal = chosen
    if code in TARGETS:
        d["targetRule"], d["targetCount"] = TARGETS[code]
    else:
        d["notes"].append(f"mã mục tiêu ${code} chưa ánh xạ → front_single")
    d["dmgCoeff"] = round(dmg / 10000, 4)
    d["healCoeff"] = round(heal / 10000, 4)
    if len(segs) > 1:
        d["notes"].append("kịch bản nhiều đoạn: chỉ dùng đoạn đầu có sát thương/hồi máu")
    if any(effects[k]["Type"] not in DAMAGE_TYPES + (HEAL_TYPE,) for k in effects):
        d["notes"].append("có hiệu ứng ngoài sát thương/hồi máu (chưa ánh xạ)")
    if heal and d["targetRule"] not in ("all_allies", "ally_lowest_hp", "ally_highest_atk", "self"):
        d["notes"].append("hồi máu trên mục tiêu địch bị bỏ qua")
    return d


# TAB_Buffer Type -> handled kind. Effect Type 17 = cannot act (Stun, Sleep); 15 = SPD down; 28 = shield.
CC_EFFECT, SLOW_EFFECT, SHIELD_EFFECT = 17, 15, 28
ON_HIT = [2]          # TAB_Trigger u_Type: fires on every target hit by the skill (TargetType 1 = that target)
SELF_TARGET = 2       # TargetType 2 = the caster (u_Type [4, x, 0, 1] = after the cast)
SHIELD_BASES = {(1, 19): "atk", (1, 18): "max_hp", (3, 0): "damage"}  # u_ParamVal1[1:3] → what the shield % is taken from


def side_effects(row, triggers, buffs, effects):
    """[(sideEffect, note)] for the '&id' triggers of a skill row (CONTRACT §3.1 rule 7, markdown/hero_skills.md)."""
    found, notes = {}, []
    for amp in re.findall(r"&([\d_]+)", row.get("s_Script") or ""):
        tid = amp.split("_")[0]
        for t in triggers.get(tid, []):
            script = t.get("s_Script") or ""
            on_hit = t["u_Type"] == ON_HIT and t["TargetType"] == 1
            on_self = t["TargetType"] == SELF_TARGET and t["u_Type"][:1] == [4]
            for bid in re.findall(r"\?(\d+)", script):
                b = buffs.get(bid)
                if b is None:
                    continue
                effs = [effects[x] for x in re.findall(r"(\d{6,})", b.get("s_Script") or "") if x in effects]
                types = {e["Type"] for e in effs}
                name = b.get("s_Show") or bid
                if "$" in script or not (on_hit or on_self):
                    if types & {CC_EFFECT, SLOW_EFFECT, SHIELD_EFFECT}:
                        notes.append(f"{name}: mục tiêu/điều kiện kích hoạt riêng chưa hỗ trợ")
                    continue
                if b.get("LastTime", 0) >= 99:
                    if types & {CC_EFFECT, SLOW_EFFECT, SHIELD_EFFECT}:
                        notes.append(f"{name}: cộng dồn theo điều kiện chưa hỗ trợ")
                    continue
                target = "self" if on_self else "hit"
                # Self buffs tick down at the end of the applying turn in the original game; the engine skips that tick.
                duration = max(1, b["LastTime"] - 1) if target == "self" else b["LastTime"]
                chance = min(10000, t["Odds"] * 100)
                fx = None
                if CC_EFFECT in types:
                    fx = {"type": "cc", "statMods": []}
                elif SLOW_EFFECT in types:
                    e = next(e for e in effs if e["Type"] == SLOW_EFFECT)
                    fx = {"type": "debuff", "statMods": [{"attrId": 4, "percent": -e["u_ParamVal1"][3]}]}
                elif SHIELD_EFFECT in types:
                    e = next(e for e in effs if e["Type"] == SHIELD_EFFECT)
                    base = SHIELD_BASES.get(tuple(e["u_ParamVal1"][1:3]))
                    if base is None:
                        notes.append(f"{name}: kiểu khiên {e['u_ParamVal1']} chưa hỗ trợ")
                        continue
                    fx = {"type": "shield", "value": e["u_ParamVal1"][3], "valueBase": base, "statMods": []}
                if fx is None:
                    continue
                fx.update({"buffId": int(bid), "name": name, "target": target, "duration": duration, "chance": chance})
                key = (int(bid), target)
                if key in found:  # same buff from several (conditional) triggers → the base, lowest chance
                    found[key]["chance"] = min(found[key]["chance"], chance)
                    notes.append(f"{name}: nhiều mức tỉ lệ theo điều kiện → dùng mức thấp nhất")
                else:
                    found[key] = fx
    return list(found.values()), sorted(set(notes))


def generate_markdown():
    skills, effects = load_table("Skill", 4), load_table("Effect", 5)
    buffs, trig_rows = load_table("Buffer", 4), load_table("Trigger", 9)
    triggers = {}
    for t in trig_rows.values():
        triggers.setdefault(str(t["Triggerid"]), []).append(t)
    heroes = spec_json("heroes.md")
    data, table = {}, []
    for hid, h in heroes.items():
        entries = []
        for slot, gid in enumerate([h["NormalAttID"]] + h["u_SkillID"]):
            row_id = gid * 10 + 1 if str(gid * 10 + 1) in skills else gid
            row = skills.get(str(row_id))
            if row is None:
                entries.append({"slot": slot, "GroupID": gid, "row": None})
                continue
            ids = sorted({i for _, seg in segments(row.get("s_Script")) for i in seg})
            used = {str(i): effects[str(i)] for i in ids if str(i) in effects}
            derived = derive(row, used)
            raw_triggers, raw_buffs = {}, {}
            if derived["type"] != "passive":
                sides, side_notes = side_effects(row, triggers, buffs, effects)
                derived["sideEffects"] = sides
                derived["notes"] += side_notes
                for amp in re.findall(r"&([\d_]+)", row.get("s_Script") or ""):
                    for t in triggers.get(amp.split("_")[0], []):
                        raw_triggers.setdefault(str(t["Triggerid"]), []).append(t)
                        for bid in re.findall(r"\?(\d+)", t.get("s_Script") or ""):
                            if bid in buffs:
                                raw_buffs[bid] = buffs[bid]
                                for x in re.findall(r"(\d{6,})", buffs[bid].get("s_Script") or ""):
                                    if x in effects: used[x] = effects[x]
                # The '&' ids are triggers, not display effects: drop the "has non-damage effects" note they caused.
                derived["notes"] = [n for n in derived["notes"] if n != "có hiệu ứng ngoài sát thương/hồi máu (chưa ánh xạ)"]
            entries.append({"slot": slot, "GroupID": gid, "rowId": row_id, "row": row, "effects": used,
                            "triggers": raw_triggers, "buffs": raw_buffs, "derived": derived})
            side_text = ", ".join(f"{x['name']} ({x['target']}, {x['chance'] / 100:g}%, {x['duration']}L"
                                  + (f", {x['value'] / 100:g}% {x['valueBase']}" if x["type"] == "shield" else "")
                                  + (f", SPD {x['statMods'][0]['percent'] / 100:g}%" if x["statMods"] else "") + ")"
                                  for x in derived.get("sideEffects", []))
            pas = ", ".join(f"{'+' if b['value'] >= 0 else ''}{b['value'] / 100 if b['percent'] else b['value']}{'%' if b['percent'] else ''} attr{b['attrId']}"
                            for b in derived["statBonuses"])
            table.append([hid, h["s_Name"], slot, gid, row_id, derived["type"], row.get("s_Name", ""),
                          derived["targetRule"] + (f" ×{derived['targetCount']}" if derived["targetCount"] else ""),
                          f"{derived['dmgCoeff']:g}", f"{derived['healCoeff']:g}", derived["cooldown"], derived["startRound"],
                          derived["priority"], pas, side_text, "; ".join(derived["notes"])])
        data[hid] = entries

    lines = ["# Chiêu của tướng", "",
             f"Gồm {len(table)} chiêu của {len(heroes)} tướng trong [tướng](heroes.md), sinh bằng `python tools/gen-hero-skills.py` từ `TAB_Skill`, `TAB_Effect` "
             "(bản `dataen` trong `UnityProject/Assets/AssetResources/_Config/Lua/`, giải mã bằng `tools/lua-config-dump.py`).", "",
             "## Ánh xạ tướng → chiêu", "",
             "- `NormalAttID` và từng `u_SkillID` của tướng là `GroupID` của `TAB_Skill`; dòng chiêu có khoá `GroupID × 10 + Level` "
             "(tướng 108801 ghi thẳng khoá dòng). Dùng **Level 1** (chưa có hệ nâng chiêu — chủ dự án chốt 2026-11-28).",
             "- `Type`: 1 = đánh thường, 2 = chủ động, 3 = bị động. Chủ động kích hoạt theo `CoolDown`, `StartRound`, `Priority` của game gốc, không dùng Nộ.",
             "- Sát thương: tổng `u_ParamVal1[3] / 10000` của các dòng `TAB_Effect` ghi sau `#` trong đoạn `$mã#…` đầu tiên có sát thương/hồi máu "
             "(kịch bản mở đầu bằng `&` = các đoạn chạy nối tiếp → cộng các đoạn cùng mã; `^`/`~` = rẽ nhánh → chỉ đoạn đầu), "
             "với `Type` 0 (P.DMG) hoặc 1 (M.DMG) và `u_ParamVal1[2] = 19` (theo ATK). Hồi máu: `Type` 2, cùng quy ước. Phần sau `&` là hiệu ứng hiển thị.",
             "- **Hiệu ứng phụ** (choáng, ngủ, làm chậm, khiên): `&id` trong `s_Script` là `Triggerid` của `TAB_Trigger`; trigger có `u_Type [2]` + `TargetType 1` "
             "áp lên từng mục tiêu bị đánh trúng, `TargetType 2` + `u_Type [4,…]` áp lên người ra chiêu. `Odds` = tỉ lệ % (nhiều trigger cùng buff = mức có điều kiện "
             "→ dùng mức thấp nhất). `?id` trong script trigger là `TAB_Buffer`: `LastTime` = số lượt (buff tự thân: `LastTime − 1`, vì game gốc trừ ngay cuối lượt áp, "
             "engine thì không); `s_Script #id` trỏ `TAB_Effect`: `Type 17` = không hành động (Stun/Sleep → `cc`), `Type 15` `[2,1,5,v]` = −v bp SPD (`debuff`), "
             "`Type 28` = khiên `[1,1,19,v]` v bp ATK / `[1,1,18,v]` v bp Max HP / `[1,3,0,v]` v bp sát thương vừa gây (đều của người tạo khiên).",
             "- Chưa ánh xạ (ghi ở cột Ghi chú): hiệu ứng phụ khác (giảm giáp, giảm ATK, dấu ấn, chảy máu…), trigger có bộ chọn mục tiêu riêng (`$52?`, `$38?`…), "
             "Ngủ tỉnh khi bị đánh, điều kiện trong mô tả, "
             "kịch bản bị động (`$32`, `$46`, …), P.DMG/M.DMG, thuộc tính không có trong engine.", "",
             "### Mã mục tiêu `$mã` (suy ra từ `s_Describe`)", "",
             "| Mã | Mô tả trong game | targetRule | Số mục tiêu |", "| --- | --- | --- | --- |"]
    for code in sorted(TARGETS):
        rule, n = TARGETS[code]
        lines.append(f"| {code} | {TARGET_TEXT.get(code, '')} | `{rule}` | {n or ''} |")
    lines += ["", "Hàng trước = ô 1–2, hàng sau = ô 3–5 (giống `BattlePlaybackController`). Hàng trống thì đánh hàng còn lại.", "",
              "### Thuộc tính bị động `u_Attribute` → chỉ số engine", "",
              "| Mã (attributes.md) | Engine | Kiểu |", "| --- | --- | --- |"]
    names = {1: "HP", 2: "ATK", 3: "DEF", 4: "SPD", 101: "CritRate", 102: "CritDmg", 103: "Dodge"}
    for a in sorted(STATS):
        eng, pct = STATS[a]
        lines.append(f"| {a} | {eng} ({names[eng]}) | {'% chỉ số (bp)' if pct else 'cộng phẳng (bp với Crit/CritDmg/Dodge)'} |")
    lines += ["", "## Bảng", "",
              "| Tướng | Tên | Ô | GroupID | Dòng | Loại | s_Name | Mục tiêu | Hệ số ATK | Hồi máu | CD | Lượt đầu | Ưu tiên | Bị động | Hiệu ứng phụ | Ghi chú |",
              "| " + " | ".join(["---"] * 16) + " |"]
    for r in table:
        lines.append("| " + " | ".join(str(x).replace("|", "/") for x in r) + " |")
    lines += ["", "## JSON đầy đủ", "", "~~~json", json.dumps(data, ensure_ascii=False, indent=2), "~~~", ""]
    open(MD, "w", encoding="utf-8", newline="\n").write("\n".join(lines))
    print(f"{MD}: {len(table)} skills")


HEROES_JSON = os.path.join(ROOT, "Configs", "heroes.json")
BUFFS_JSON = os.path.join(ROOT, "Configs", "buffs.json")


def write_json(path, raw, value):
    nl = "\r\n" if "\r\n" in raw else "\n"
    open(path, "w", encoding="utf-8", newline="").write(json.dumps(value, ensure_ascii=False, indent=2).replace("\n", nl) + nl)


def apply_configs():
    """Skill config id = TAB_Skill row id (GroupID × 10 + 1): unique, and never clashes with the 6-digit ids of heroes 1001..1006."""
    data = spec_json("hero_skills.md")
    raw_s, raw_h = open(SKILLS_JSON, encoding="utf-8").read(), open(HEROES_JSON, encoding="utf-8").read()
    skills, heroes = json.loads(raw_s), json.loads(raw_h)
    raw_b = open(BUFFS_JSON, encoding="utf-8").read()
    buffs_cfg = json.loads(raw_b)
    buff_rows = {}
    hero_by_id = {h["id"]: h for h in heroes}
    keep_ids = {sid for h in heroes if str(h["id"]) not in data for sid in h["skillIds"]}  # heroes outside markdown
    placeholder = {e["GroupID"] for entries in data.values() for e in entries} - keep_ids
    skills = [s for s in skills if s["id"] not in placeholder]
    by_id = {s["id"]: s for s in skills}
    written = 0
    for hid, entries in data.items():
        ids = []
        for e in entries:
            if not e.get("row"):
                continue
            sid, d, row = e["rowId"], e["derived"], e["row"]
            element = hero_by_id.get(int(hid), {}).get("element")
            hit_fx = {"Flame": "fx_hit_fire", "Water": "fx_hit_water"}.get(element, "fx_hit_basic")
            anim = {"normal": "attack", "passive": "skill1"}.get(d["type"], "skill3" if e["slot"] >= 3 else "skill1")
            fx = "fx_shield_up" if d["type"] == "passive" else ("fx_heal_wave" if d["healCoeff"] and not d["dmgCoeff"] else hit_fx)
            name = "Attack" if d["type"] == "normal" else row.get("s_Name")
            new = {
                "id": sid,
                "name": name,
                "type": d["type"],
                "cooldown": d["cooldown"],
                "rageCost": 0,
                "dmgCoeff": d["dmgCoeff"],
                "targetRule": d["targetRule"],
                "buffIds": [],
                "animKey": anim,
                "fxKey": fx,
            }
            if d["targetCount"]: new["targetCount"] = d["targetCount"]
            if d["healCoeff"]: new["healCoeff"] = d["healCoeff"]
            if d["startRound"]: new["startRound"] = d["startRound"]
            if d["priority"]: new["priority"] = d["priority"]
            if d["type"] == "passive":
                new["trigger"] = d["trigger"]
                if d["statBonuses"]: new["statBonuses"] = d["statBonuses"]
            sides = d.get("sideEffects", [])
            new["buffIds"] = [x["buffId"] for x in sides if x["target"] == "hit"]
            if any(x["target"] == "self" for x in sides):
                new["selfBuffIds"] = [x["buffId"] for x in sides if x["target"] == "self"]
            for x in sides:
                buff = {"id": x["buffId"], "name": x["name"], "type": x["type"], "duration": x["duration"], "stackMax": 1,
                        "value": x.get("value", 0), "chance": x["chance"], "statMods": x["statMods"]}
                if x.get("valueBase"): buff["valueBase"] = x["valueBase"]
                buff_rows[x["buffId"]] = buff
            if row.get("s_Describe"): new["desc"] = row["s_Describe"]
            new["sourceId"] = sid
            if sid in by_id:
                by_id[sid].clear(); by_id[sid].update(new)
            else:
                skills.append(new); by_id[sid] = new
            ids.append(sid)
            written += 1
        if int(hid) in hero_by_id:
            hero_by_id[int(hid)]["skillIds"] = ids
    by_buff = {b["id"]: b for b in buffs_cfg}
    for bid, b in buff_rows.items():
        if bid in by_buff:
            by_buff[bid].clear(); by_buff[bid].update(b)
        else:
            buffs_cfg.append(b)
    write_json(BUFFS_JSON, raw_b, buffs_cfg)
    write_json(SKILLS_JSON, raw_s, skills)
    write_json(HEROES_JSON, raw_h, heroes)
    print(f"{SKILLS_JSON}: {written} hero skills written, {len(placeholder)} placeholder rows removed; {HEROES_JSON}: skillIds updated; "
          f"{BUFFS_JSON}: {len(buff_rows)} side-effect buffs written")


if __name__ == "__main__":
    apply_configs() if "--configs" in sys.argv else generate_markdown()
