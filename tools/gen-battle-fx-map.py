"""Generate the battle VFX map from the shipped Unity configuration and prefab assets."""
import json
from pathlib import Path
import runpy
import re

ROOT = Path(__file__).resolve().parents[1]
ASSETS = ROOT / "UnityProject/Assets"
OUT = ASSETS / "_Game/Resources/Battle/BattleFxMap.asset"
SCRIPT_GUID = "99945acfc4b94a7f825871059e18c996"
MAP_GUID = "71ad3122365a467a8b682af04b60aedc"
models = runpy.run_path(str(ROOT / "tools/gen-hero-model-map.py"))
tables = runpy.run_path(str(ROOT / "tools/gen-hero-skills.py"))


def main():
    perf = tables["load_table"]("EffectPerfor", 1)
    names = tables["load_table"]("EffectName", 1)
    skills = tables["load_table"]("Skill", 4)
    prefabs = {p.stem: p for p in (ASSETS / "AssetResources/Common/Fx").glob("*.prefab")}

    def reference(name):
        path = prefabs.get(name)
        if path is None:
            return "{fileID: 0}"
        return ("{fileID: " + models["root_game_object"](str(path)) +
                ", guid: " + models["meta_guid"](str(path)) + ", type: 3}")

    lines = [
        "%YAML 1.1", "%TAG !u! tag:unity3d.com,2011:", "--- !u!114 &11400000", "MonoBehaviour:",
        "  m_ObjectHideFlags: 0", "  m_CorrespondingSourceObject: {fileID: 0}",
        "  m_PrefabInstance: {fileID: 0}", "  m_PrefabAsset: {fileID: 0}", "  m_GameObject: {fileID: 0}",
        "  m_Enabled: 1", "  m_EditorHideFlags: 0",
        f"  m_Script: {{fileID: 11500000, guid: {SCRIPT_GUID}, type: 3}}",
        "  m_Name: BattleFxMap", "  m_EditorClassIdentifier:", "  entries:",
    ]
    matched = 0
    for key, row in sorted(perf.items(), key=lambda item: int(item[0])):
        if len(key) != 8 or row["ActionType"] not in (1, 2, 3):
            continue
        hit_ids = [i for i in row["u_HitEffect"] if i]
        cast_id = row["AttackEffect"] or row["ExtraEffect"]
        cast = names.get(str(cast_id), {})
        hit = next((names[str(i)] for i in hit_ids if str(i) in names), {})
        cast_name, hit_name = (value.get("s_EffectName", "") for value in (cast, hit))
        cast_ref, left_ref, right_ref = (reference(cast_name + suffix) if cast_name else "{fileID: 0}"
                                         for suffix in ("", "_l", "_r"))
        hit_ref = reference(hit_name)
        # Timing is stored in milliseconds from the beginning of the action.
        hit_time = next((v for v in row["u_HitTime"] if v > 0), 0)
        # Every hit of a multi-hit action, in play order (a few rows list them out of order).
        velocities = list(row["u_HitVelocityY"]) + [0] * len(row["u_HitTime"])
        hits = sorted((t, velocities[i]) for i, t in enumerate(row["u_HitTime"]) if t > 0)
        hit_times = [t for t, _ in hits]
        # Knock-up strength of each hit (u_HitVelocityY, same order as hitTimes; 0 = plain hit).
        hit_lifts = [v for _, v in hits] if any(v for _, v in hits) else []
        # When the hit prefab spawns (u_EffectTime); can be fewer than the hits (one burst for a multi-hit spin).
        effect_times = sorted(v for v in row["u_EffectTime"] if v > 0)
        scene = names.get(str(row["SceneEffect"]), {}) if row["SceneEffect"] else {}
        scene_ref = reference(scene["s_EffectName"]) if scene.get("s_EffectName") else "{fileID: 0}"
        if all(ref == "{fileID: 0}" for ref in (cast_ref, left_ref, right_ref, hit_ref)) and not hit_time:
            continue
        matched += any(ref != "{fileID: 0}" for ref in (cast_ref, left_ref, right_ref, hit_ref))
        lines.extend([
            f"  - id: {key}", f"    cast: {cast_ref}", f"    castLeft: {left_ref}",
            f"    castRight: {right_ref}", f"    hit: {hit_ref}",
            f"    hitTime: {hit_time / 1000:g}", f"    castAtTarget: {int(row['AttackEffectType'] in (2, 3, 4))}",
            f"    castLifetime: {cast.get('f_EffecTime', 2):g}", f"    hitLifetime: {hit.get('f_EffecTime', 1):g}",
            f"    melee: {int(row['WhetherMove'] == 1)}",
            f"    approachOffset: {row['SkillOffset'] / 100:g}",
            f"    facingOffset: {row['SkillYAngleOffset'] / 100:g}",
            f"    hitAnchor: {json.dumps(row['s_HitEffectPos'])}",
            # Original effect names, kept even when the prefab is missing from the asset pack, so the client can
            # play a stand-in (ProceduralBattleFx) instead of the generic sparks.
            f"    castName: {json.dumps(cast_name)}", f"    hitName: {json.dumps(hit_name)}",
            # Original action layout (EffectPerfor): preparation at home → move (MoveTime) → attack → back (BackTime).
            f"    moveType: {row['WhetherMove']}",
            f"    moveTime: {row['MoveTime'] / 1000:g}", f"    backTime: {row['BackTime'] / 1000:g}",
            f"    prepAction: {json.dumps(row['s_PreparationAction'])}",
            f"    moveAction: {json.dumps(row['s_MoveAction'])}",
            f"    attackAction: {json.dumps(row['s_AttackAction'])}",
            f"    backAction: {json.dumps(row['s_BackAction'])}",
            "    hitTimes:" + ("" if hit_times else " []"),
            *(f"    - {v / 1000:g}" for v in hit_times),
            "    hitLifts:" + ("" if hit_lifts else " []"),
            *(f"    - {v:g}" for v in hit_lifts),
            "    effectTimes:" + ("" if effect_times else " []"),
            *(f"    - {v / 1000:g}" for v in effect_times),
            f"    scene: {scene_ref}", f"    sceneType: {row['SceneEffectType'] if scene_ref != '{fileID: 0}' else 0}",
            f"    sceneDelay: {row['SceneEffectDelayTime'] / 1000:g}",
            f"    sceneLifetime: {scene.get('f_EffecTime', 2):g}",
            f"    cutIn: {int(row['SkillShowType'] == 1)}",
        ])
    lines.append("  links:")
    linked = 0
    for key, skill in sorted(skills.items(), key=lambda item: int(item[0])):
        if skill["Type"] not in (1, 2):
            continue
        perf_id = next((k for k in re.findall(r"&([0-9]+)", skill["s_Script"] or "") if len(k) == 8 and k in perf), None)
        if perf_id is None:
            continue
        lines.extend([f"  - sourceId: {key}", f"    performanceId: {perf_id}"])
        linked += 1
    OUT.write_text("\n".join(lines) + "\n", encoding="utf-8", newline="\n")
    OUT.with_suffix(".asset.meta").write_text(
        f"fileFormatVersion: 2\nguid: {MAP_GUID}\nNativeFormatImporter:\n  externalObjects: {{}}\n"
        "  mainObjectFileID: 11400000\n", encoding="utf-8", newline="\n")
    print(f"{matched} performance entries with local prefabs, {linked} skill links")


if __name__ == "__main__":
    main()
