"""Regenerate Configs/stages.json's 395 campaign stages (ids 1..395) from markdown/campaign.md's
table and markdown/monsters.md's TAB_Monster JSON block (main repo, reference data owned by GD),
plus the raw TAB_Drop_*.lua.bytes shards (main repo) for each stage's FirstClearReward composition.
Appends new 0-mapped itemMap entries to Configs/adventure.json for raw item ids the campaign rewards
reference that have no OPCard equivalent yet (Contract currency, equipment templates — Package D).

Usage:
    python tools/gen-campaign-stages.py <main-repo-root> [<worktree-configs-dir>]
"""
import importlib.util
import json
import re
import sys
from pathlib import Path

PLAYER_EXP_RAW_ID = 8004
# Raw ids that already equal their OPCard item id (ProgressionRules.ItemIds): no itemMap entry needed.
PASSTHROUGH_RAW_IDS = {1001}  # Ascension Crystal

ROW_RE = re.compile(
    r"^\|\s*(\d+)\s*\|\s*(.+?)\s*\|\s*(\d+)\s*\|\s*(\d+)\s*\|\s*(\d+)\s*\|\s*(\d+)\s*\|\s*(\d+)\s*\|\s*(\d+)\s*\|\s*(.+?)\s*\|$"
)


def load_lua_dump_module(main_repo_root):
    spec = importlib.util.spec_from_file_location("lua_config_dump", main_repo_root / "tools" / "lua-config-dump.py")
    mod = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(mod)
    return mod


def parse_campaign_table(path):
    rows = []
    for line in Path(path).read_text(encoding="utf-8").splitlines():
        m = ROW_RE.match(line)
        if not m:
            continue
        monsters = []
        for part in m.group(9).split(";"):
            code, pos = part.split(",")
            monsters.append((int(code), int(pos)))
        rows.append({
            "id": int(m.group(1)),
            "name": m.group(2),
            "chapter": int(m.group(3)),
            "openLevel": int(m.group(4)),
            "firstClearGroup": int(m.group(6)),
            "monsters": monsters,
        })
    rows.sort(key=lambda r: r["id"])
    assert [r["id"] for r in rows] == list(range(1, 396)), f"expected stage ids 1..395, got {len(rows)} rows"
    return rows


def parse_monsters_md(path):
    text = Path(path).read_text(encoding="utf-8")
    m = re.search(r"~~~json\n(.*?)\n~~~", text, re.S)
    return json.loads(m.group(1))


def build_enemies(monster_list, monsters_data):
    # vị trí gốc 4 không dùng (campaign.md "Giả định / ghi chú"; adventure.md giả định 2); monsterId là mã
    # TAB_Monster thật (không phải RoleShapesID, dùng để lấy chiêu/ngoại hình bên trong BattleEngine).
    kept = sorted((cp for cp in monster_list if cp[1] != 4), key=lambda cp: cp[1])
    enemies = []
    for slot, (code, pos) in enumerate(kept, start=1):
        mon = monsters_data[str(code)]
        enemies.append({"slot": slot, "monsterId": code, "level": mon["Level"]})
    return enemies


def main():
    main_repo = Path(sys.argv[1])
    configs_dir = Path(sys.argv[2]) if len(sys.argv) > 2 else Path(__file__).resolve().parent.parent / "Configs"

    lua_dump = load_lua_dump_module(main_repo)
    data_dir = main_repo / "UnityProject/Assets/AssetResources/_Config/Lua/lua/src"
    drop_files = sorted(
        (data_dir / "data").glob("TAB_Drop_*.lua.bytes"),
        key=lambda p: int(re.search(r"_(\d+)\.lua\.bytes$", p.name).group(1)),
    )
    assert drop_files, f"no TAB_Drop_*.lua.bytes under {data_dir / 'data'}"
    item_files = [data_dir / "dataen" / "TAB_Item_1.lua.bytes", data_dir / "dataen" / "TAB_Item_2.lua.bytes"]

    _, drops = lua_dump.dump([str(p) for p in drop_files])
    _, items = lua_dump.dump([str(p) for p in item_files])

    campaign_rows = parse_campaign_table(main_repo / "markdown/campaign.md")
    monsters_data = parse_monsters_md(main_repo / "markdown/monsters.md")

    with open(configs_dir / "adventure.json", encoding="utf-8") as f:
        adventure = json.load(f)
    item_map = {m["from"]: m["to"] for m in adventure["itemMap"]}
    new_map_entries = []

    def map_item(raw_id):
        if raw_id in item_map:
            return item_map[raw_id]
        if raw_id in PASSTHROUGH_RAW_IDS:
            return raw_id
        name = items.get(str(raw_id), {}).get("s_Name", f"item {raw_id}")
        new_map_entries.append({"from": raw_id, "to": 0, "name": name})
        item_map[raw_id] = 0
        return 0

    drop_by_id = {}
    for row in drops.values():
        drop_by_id.setdefault(row["DropID"], []).append(row)

    stages = []
    for row in campaign_rows:
        group = drop_by_id.get(row["firstClearGroup"], [])
        assert group, f"stage {row['id']}: firstClear group {row['firstClearGroup']} not found in TAB_Drop"
        first_clear_exp = 0
        rewards = {}
        for drop_row in group:
            assert drop_row["Weight"] == 10000 and drop_row["MinDropNum"] == drop_row["MaxDropNum"], \
                f"stage {row['id']}: firstClear group {row['firstClearGroup']} has a non-fixed drop row"
            raw_id, amount = drop_row["DropItemID"], drop_row["MinDropNum"]
            if raw_id == PLAYER_EXP_RAW_ID:
                first_clear_exp += amount
                continue
            item_id = map_item(raw_id)
            if item_id == 0:
                continue
            rewards[item_id] = rewards.get(item_id, 0) + amount

        stages.append({
            "id": row["id"],
            "name": row["name"],
            "chapter": row["chapter"],
            "openLevel": row["openLevel"],
            "playerExp": 0,
            "firstClearPlayerExp": first_clear_exp,
            "enemies": build_enemies(row["monsters"], monsters_data),
            "firstRewards": [{"itemId": k, "count": v} for k, v in sorted(rewards.items())],
            "dropRewards": [],
            "equipDrops": [],
        })

    with open(configs_dir / "stages.json", "w", encoding="utf-8", newline="\n") as f:
        json.dump(stages, f, indent=2, ensure_ascii=False)
        f.write("\n")

    if new_map_entries:
        adventure["itemMap"].extend(new_map_entries)
        with open(configs_dir / "adventure.json", "w", encoding="utf-8", newline="\n") as f:
            json.dump(adventure, f, indent=2, ensure_ascii=False)
            f.write("\n")

    print(f"stages.json: {len(stages)} stages; adventure.json: +{len(new_map_entries)} itemMap entries", file=sys.stderr)


if __name__ == "__main__":
    main()
