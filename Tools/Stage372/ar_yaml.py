# Helpers shared by the Stage37.2 tools: Unity YAML document splitting/parsing and float handling.
import re, struct, yaml
DOC = re.compile(r"^--- !u!(\d+) &(-?\d+)( stripped)?$", re.M)
Loader = getattr(yaml, "CSafeLoader", yaml.SafeLoader)
RawLoader = getattr(yaml, "CBaseLoader", yaml.BaseLoader)   # every scalar stays a string (hex byte arrays keep leading zeros)

def split_docs(text):
    out = []; ms = list(DOC.finditer(text))
    for i, m in enumerate(ms):
        body = text[m.end() + 1: ms[i + 1].start() if i + 1 < len(ms) else len(text)]
        out.append((int(m.group(1)), int(m.group(2)), body))
    return out

def load_docs(path, raw=False):
    """[(classID, fileID, {TypeName: fields})] of a Unity YAML file."""
    text = open(path, encoding="utf-8").read()
    return [(cid, fid, yaml.load(body, Loader=RawLoader if raw else Loader)) for cid, fid, body in split_docs(text)]

def main_doc(path, file_id=None):
    docs = load_docs(path)
    for cid, fid, d in docs:
        if file_id is None or fid == file_id:
            return next(iter(d.values()))
    raise KeyError(f"{path}#{file_id}")

def f32(x):
    """Value as IEEE float32 bits (YAML floats are written in shortest round-trip form)."""
    if isinstance(x, str):
        x = {"Infinity": "inf", "-Infinity": "-inf", "NaN": "nan"}.get(x, x)
    return struct.unpack("<f", struct.pack("<f", float(x)))[0]

def same32(a, b):
    a, b = f32(a), f32(b)
    return (a != a and b != b) or struct.pack("<f", a) == struct.pack("<f", b) or (a == 0.0 and b == 0.0)
