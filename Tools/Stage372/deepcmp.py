# Generic deep comparison of a UnityPy type-tree dict against the same object as parsed from Unity YAML.
import struct
from ar_yaml import same32

def deep_compare(apk, ar, path="", out=None, float_paths=None, limit=50):
    """Collects differences between APK (type tree) and AR (YAML) values. Floats compared as float32 bit patterns."""
    if out is None: out = []
    if len(out) >= limit: return out
    if isinstance(apk, dict):
        if apk and all(k.startswith("bytes[") for k in apk):
            apk = {"bytes": [apk[f"bytes[{i}]"] for i in range(len(apk))]}
        if set(apk) == {"data[0]", "data[1]", "data[2]", "data[3]"} and isinstance(ar, str):
            # GUID: four uint32 words; Unity writes each word as 8 hex digits, least significant nibble first
            a = "".join(f"{apk[f'data[{i}]']:08x}"[::-1] for i in range(4)); b = "".join(f"{apk[f'data[{i}]']:08x}" for i in range(4))
            if ar.lower() not in (a, b): out.append(f"{path}: guid differs")
            return out
        if set(apk) == {"bytes"} and isinstance(ar, str):
            # Hash128: 16 bytes written as 32 hex digits
            b = bytes(x & 0xFF for x in apk["bytes"])
            if ar.lower() not in (b.hex(), b"".join(b[i:i + 4][::-1] for i in range(0, 16, 4)).hex()): out.append(f"{path}: hash differs")
            return out
        if isinstance(ar, dict) and set(apk) == {"bytes"} and "Hash" in ar:
            return deep_compare(apk, ar["Hash"], path, out, float_paths, limit)
        if not isinstance(ar, dict): out.append(f"{path}: dict vs {type(ar).__name__}"); return out
        for k, v in apk.items():
            if k in ("m_ObjectHideFlags", "m_Name") and path == "": continue
            if k == "m_DataSize" and isinstance(v, (bytes, bytearray, list)) and "_typelessdata" in ar or (k == "m_DataSize" and isinstance(v, (bytes, bytearray, list)) and len(v) == 0):
                b = bytes(v) if not isinstance(v, list) else bytes(x & 0xFF for x in v)
                if int(ar.get("m_DataSize") or 0) != len(b) or (ar.get("_typelessdata") or "").lower() != b.hex(): out.append(f"{path}.m_DataSize: vertex bytes differ")
                continue
            if k not in ar:
                out.append(f"{path}.{k}: missing in AR"); continue
            deep_compare(v, ar[k], f"{path}.{k}", out, float_paths, limit)
        return out
    if isinstance(apk, (list, tuple)):
        if isinstance(ar, str) and ar and all(isinstance(x, (int, bool)) for x in apk):
            # integer arrays are written as little-endian hex strings in Unity YAML (element width = 1, 2, 4 or 8 bytes)
            nbytes = len(ar) // 2
            w = nbytes // len(apk) if apk and nbytes % len(apk) == 0 else 0
            if w not in (1, 2, 4, 8): out.append(f"{path}: hex length {nbytes} for {len(apk)} elements"); return out
            hx = b"".join((int(x) & ((1 << (8 * w)) - 1)).to_bytes(w, "little") for x in apk).hex()
            if hx != ar.lower(): out.append(f"{path}: hex values differ")
            return out
        if isinstance(ar, dict) and len(apk) == 2 and isinstance(apk[0], dict) and not isinstance(apk[1], (list, dict)) and len(ar) == 1:
            # a single std::pair (e.g. Sprite.m_RenderDataKey = (GUID, fileID)) written as a one-entry mapping
            (k2, v2), = ar.items()
            deep_compare(apk[0], k2, f"{path}.first", out, float_paths, limit); deep_compare(apk[1], v2, f"{path}.second", out, float_paths, limit)
            return out
        if isinstance(ar, dict) and all(isinstance(x, (list, tuple)) and len(x) == 2 for x in apk):
            # pair lists (std::map / TOS) are written as YAML mappings
            items = list(ar.items())
            if len(items) != len(apk): out.append(f"{path}: len {len(apk)} vs {len(items)}"); return out
            for i, ((k1, v1), (k2, v2)) in enumerate(zip(apk, items)):
                deep_compare(k1, k2, f"{path}[{i}].key", out, float_paths, limit); deep_compare(v1, v2, f"{path}[{i}].value", out, float_paths, limit)
            return out
        if ar is None or ar == "": ar = []
        if not isinstance(ar, list): out.append(f"{path}: list vs {type(ar).__name__}"); return out
        if len(apk) != len(ar): out.append(f"{path}: len {len(apk)} vs {len(ar)}"); return out
        for i, (x, y) in enumerate(zip(apk, ar)):
            deep_compare(x, y, f"{path}[{i}]", out, float_paths, limit)
            if len(out) >= limit: break
        return out
    if isinstance(apk, bool): apk = int(apk)
    if isinstance(apk, float):
        if not same32(apk, ar): out.append(f"{path}: {apk!r} vs {ar!r}")
        return out
    if isinstance(apk, int):
        try:
            if int(ar) != apk:
                # signed/unsigned views of the same 32-bit value
                if (int(ar) & 0xFFFFFFFF) != (apk & 0xFFFFFFFF): out.append(f"{path}: {apk} vs {ar}")
        except (TypeError, ValueError): out.append(f"{path}: {apk} vs {ar!r}")
        return out
    if isinstance(apk, str):
        if (ar or "") != apk: out.append(f"{path}: {apk!r} vs {ar!r}")
        return out
    if isinstance(apk, (bytes, bytearray)):
        if bytes(apk).hex() != (ar or "").lower(): out.append(f"{path}: bytes differ ({len(apk)} vs {len(ar or '') // 2})")
        return out
    return out
