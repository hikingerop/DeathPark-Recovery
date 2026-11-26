# Stage37.2: compares Unity's view of the imported UI assets (Logs/Stage372_Dump.json) with the APK data:
# sprites (rect, pivot, border, PPU, texture = project copy of the APK texture, texture rect, vertex/triangle counts,
# packed flag) and fonts (TTF bytes = APK m_FontData, font names, size). Usage: verify_unity_ui.py <project root> <out.json>
import sys, os, json, struct, hashlib
proj, out = sys.argv[1:3]
P = lambda *a: os.path.join(proj, *a)
dump = json.load(open(P("Logs/Stage372_Dump.json")))
idx = json.load(open(P("Assets/ParkProject/Recovery372/AssetIndex.json")))["assets"]
sd = {s["path"]: s for s in json.load(open(P("Assets/ParkProject/Recovery372/UI/SpriteData.json")))["sprites"]}
f32 = lambda x: struct.unpack("<f", struct.pack("<f", float(x)))[0]
def eq(a, b, tol=0.0): return all(abs(f32(x) - f32(y)) <= tol * max(1.0, abs(f32(y))) for x, y in zip(a, b))
res = {"sprites": {}, "fonts": {}}; bad = 0
for p, s in sd.items():
    u = dump["sprites"].get(p); d = s["data"]; rd = s.get("boundRD") or d["m_RD"]; P_ = []
    if u is None: P_.append("not loaded")
    else:
        r = d["m_Rect"]
        if not eq(u["rect"], [r["x"], r["y"], r["width"], r["height"]]): P_.append(f"rect {u['rect']}")
        if not eq(u["pivot"], [d["m_Pivot"]["x"] * r["width"], d["m_Pivot"]["y"] * r["height"]], 1e-6): P_.append(f"pivot {u['pivot']}")
        b = d["m_Border"]
        if not eq(u["border"], [b["x"], b["y"], b["z"], b["w"]]): P_.append("border")
        if not eq([u["ppu"]], [d["m_PixelsToUnits"]]): P_.append("ppu")
        if u["texture"] != s["texturePath"]: P_.append(f"texture {u['texture']}")
        tr = rd["textureRect"]
        if not isinstance(u["textureRect"], list) or not eq(u["textureRect"], [tr["x"], tr["y"], tr["width"], tr["height"]]): P_.append(f"textureRect {u['textureRect']}")
        if u["vertices"] != d["m_RD"]["m_VertexData"]["m_VertexCount"]: P_.append("vertices")
        if u["triangles"] != sum(sm["indexCount"] for sm in d["m_RD"]["m_SubMeshes"]): P_.append("triangles")
        if u["packed"] != bool(rd["settingsRaw"] & 1): P_.append("packed flag")
        if u["physicsShapes"] != len(d.get("m_PhysicsShape") or []): P_.append("physics shapes")
    res["sprites"][s["key"]] = {"path": p, "status": "EXACT" if not P_ else "MISMATCH", "problems": P_}
    bad += bool(P_)
for k, e in idx.items():
    if e["type"] == "Font" and e.get("path"):
        u = dump["fonts"].get(e["path"]); P_ = []
        data = open(P(e["path"]), "rb").read()
        if hashlib.sha256(data).hexdigest() != e["sha256"]: P_.append("ttf bytes")
        if u is None: P_.append("not loaded")
        else:
            if u["fontNames"] != e["fontNames"]: P_.append(f"fontNames {u['fontNames']}")
            if u["fontSize"] != int(e["fontSize"]): P_.append(f"fontSize {u['fontSize']}")
        res["fonts"][k] = {"path": e["path"], "status": "EXACT" if not P_ else "MISMATCH", "problems": P_, "unityLineHeight": u and u["lineHeight"], "apkLineSpacing": e["lineSpacing"]}
        bad += bool(P_)
json.dump(res, open(out, "w"), indent=1, ensure_ascii=False)
print("sprites:", sum(v["status"] == "EXACT" for v in res["sprites"].values()), "/", len(res["sprites"]), "fonts:", {k: (v["status"], v["problems"]) for k, v in res["fonts"].items()})
for k, v in res["sprites"].items():
    if v["problems"]: print(k, v["problems"][:4])
