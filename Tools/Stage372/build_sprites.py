# Stage37.2: writes native Sprite assets (Unity YAML) from the exact APK Sprite data in Recovery372/UI/SpriteData.json.
# Sprites packed into a SpriteAtlas get the atlas render-data entry (texture, rects, offsets, settings, uvTransform) merged
# into m_RD, which is exactly the binding the engine performs at runtime; geometry, rect, pivot, border, PPU, physics shape
# and everything else come from the Sprite object unchanged. The texture reference points at the project's copy of the
# APK texture (Recovery351, same APK key). Usage: python3 -I build_sprites.py <project root>
import sys, os, json, re, hashlib, struct
proj = sys.argv[1]
OUT = "Assets/ParkProject/Recovery372"
P = lambda *a: os.path.join(proj, *a)
data = json.load(open(P(OUT, "UI/SpriteData.json")))
def f(v):
    if isinstance(v, str): return v
    if isinstance(v, bool): return str(int(v))
    if isinstance(v, float):
        x = struct.unpack("<f", struct.pack("<f", v))[0]
        r = repr(x); return r[:-2] if r.endswith(".0") else r
    return str(v)
def v2(d): return "{x: %s, y: %s}" % (f(d["x"]), f(d["y"]))
def v3(d): return "{x: %s, y: %s, z: %s}" % (f(d["x"]), f(d["y"]), f(d["z"]))
def v4(d): return "{x: %s, y: %s, z: %s, w: %s}" % (f(d["x"]), f(d["y"]), f(d["z"]), f(d["w"]))
def rect(d, ind):
    return [f"{ind}serializedVersion: 2", f"{ind}x: {f(d['x'])}", f"{ind}y: {f(d['y'])}", f"{ind}width: {f(d['width'])}", f"{ind}height: {f(d['height'])}"]
def guidtxt(g): return "".join(f"{g[f'data[{i}]']:08x}"[::-1] for i in range(4))
def hexbytes(v):
    if isinstance(v, dict) and "hex" in v: return v["hex"]
    return bytes(x & 0xFF for x in v).hex()
def meta_guid(path):
    m = re.search(r"^guid: ([0-9a-f]{32})", open(P(path) + ".meta").read(), re.M); return m.group(1)
def rd_lines(rd, tex_ref, ind="    "):
    L = [f"{ind}serializedVersion: 3", f"{ind}texture: {tex_ref}", f"{ind}alphaTexture: {{fileID: 0}}", f"{ind}secondaryTextures: []"]
    sm = rd["m_SubMeshes"]
    L.append(f"{ind}m_SubMeshes:" + ("" if sm else " []"))
    for s in sm:
        L += [f"{ind}- serializedVersion: 2", f"{ind}  firstByte: {s['firstByte']}", f"{ind}  indexCount: {s['indexCount']}", f"{ind}  topology: {s['topology']}",
              f"{ind}  baseVertex: {s['baseVertex']}", f"{ind}  firstVertex: {s['firstVertex']}", f"{ind}  vertexCount: {s['vertexCount']}", f"{ind}  localAABB:",
              f"{ind}    m_Center: {v3(s['localAABB']['m_Center'])}", f"{ind}    m_Extent: {v3(s['localAABB']['m_Extent'])}"]
    L.append(f"{ind}m_IndexBuffer: {hexbytes(rd['m_IndexBuffer'])}")
    vd = rd["m_VertexData"]; raw = hexbytes(vd["m_DataSize"])
    L += [f"{ind}m_VertexData:", f"{ind}  serializedVersion: 3", f"{ind}  m_VertexCount: {vd['m_VertexCount']}", f"{ind}  m_Channels:"]
    for c in vd["m_Channels"]:
        L += [f"{ind}  - stream: {c['stream']}", f"{ind}    offset: {c['offset']}", f"{ind}    format: {c['format']}", f"{ind}    dimension: {c['dimension']}"]
    L += [f"{ind}  m_DataSize: {len(raw) // 2}", f"{ind}  _typelessdata: {raw}"]
    bp = rd.get("m_Bindpose") or []
    L.append(f"{ind}m_Bindpose:" + ("" if bp else " []"))
    for m in bp:
        L.append(f"{ind}- " + "{" + ", ".join(f"e{r}{c}: {f(m[f'e{r}{c}'])}" for r in range(4) for c in range(4)) + "}")
    return L
def atlas_part(rd, ind="    "):
    return ([f"{ind}textureRect:"] + rect(rd["textureRect"], ind + "  ") +
            [f"{ind}textureRectOffset: {v2(rd['textureRectOffset'])}", f"{ind}atlasRectOffset: {v2(rd['atlasRectOffset'])}",
             f"{ind}settingsRaw: {rd['settingsRaw']}", f"{ind}uvTransform: {v4(rd['uvTransform'])}", f"{ind}downscaleMultiplier: {f(rd['downscaleMultiplier'])}"])
EMPTY_RD = ["    serializedVersion: 3", "    texture: {fileID: 0}", "    alphaTexture: {fileID: 0}", "    secondaryTextures: []", "    m_SubMeshes: []", "    m_IndexBuffer: ",
            "    m_VertexData:", "      serializedVersion: 3", "      m_VertexCount: 0", "      m_Channels: []", "      m_DataSize: 0", "      _typelessdata: ", "    m_Bindpose: []",
            "    textureRect:", "      serializedVersion: 2", "      x: 0", "      y: 0", "      width: 0", "      height: 0", "    textureRectOffset: {x: 0, y: 0}",
            "    atlasRectOffset: {x: 0, y: 0}", "    settingsRaw: 0", "    uvTransform: {x: 0, y: 0, z: 0, w: 0}", "    downscaleMultiplier: 0"]
n = 0; missing = []
for s in data["sprites"]:
    d = s["data"]; rd = d["m_RD"]
    if not s.get("texturePath") or not os.path.exists(P(s["texturePath"]) + ".meta"): missing.append(s["key"]); continue
    tex_ref = "{fileID: 2800000, guid: %s, type: 3}" % meta_guid(s["texturePath"])
    bound = s.get("boundRD") or rd
    rk = d["m_RenderDataKey"]
    L = ["%YAML 1.1", "%TAG !u! tag:unity3d.com,2011:", "--- !u!213 &21300000", "Sprite:", "  m_ObjectHideFlags: 0", "  m_CorrespondingSourceObject: {fileID: 0}",
         "  m_PrefabInstance: {fileID: 0}", "  m_PrefabAsset: {fileID: 0}", f"  m_Name: {d['m_Name']}", "  m_Rect:"] + rect(d["m_Rect"], "    ") + [
         f"  m_Offset: {v2(d['m_Offset'])}", f"  m_Border: {v4(d['m_Border'])}", f"  m_PixelsToUnits: {f(d['m_PixelsToUnits'])}", f"  m_Pivot: {v2(d['m_Pivot'])}",
         f"  m_Extrude: {d['m_Extrude']}", f"  m_IsPolygon: {int(d['m_IsPolygon'])}", "  m_AtlasName: ", "  m_PackingTag: ", "  m_RenderDataKey:",
         f"    {guidtxt(rk[0])}: {rk[1]}"]
    tags = d.get("m_AtlasTags") or []
    L.append("  m_AtlasTags:" + ("" if tags else " []")); L += [f"  - {t}" for t in tags]
    L.append("  m_SpriteAtlas: {fileID: 0}")
    L.append("  m_RD:"); L += rd_lines(rd, tex_ref) + atlas_part(bound)
    L.append("  m_AtlasRD:"); L += EMPTY_RD
    ps = d.get("m_PhysicsShape") or []
    L.append("  m_PhysicsShape:" + ("" if ps else " []"))
    for poly in ps:
        if not poly: L.append("  - []"); continue
        L.append(f"  - - {v2(poly[0])}"); L += [f"    - {v2(p)}" for p in poly[1:]]
    L += ["  m_Bones: []", "  m_SpriteID: ", ""]
    out = P(s["path"]); os.makedirs(os.path.dirname(out), exist_ok=True)
    open(out, "w", encoding="utf-8").write("\n".join(L))
    g = hashlib.md5(("ParkProject.Recovery372:" + s["key"]).encode()).hexdigest()
    open(out + ".meta", "w").write(f"fileFormatVersion: 2\nguid: {g}\nNativeFormatImporter:\n  externalObjects: {{}}\n  mainObjectFileID: 21300000\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n")
    n += 1
idx_path = P(OUT, "AssetIndex.json"); idx = json.load(open(idx_path))
for s in data["sprites"]:
    e = idx["assets"].get(s["key"])
    if e and s["key"] not in missing: e["guid"] = hashlib.md5(("ParkProject.Recovery372:" + s["key"]).encode()).hexdigest()
json.dump(idx, open(idx_path, "w"), indent=1, ensure_ascii=False)
print("sprites written:", n, "missing texture:", missing)
