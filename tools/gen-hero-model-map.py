"""Generate UnityProject/Assets/_Game/Resources/Battle/HeroModelMap.asset.

Maps every `modelKey` in Configs/heroes.json that has a prefab to it:
UnityProject/Assets/AssetResources/Heros/<modelKey>/Model/<modelKey>.prefab and references the
Game/Hero Toon shader, so only the models in use (and the shader) ship in builds.
See docs/ARCHITECTURE.md.

Usage: python tools/gen-hero-model-map.py
"""
import json
import os
import re
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ASSETS = os.path.join(ROOT, "UnityProject", "Assets")
HEROS = os.path.join(ASSETS, "AssetResources", "Heros")
HEROES_JSON = os.path.join(ROOT, "Configs", "heroes.json")
SHADER = os.path.join(ASSETS, "_Game", "Materials", "HeroToon.shader")
OUT = os.path.join(ASSETS, "_Game", "Resources", "Battle", "HeroModelMap.asset")
SCRIPT_GUID = "0c48c5871d544ceb91824255e8bf5237"  # _Game/Scripts/Battle/HeroModelMap.cs
ASSET_GUID = "4d9bbedfed914266ad53d190c8934e5b"


def meta_guid(path):
    with open(path + ".meta", encoding="utf-8") as fh:
        for line in fh:
            if line.startswith("guid:"):
                return line.split()[1]
    raise ValueError("no guid in " + path + ".meta")


def root_game_object(prefab_path):
    """fileID of the prefab's root GameObject: the one whose Transform has no parent."""
    with open(prefab_path, encoding="utf-8", errors="ignore") as fh:
        text = fh.read()
    for block in re.split(r"\n--- ", text):
        if not block.startswith("!u!4 ") or "m_Father: {fileID: 0}" not in block:
            continue
        m = re.search(r"m_GameObject: \{fileID: (-?\d+)\}", block)
        if m:
            return m.group(1)
    raise ValueError("no root GameObject in " + prefab_path)


def main():
    with open(HEROES_JSON, encoding="utf-8") as fh:
        heroes = json.load(fh)
    keys = sorted({h["modelKey"] for h in heroes if h.get("modelKey")})
    lines = [
        "%YAML 1.1",
        "%TAG !u! tag:unity3d.com,2011:",
        "--- !u!114 &11400000",
        "MonoBehaviour:",
        "  m_ObjectHideFlags: 0",
        "  m_CorrespondingSourceObject: {fileID: 0}",
        "  m_PrefabInstance: {fileID: 0}",
        "  m_PrefabAsset: {fileID: 0}",
        "  m_GameObject: {fileID: 0}",
        "  m_Enabled: 1",
        "  m_EditorHideFlags: 0",
        f"  m_Script: {{fileID: 11500000, guid: {SCRIPT_GUID}, type: 3}}",
        "  m_Name: HeroModelMap",
        "  m_EditorClassIdentifier: ",
        f"  toonShader: {{fileID: 4800000, guid: {meta_guid(SHADER)}, type: 3}}",
        "  entries:",
    ]
    # Only part of the original model folders were shipped with the asset pack: modelKeys without a prefab keep
    # the placeholder body (UnitView) instead of failing the whole map.
    missing = [k for k in keys if not os.path.exists(os.path.join(HEROS, k, "Model", k + ".prefab"))]
    keys = [k for k in keys if k not in missing]
    for key in keys:
        prefab = os.path.join(HEROS, key, "Model", key + ".prefab")
        lines.append(f"  - key: {key}")
        lines.append(f"    prefab: {{fileID: {root_game_object(prefab)}, guid: {meta_guid(prefab)}, type: 3}}")
    # Props: a state "<base>_<name>" (e.g. Buggy's skill_1_3_zhadan bomb, skill_3_3_dapao cannon) with a rig
    # _Config/Data/models/heros/<key>/<key>@<state>.prefab plays alongside the hero's <base> state.
    lines.append("  props:")
    props = 0
    for key in keys:
        anim_dir = os.path.join(HEROS, key, "Anim")
        rig_dir = os.path.join(ASSETS, "AssetResources", "_Config", "Data", "models", "heros", key)
        if not os.path.isdir(anim_dir) or not os.path.isdir(rig_dir):
            continue
        states = sorted(f[:-5] for f in os.listdir(anim_dir) if f.endswith(".anim"))
        for state in states:
            base = next((b for b in states if b != state and state.startswith(b + "_")
                         and not state[len(b) + 1:].isdigit()), None)
            rig = os.path.join(rig_dir, f"{key}@{state}.prefab")
            if base is None or not os.path.exists(rig):
                continue
            clip = os.path.join(anim_dir, state + ".anim")
            lines.append(f"  - key: {key}")
            lines.append(f"    state: {base}")
            lines.append(f"    prefab: {{fileID: {root_game_object(rig)}, guid: {meta_guid(rig)}, type: 3}}")
            lines.append(f"    clip: {{fileID: 7400000, guid: {meta_guid(clip)}, type: 2}}")
            props += 1
    os.makedirs(os.path.dirname(OUT), exist_ok=True)
    with open(OUT, "w", encoding="utf-8", newline="\n") as fh:
        fh.write("\n".join(lines) + "\n")
    if not os.path.exists(OUT + ".meta"):
        with open(OUT + ".meta", "w", encoding="utf-8", newline="\n") as fh:
            fh.write(f"fileFormatVersion: 2\nguid: {ASSET_GUID}\nNativeFormatImporter:\n"
                     "  externalObjects: {}\n  mainObjectFileID: 11400000\n  userData: \n"
                     "  assetBundleName: \n  assetBundleVariant: \n")
    print(f"wrote {len(keys)} models + {props} props -> {os.path.relpath(OUT, ROOT)}; {len(missing)} modelKeys without a prefab "
          f"use placeholders: {' '.join(missing)}")


if __name__ == "__main__":
    sys.exit(main())
