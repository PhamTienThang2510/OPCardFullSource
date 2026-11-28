"""Dump the config tables in UnityProject/Assets/AssetResources/_Config/Lua/lua/src/data*/TAB_*.lua.bytes as JSON.

The files are Lua 5.3 bytecode (size_t = 4, format byte 1) with the leading ESC byte replaced by "ENCIR" and every
following byte XOR 0x49. Config chunks only build constant tables, so a tiny evaluator of the main chunk is enough:
it supports the table-building opcodes and stops with an error on anything else.

Usage:
    python tools/lua-config-dump.py <TAB_X_1.lua.bytes> [<TAB_X_2.lua.bytes> ...] [--out file.json] [--stats]
"""
import json
import struct
import sys

MAGIC = b"ENCIR"
KEY = 0x49

OPS = ["MOVE", "LOADK", "LOADKX", "LOADBOOL", "LOADNIL", "GETUPVAL", "GETTABUP", "GETTABLE", "SETTABUP", "SETUPVAL",
       "SETTABLE", "NEWTABLE", "SELF", "ADD", "SUB", "MUL", "MOD", "POW", "DIV", "IDIV", "BAND", "BOR", "BXOR", "SHL",
       "SHR", "UNM", "BNOT", "NOT", "LEN", "CONCAT", "JMP", "EQ", "LT", "LE", "TEST", "TESTSET", "CALL", "TAILCALL",
       "RETURN", "FORLOOP", "FORPREP", "TFORCALL", "TFORLOOP", "SETLIST", "CLOSURE", "VARARG", "EXTRAARG"]
FIELDS_PER_FLUSH = 50


def decode(raw):
    if not raw.startswith(MAGIC):
        raise ValueError("not an ENCIR file")
    return b"\x1b" + bytes(b ^ KEY for b in raw[len(MAGIC):])


class Reader:
    def __init__(self, data):
        self.d, self.p = data, 0

    def take(self, n):
        v = self.d[self.p:self.p + n]
        if len(v) != n:
            raise EOFError("truncated chunk")
        self.p += n
        return v

    def byte(self):
        return self.take(1)[0]

    def int(self):
        return struct.unpack("<i", self.take(4))[0]

    def size_t(self):
        return struct.unpack("<I", self.take(4))[0]

    def string(self):
        n = self.byte()
        if n == 0xFF:
            n = self.size_t()
        if n == 0:
            return None
        return self.take(n - 1).decode("utf-8", errors="replace")

    def header(self):
        if self.take(4) != b"\x1bLua" or self.byte() != 0x53:
            raise ValueError("not Lua 5.3 bytecode")
        self.byte()  # format (1 in these files)
        if self.take(6) != b"\x19\x93\r\n\x1a\n":
            raise ValueError("bad LUAC_DATA")
        sizes = self.take(5)
        if tuple(sizes) != (4, 4, 4, 8, 8):
            raise ValueError(f"unexpected type sizes {tuple(sizes)}")
        if struct.unpack("<q", self.take(8))[0] != 0x5678 or struct.unpack("<d", self.take(8))[0] != 370.5:
            raise ValueError("bad LUAC_INT / LUAC_NUM")
        self.byte()  # upvalues of the main closure

    def function(self):
        f = {"source": self.string()}
        self.int(); self.int()
        f["numparams"], f["vararg"], f["maxstack"] = self.byte(), self.byte(), self.byte()
        f["code"] = [struct.unpack("<I", self.take(4))[0] for _ in range(self.int())]
        consts = []
        for _ in range(self.int()):
            t = self.byte()
            if t == 0: consts.append(None)
            elif t == 1: consts.append(bool(self.byte()))
            elif t == 3: consts.append(struct.unpack("<d", self.take(8))[0])
            elif t == 19: consts.append(struct.unpack("<q", self.take(8))[0])
            elif t in (4, 20): consts.append(self.string())
            else: raise ValueError(f"bad constant type {t}")
        f["k"] = consts
        for _ in range(self.int()):
            self.byte(); self.byte()
        f["protos"] = [self.function() for _ in range(self.int())]
        for _ in range(self.int()): self.int()                       # line info
        for _ in range(self.int()): self.string(); self.int(); self.int()  # locals
        for _ in range(self.int()): self.string()                    # upvalue names
        return f


class LuaTable:
    """Keeps array part and hash part apart so the JSON keeps Lua's shape."""
    def __init__(self):
        self.items = {}

    def set(self, k, v):
        if isinstance(k, float) and k.is_integer():
            k = int(k)
        if v is None:
            self.items.pop(k, None)
        else:
            self.items[k] = v

    def get(self, k):
        return self.items.get(k)

    def to_json(self):
        keys = list(self.items)
        n = len(keys)
        if n and all(isinstance(k, int) for k in keys) and sorted(keys) == list(range(1, n + 1)):
            return [to_json(self.items[i]) for i in range(1, n + 1)]
        if n == 0:
            return []
        return {str(k): to_json(v) for k, v in self.items.items()}


def to_json(v):
    if isinstance(v, LuaTable):
        return v.to_json()
    if isinstance(v, float) and v.is_integer():
        return int(v)
    return v


def run(f, env):
    code, k = f["code"], f["k"]
    R = [None] * (f["maxstack"] + 256)
    rk = lambda x: k[x & 0xFF] if x & 0x100 else R[x]
    pc = 0
    while pc < len(code):
        i = code[pc]; pc += 1
        op, a, c, b, bx = i & 0x3F, (i >> 6) & 0xFF, (i >> 14) & 0x1FF, (i >> 23) & 0x1FF, i >> 14
        name = OPS[op] if op < len(OPS) else f"OP{op}"
        if name == "LOADK": R[a] = k[bx]
        elif name == "LOADKX": R[a] = k[code[pc] >> 6]; pc += 1
        elif name == "LOADBOOL":
            R[a] = bool(b)
            if c: pc += 1
        elif name == "LOADNIL":
            for j in range(a, a + b + 1): R[j] = None
        elif name == "MOVE": R[a] = R[b]
        elif name == "NEWTABLE": R[a] = LuaTable()
        elif name == "SETTABLE": R[a].set(rk(b), rk(c))
        elif name == "GETTABLE": R[a] = R[b].get(rk(c)) if isinstance(R[b], LuaTable) else None
        elif name == "SETLIST":
            n = b if b else 0
            if c == 0: c = code[pc] >> 6; pc += 1
            base = (c - 1) * FIELDS_PER_FLUSH
            for j in range(1, n + 1): R[a].set(base + j, R[a + j])
        elif name == "SETTABUP": env[rk(b)] = rk(c)
        elif name == "GETTABUP": R[a] = env.get(rk(c))
        elif name == "UNM": R[a] = -R[b]
        elif name == "TEST":
            truthy = R[a] is not None and R[a] is not False
            if truthy != bool(c): pc += 1
        elif name == "TESTSET":
            truthy = R[b] is not None and R[b] is not False
            if truthy == bool(c): R[a] = R[b]
            else: pc += 1
        elif name == "RETURN":
            return R[a] if b == 2 else (R[a:a + b - 1] if b > 2 else None)
        elif name == "JMP": pc += bx - 131071
        else:
            raise NotImplementedError(f"opcode {name} at pc {pc - 1}")
    return None


def with_field_names(tab):
    """TAB_X[-1] = {field names}; every other row is a positional array → {name: value}."""
    if not isinstance(tab, LuaTable) or not isinstance(tab.get(-1), LuaTable):
        return to_json(tab)
    names = to_json(tab.get(-1))
    out = {}
    for key, row in tab.items.items():
        if key == -1:
            continue
        vals = to_json(row)
        if isinstance(vals, list):
            out[str(key)] = {names[i]: vals[i] for i in range(min(len(names), len(vals)))}
        else:  # sparse row (nil holes): keys are 1-based positions
            out[str(key)] = {names[int(i) - 1]: v for i, v in vals.items() if int(i) - 1 < len(names)}
    return out


def load(path):
    r = Reader(decode(open(path, "rb").read()))
    r.header()
    return r.function()


def dump(paths):
    """Runs every chunk in order in one shared global table (TAB_X_2.. extend the TAB_X built by TAB_X_1)."""
    env, mains, ret = {}, [], None
    for path in paths:
        main = load(path)
        mains.append(main)
        r = run(main, env)
        ret = r if r is not None else ret
    tables = [v for v in env.values() if isinstance(v, LuaTable)]
    tab = tables[0] if len(tables) == 1 else (ret if isinstance(ret, LuaTable) else LuaTable())
    return mains, with_field_names(tab)


def stats(main):
    from collections import Counter
    c = Counter(OPS[i & 0x3F] if (i & 0x3F) < len(OPS) else (i & 0x3F) for i in main["code"])
    return {"instructions": len(main["code"]), "constants": len(main["k"]), "protos": len(main["protos"]), "ops": dict(c)}


if __name__ == "__main__":
    args = sys.argv[1:]
    if not args:
        sys.exit(__doc__)
    out_path = args[args.index("--out") + 1] if "--out" in args else None
    files = [a for a in args if not a.startswith("--") and a != out_path]
    mains, data = dump(files)
    if "--stats" in args:
        for m in mains:
            print(json.dumps(stats(m)), file=sys.stderr)
    out = json.dumps(data, ensure_ascii=False, indent=1)
    if out_path:
        open(out_path, "w", encoding="utf-8").write(out)
        print(f"{out_path}: {len(data)} rows", file=sys.stderr)
    else:
        print(out[:3000])
