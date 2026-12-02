"""Regenerate progression.json's player-level table (playerMaxLevel/playerExpToNext) and
idle.rates from docs/gdd/tham-khao/cap-nguoi-choi-goc.txt and treo-may-goc.txt (main repo,
reference data owned by GD/Kien truc su, read-only).

Usage:
    python tools/gen-player-progression.py <main-repo-root> [<progression.json path>]
"""
import json
import sys
from pathlib import Path


def player_exp_to_next(path):
    rows = []
    with open(path, encoding="utf-8") as f:
        lines = [l for l in f.read().splitlines() if l and not l.startswith("#") and "|" in l]
    for line in lines[1:]:  # skip "level|exp|tichLuy" header
        level, exp, _ = line.split("|")
        rows.append((int(level), int(exp)))
    rows.sort(key=lambda r: r[0])
    assert [r[0] for r in rows] == list(range(1, 201)), "expected levels 1..200"
    return [exp for level, exp in rows if level < 200]


def idle_rates(path, stage_count):
    rows = []
    with open(path, encoding="utf-8") as f:
        lines = [l for l in f.read().splitlines() if l and not l.startswith("#")]
    for line in lines:
        stage, belly, hero_exp, player_exp, _contract = (int(x) for x in line.split())
        if stage <= stage_count:
            rows.append({
                "stageId": stage,
                "goldPerHour": belly * 60,
                "expPerHour": player_exp * 60,
                "heroExpPerHour": hero_exp * 60,
            })
    rows.sort(key=lambda r: r["stageId"])
    assert [r["stageId"] for r in rows] == list(range(1, stage_count + 1))
    return rows


def main():
    repo_root = Path(sys.argv[1])
    out_path = Path(sys.argv[2]) if len(sys.argv) > 2 else Path(__file__).resolve().parent.parent / "Configs" / "progression.json"
    stage_count = int(sys.argv[3]) if len(sys.argv) > 3 else 395

    to_next = player_exp_to_next(repo_root / "docs/gdd/tham-khao/cap-nguoi-choi-goc.txt")
    rates = idle_rates(repo_root / "docs/gdd/tham-khao/treo-may-goc.txt", stage_count)

    with open(out_path, encoding="utf-8") as f:
        cfg = json.load(f)

    cfg["playerMaxLevel"] = len(to_next) + 1
    cfg["playerExpToNext"] = to_next

    stages_path = out_path.parent / "stages.json"
    with open(stages_path, encoding="utf-8") as f:
        stage_ids = {s["id"] for s in json.load(f)}
    if all(r["stageId"] in stage_ids for r in rates):
        fallback = [r for r in cfg["idle"]["rates"] if r["stageId"] == 0]
        cfg["idle"]["rates"] = fallback + rates
    else:
        print(f"skipping idle.rates: {stages_path} does not have stage ids 1..{stage_count} yet", file=sys.stderr)

    with open(out_path, "w", encoding="utf-8", newline="\n") as f:
        json.dump(cfg, f, indent=2, ensure_ascii=False)
        f.write("\n")


if __name__ == "__main__":
    main()
