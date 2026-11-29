"""Restore the bone paths of the hero animation clips in UnityProject/Assets/AssetResources.

The asset pack's .anim files name every curve whose path the extractor could not resolve
`path_0x<CRC32>_<junk>` (e.g. `path: path_0x915E5EBC_svqVpTH`). Unity binds curves by path string,
so those curves animate nothing: secondary bones (hair, capes, Buggy's detached body parts, Luffy's
stretching arm) and the prop rigs (Buggy's cannon / bomb / knives, Kid's arm, Jinbe's shark, ...)
stand still. The hash is CRC32 of the real path, so it is resolved against every transform path
of the hero model (Heros/<key>/Model/<key>.prefab) and of its prop prefabs
(_Config/Data/models/heros/<key>/<key>@*.prefab), and rewritten in place.

AssetResources is not in git: run this again after re-importing the asset pack.
Usage: python tools/fix-anim-paths.py
"""
import os
import re
import sys
import zlib

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
AR = os.path.join(ROOT, "UnityProject", "Assets", "AssetResources")
HASHED = re.compile(r"^([ \t]*path: )path_0x([0-9A-Fa-f]+)_\w*(?=\r?$)", re.M)


def transform_paths(prefab):
    """Every transform path below the prefab root ('' for the root itself)."""
    with open(prefab, encoding="utf-8", errors="ignore") as fh:
        text = fh.read()
    names, go_of, father = {}, {}, {}
    for block in re.split(r"\n--- ", text):
        m = re.match(r"!u!(\d+) &(-?\d+)", block)
        if not m:
            continue
        cls, fid = m.groups()
        if cls == "1":
            names[fid] = re.search(r"m_Name: (.*)", block).group(1).strip()
        elif cls == "4":
            go_of[fid] = re.search(r"m_GameObject: \{fileID: (-?\d+)\}", block).group(1)
            father[fid] = re.search(r"m_Father: \{fileID: (-?\d+)\}", block).group(1)
    paths = set()
    for t in go_of:
        parts, cur = [], t
        while cur in go_of and father.get(cur) != "0":
            parts.append(names.get(go_of[cur], ""))
            cur = father[cur]
        path = "/".join(reversed(parts))
        paths.add(path)
        # Clips may be authored relative to a child of the root (the node holding the Animator).
        while "/" in path:
            path = path.split("/", 1)[1]
            paths.add(path)
    return paths


def yaml_scalar(value):
    if value == "" or re.search(r"[:#]\s|^[\s!&*\-?{}\[\],#|>@`\"'%]|\s$|:$", value):
        return "'" + value.replace("'", "''") + "'"
    return value


def main():
    heros = os.path.join(AR, "Heros")
    fixed_files = fixed_paths = unresolved = 0
    for key in sorted(os.listdir(heros)):
        anim_dir = os.path.join(heros, key, "Anim")
        prefab = os.path.join(heros, key, "Model", key + ".prefab")
        if not os.path.isdir(anim_dir):
            continue
        paths = transform_paths(prefab) if os.path.exists(prefab) else set()
        props = os.path.join(AR, "_Config", "Data", "models", "heros", key)
        if os.path.isdir(props):
            for name in os.listdir(props):
                if name.endswith(".prefab"):
                    paths |= transform_paths(os.path.join(props, name))
        table = {zlib.crc32(p.encode("utf-8")): p for p in paths}
        for name in sorted(os.listdir(anim_dir)):
            if not name.endswith(".anim"):
                continue
            path = os.path.join(anim_dir, name)
            with open(path, encoding="utf-8", newline="") as fh:
                text = fh.read()
            count = [0, 0]

            def resolve(m):
                real = table.get(int(m.group(2), 16))
                if real is None:
                    count[1] += 1
                    return m.group(0)
                count[0] += 1
                return m.group(1) + yaml_scalar(real)

            new = HASHED.sub(resolve, text)
            unresolved += count[1]
            if new != text:
                with open(path, "w", encoding="utf-8", newline="") as fh:
                    fh.write(new)
                fixed_files += 1
                fixed_paths += count[0]
    print(f"restored {fixed_paths} curve paths in {fixed_files} clips; {unresolved} left unresolved")


if __name__ == "__main__":
    sys.exit(main())
