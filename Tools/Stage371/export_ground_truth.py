# Independent ground truth from the APK scene files (level0..level11).
# Per GameObject: name, active, layer, tag, parent, local TRS and a component summary.
# Usage: python3 -I export_ground_truth.py <dir with joined levelN files> <out dir>
import sys, os, json, collections
import UnityPy

src, out = sys.argv[1], sys.argv[2]
os.makedirs(out, exist_ok=True)

def tags():
    env = UnityPy.load(os.path.join(src, "apkdata/assets/bin/Data/globalgamemanagers"))
    for o in env.objects:
        if o.type.name == "TagManager":
            return o.read_typetree()["tags"]
    return []

TAGS = tags()
BUILTIN_TAGS = {0: "Untagged", 1: "Respawn", 2: "Finish", 3: "EditorOnly", 5: "MainCamera", 6: "Player", 7: "GameController"}

def tag_name(t):
    if t in BUILTIN_TAGS: return BUILTIN_TAGS[t]
    if 20000 <= t < 20000 + len(TAGS): return TAGS[t - 20000]
    return f"tag#{t}"

def r(v, n=4):
    return round(float(v), n)

for idx in range(12):
    env = UnityPy.load(os.path.join(src, f"level{idx}"))
    objs = {o.path_id: o for o in env.objects}
    cache = {}
    def tt(pid):
        if pid not in cache:
            cache[pid] = objs[pid].read_typetree()
        return cache[pid]
    gos = {}
    for pid, o in objs.items():
        if o.type.name != "GameObject": continue
        g = tt(pid)
        comps = collections.Counter(); info = {}
        tr = None
        for c in g["m_Component"]:
            cp = c["component"]["m_PathID"]
            if cp not in objs:
                comps["<missing>"] += 1; continue
            t = objs[cp].type.name
            comps[t] += 1
            if t in ("Transform", "RectTransform"):
                tr = tt(cp)
                if t == "RectTransform":
                    info["rect"] = {k: [r(tr[f][a]) for a in "xy"] for k, f in (("anchorMin", "m_AnchorMin"), ("anchorMax", "m_AnchorMax"), ("anchoredPosition", "m_AnchoredPosition"), ("sizeDelta", "m_SizeDelta"), ("pivot", "m_Pivot"))}
            elif t == "Canvas":
                info["canvasRenderMode"] = tt(cp)["m_RenderMode"]
            elif t == "MeshFilter":
                m = tt(cp)["m_Mesh"]
                info["meshPathId"] = m["m_PathID"]; info["meshFile"] = m["m_FileID"]
            elif t == "MeshRenderer":
                d = tt(cp)
                info["mr"] = {"enabled": bool(d["m_Enabled"]), "materials": len(d["m_Materials"]), "materialRefs": [[m["m_FileID"], m["m_PathID"]] for m in d["m_Materials"]], "lightmapIndex": d.get("m_LightmapIndex"),
                              "staticBatch": d.get("m_StaticBatchInfo", {}).get("subMeshCount", 0), "castShadows": d.get("m_CastShadows"), "receiveShadows": d.get("m_ReceiveShadows")}
            elif t == "BoxCollider":
                d = tt(cp); info.setdefault("box", []).append({"trigger": bool(d["m_IsTrigger"]), "enabled": bool(d["m_Enabled"]),
                    "size": [r(d["m_Size"][k]) for k in "xyz"], "center": [r(d["m_Center"][k]) for k in "xyz"]})
            elif t == "SphereCollider":
                d = tt(cp); info.setdefault("sphere", []).append({"trigger": bool(d["m_IsTrigger"]), "enabled": bool(d["m_Enabled"]), "radius": r(d["m_Radius"])})
            elif t == "CapsuleCollider":
                d = tt(cp); info.setdefault("capsule", []).append({"trigger": bool(d["m_IsTrigger"]), "enabled": bool(d["m_Enabled"]), "radius": r(d["m_Radius"]), "height": r(d["m_Height"]), "direction": d["m_Direction"]})
            elif t == "MeshCollider":
                d = tt(cp); info.setdefault("meshCollider", []).append({"trigger": bool(d["m_IsTrigger"]), "enabled": bool(d["m_Enabled"]), "convex": bool(d["m_Convex"])})
            elif t == "Light":
                d = tt(cp); info["light"] = {"type": d["m_Type"], "range": r(d["m_Range"]), "intensity": r(d["m_Intensity"]), "enabled": bool(d["m_Enabled"])}
            elif t == "AudioSource":
                d = tt(cp); info.setdefault("audio", []).append({"clipPathId": d["m_audioClip"]["m_PathID"], "clipFile": d["m_audioClip"]["m_FileID"], "volume": r(d["m_Volume"]), "loop": bool(d["Loop"]), "playOnAwake": bool(d["m_PlayOnAwake"]), "enabled": bool(d["m_Enabled"])})
            elif t == "Camera":
                d = tt(cp); info["camera"] = {"fov": r(d["field of view"]), "near": r(d["near clip plane"]), "far": r(d["far clip plane"]), "cullingMask": d["m_CullingMask"]["m_Bits"], "depth": r(d["m_Depth"]), "enabled": bool(d["m_Enabled"])}
        lp = tr["m_LocalPosition"]; lr = tr["m_LocalRotation"]; ls = tr["m_LocalScale"]
        gos[str(pid)] = {
            "name": g["m_Name"], "active": bool(g["m_IsActive"]), "layer": g["m_Layer"], "tag": tag_name(g["m_Tag"]),
            "parent": str(tr["m_Father"]["m_PathID"]),
            "pos": [r(lp[k]) for k in "xyz"], "rot": [r(lr[k], 5) for k in "xyzw"], "scale": [r(ls[k]) for k in "xyz"],
            "components": dict(comps), **info,
        }
    # map transform pathId -> gameobject pathId for parents
    t2g = {}
    for pid, o in objs.items():
        if o.type.name in ("Transform", "RectTransform"):
            t2g[str(pid)] = str(tt(pid)["m_GameObject"]["m_PathID"])
    for g in gos.values():
        g["parent"] = t2g.get(g["parent"], "0") if g["parent"] != "0" else "0"
    json.dump({"sceneIndex": idx, "gameObjects": gos}, open(os.path.join(out, f"GroundTruth_{idx:02d}.json"), "w"))
    print(idx, len(gos), flush=True)
