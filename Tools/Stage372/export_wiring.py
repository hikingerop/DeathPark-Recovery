# Stage37.2: per-scene wiring plan (APK references -> APK asset keys) for ParkStage372Wiring.cs.
# Sources: Recovery371/Components (engine component type-tree data), Recovery371/Components/ComponentIndex (component pathId ->
# GameObject, type, ordinal), the reference census (AudioSource and scene-settings references read from the level files).
# Usage: python3 -I export_wiring.py <census.json> <project root>
import sys, os, json, collections
census_path, proj = sys.argv[1:3]
P = lambda *a: os.path.join(proj, *a)
R = P("Assets/ParkProject/Recovery371/Components")
census = json.load(open(census_path))
def norm(e): return "unity default resources" if "unity default resources" in e else "unity_builtin_extra" if "unity_builtin_extra" in e else os.path.basename(e)
summary = collections.Counter()
for i in range(12):
    comps = json.load(open(f"{R}/Components_{i:02d}.json")); cindex = json.load(open(f"{R}/ComponentIndex_{i:02d}.json"))
    exts = [norm(e) for e in comps["externals"]]
    def key(pp):
        if not pp or pp["m_PathID"] == 0: return None
        return (f"level{i}" if pp["m_FileID"] == 0 else exts[pp["m_FileID"] - 1]) + f":{pp['m_PathID']}"
    def where(pid):
        c = cindex.get(str(pid)); return {"pathId": str(pid), "go": c[0], "type": c[1], "ordinal": c[2], "script": c[3]} if c else None
    def scene_obj(pp):
        if pp["m_FileID"] != 0 or pp["m_PathID"] == 0: return None
        w = where(pp["m_PathID"])
        return w if w else {"go": str(pp["m_PathID"]), "type": "GameObject"}
    plan = {"scene": i, "fields": [], "directors": [], "reflectionProbes": [], "settings": {}}
    for r in comps["components"]:
        t, d = r["type"], r["data"]; w = where(r["pathId"])
        if w is None: continue
        if t == "Animator":
            for f in ("m_Avatar", "m_Controller"):
                k = key(d[f])
                if k: plan["fields"].append({**w, "field": f, "key": k}); summary[f"Animator.{f}"] += 1
        elif t == "MeshFilter":
            k = key(d["m_Mesh"])
            if k: plan["fields"].append({**w, "field": "m_Mesh", "key": k, "onlyIfEmpty": True})
        elif t == "PlayableDirector":
            k = key(d["m_PlayableAsset"])
            b = [{"track": key(x["key"]), "value": scene_obj(x["value"])} for x in d["m_SceneBindings"]]
            ex = [{"name": x[0], "value": scene_obj(x[1])} for x in d["m_ExposedReferences"]["m_References"]]
            plan["directors"].append({**w, "asset": k, "bindings": b, "exposed": ex}); summary["PlayableDirector.m_PlayableAsset"] += bool(k); summary["PlayableDirector.m_SceneBindings"] += len(b)
        elif t == "ReflectionProbe":
            k = key(d["m_BakedTexture"])
            if k: plan["reflectionProbes"].append({**w, "key": k, "mode": d["m_Mode"]}); summary["ReflectionProbe.m_BakedTexture"] += 1
    for ref in census["refs"]:
        if ref[0] != i: continue
        if ref[1] == "AudioSource" and ref[5] == "OutputAudioMixerGroup":
            w = where(ref[3])
            plan["fields"].append({**w, "field": "OutputAudioMixerGroup", "key": f"{ref[6]}:{ref[7]}"}); summary["AudioSource.OutputAudioMixerGroup"] += 1
    s = census["levelSettings"][str(i)]
    lk = lambda pp: key(pp)
    plan["settings"] = {"navMeshData": lk(s.get("NavMeshSettings", {}).get("m_NavMeshData")), "lightProbes": lk(s.get("LightmapSettings", {}).get("m_LightProbes")),
                        "reflectionMode": s.get("RenderSettings", {}).get("m_DefaultReflectionMode"), "generatedSkyboxReflection": lk(s.get("RenderSettings", {}).get("m_GeneratedSkyboxReflection"))}
    for k, v in plan["settings"].items():
        if v and k != "reflectionMode": summary["settings." + k] += 1
    os.makedirs(P("Assets/ParkProject/Recovery372/SceneData"), exist_ok=True)
    json.dump(plan, open(P(f"Assets/ParkProject/Recovery372/SceneData/Wiring_{i:02d}.json"), "w"), ensure_ascii=False, indent=0)
print(dict(summary))
