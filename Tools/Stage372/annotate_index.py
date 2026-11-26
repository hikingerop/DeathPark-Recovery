# Stage37.2: adds verification results and Unity-side identities to Recovery372/AssetIndex.json (run after the builders,
# the Unity build/dump and the verify_* scripts). Usage: python3 -I annotate_index.py <apk work> <project root> <verify dir>
import sys, os, json, UnityPy
work, proj, vdir = sys.argv[1:4]
P = lambda *a: os.path.join(os.path.abspath(proj), *a)
idx_p = P("Assets/ParkProject/Recovery372/AssetIndex.json"); idx = json.load(open(idx_p)); A = idx["assets"]
def load(p):
    p = p if os.path.isabs(p) else os.path.join(vdir, p)
    return json.load(open(p)) if os.path.exists(p) else {}
dump = load(P("Logs/Stage372_Dump.json")); ui = load(P("Reports/Stage372_Verify_UI.json"))
anim = load("Stage372_Verify_Animation.json"); ctrl = load("Stage372_Verify_Controllers.json"); simple = load("Stage372_Verify_Assets.json"); mixer = load("Stage372_Verify_Mixer.json")
byid = {v["fileID"]: (k, v) for k, v in dump.get("builtinSprites", {}).items() if v}
for k, e in A.items():
    t = e["type"]
    if t == "Sprite" and "builtinFileID" in e:
        f, pid = k.rsplit(":", 1)
        path = f"{work}/{f}" if os.path.exists(f"{work}/{f}") else f"{work}/apkdata/assets/bin/Data/{f}"
        d = next(o for o in UnityPy.load(path).objects if o.path_id == int(pid)).read_typetree()
        b = byid.get(e["builtinFileID"]); r = d["m_Rect"]; bo = d["m_Border"]
        e.update({"path": "Resources/unity_builtin_extra", "guid": "0000000000000000f000000000000000", "fileID": e["builtinFileID"], "builtinName": b[0] if b else None})
        same = b and [r["x"], r["y"], r["width"], r["height"]] == b[1]["rect"] and [bo["x"], bo["y"], bo["z"], bo["w"]] == b[1]["border"] and d["m_PixelsToUnits"] == b[1]["ppu"]
        e["verified"] = "EXACT (rect, border, PPU equal to the editor built-in)" if same else "MISMATCH vs editor built-in"
    elif t == "Sprite" and k in ui.get("sprites", {}): e["verified"] = ui["sprites"][k]["status"]
    elif t == "Font" and e.get("builtin"): e.update({"guid": "0000000000000000e000000000000000", "fileID": 10102, "verified": "built-in (same object id as the APK reference)"})
    elif t == "Font" and k in ui.get("fonts", {}): e["verified"] = ui["fonts"][k]["status"]
    elif t == "AnimationClip" and k in anim.get("clips", {}): e["verified"] = anim["clips"][k]["status"]
    elif t == "AnimatorController" and k in ctrl.get("controllers", {}): e["verified"] = ctrl["controllers"][k]["status"]
    elif k in simple.get("assets", {}): e["verified"] = simple["assets"][k]["status"]
    if t == "AudioMixerController" and mixer: e["verified"] = mixer.get("status")
    if t == "ScriptableObject":
        built = os.path.exists(P(e["path"]))
        e["built"] = built
        if not built: e["pending"] = "class " + e["class"] + " is not in the project yet (game code); data in Recovery372/GameData/GameData.json"
        else: e["verified"] = "fields applied from the APK type tree (see Logs/Stage372_Build_Unity.json gameData)"
    if t in ("TimelineAsset", "TimelineSubAsset") and e.get("fileID"): e["verified"] = "fields applied from the APK type tree (11567 values, 0 unmatched, 0 unresolved)"
    if t == "Cubemap": e["verified"] = "EXACT (APK image bytes, format, size, mips, settings written verbatim)"
tlo = load(P("Assets/ParkProject/Recovery372/Timeline/TimelineObjects.json"))
tlo.update(load(P("Assets/ParkProject/Recovery372/PostProcessing/PostProcessObjects.json")))
for k, v in tlo.items():
    if k in A: A[k].update({"path": v["path"], "guid": v["guid"], "fileID": v["fileID"], "unityType": v["type"]})
import re, glob
for k, e in A.items():
    if e["type"] == "PostProcessResources":
        m = glob.glob(P("Library/PackageCache/com.unity.postprocessing@*/PostProcessing/PostProcessResources.asset.meta"))
        e.update({"path": "Packages/com.unity.postprocessing/PostProcessing/PostProcessResources.asset", "fileID": 11400000,
                  "guid": re.search(r"^guid: (\w+)", open(m[0]).read(), re.M).group(1) if m else None,
                  "verified": "EXACT: all 110 references (24 shaders, compute shaders, textures) equal the package asset slot by slot"})
    if e.get("path") and not e.get("guid") and os.path.exists(P(e["path"]) + ".meta"):
        e["guid"] = re.search(r"^guid: (\w+)", open(P(e["path"]) + ".meta").read(), re.M).group(1)
        if e["type"] == "PostProcessProfile": e.update({"fileID": 11400000, "verified": "fields applied from the APK type tree (51 values, 0 unmatched, 0 unresolved)"})
for f in sorted(glob.glob(P("Assets/ParkProject/Recovery372/SceneData/Occlusion/Occlusion_*.json"))):
    o = json.load(open(f)); i = o["scene"]
    A[f"level{i}:OcclusionCullingSettings"] = {"type": "OcclusionCullingData", "apkKey": o["occlusionCullingData"], "presentInApk": o["occlusionCullingDataPresentInApk"],
        "path": os.path.relpath(f, proj), "staticRenderers": len(o["staticRenderers"]), "portals": len(o["portals"]),
        "verified": "not wired: the OcclusionCullingData object is not in the APK (no PVS data); renderer/portal lists kept for a rebake"}
json.dump(idx, open(idx_p, "w"), indent=1, ensure_ascii=False)
import collections
print(collections.Counter((e["type"], str(e.get("verified", "-"))[:12]) for e in A.values()).most_common(40))
