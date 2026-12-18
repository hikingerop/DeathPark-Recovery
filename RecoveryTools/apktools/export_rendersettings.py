# Export RenderSettings of every scene (level0..11) with full type-tree data.
# Usage: python3 -I export_rendersettings.py <apk work dir> <out dir>
import sys, os, json, UnityPy
work, out = sys.argv[1], sys.argv[2]
os.makedirs(out, exist_ok=True)
def jsonable(v):
    if isinstance(v, dict): return {k: jsonable(x) for k, x in v.items()}
    if isinstance(v, (list, tuple)): return [jsonable(x) for x in v]
    if isinstance(v, (bytes, bytearray)): return {"bytesLen": len(v)}
    return v
for idx in range(12):
    env = UnityPy.load(f"{work}/level{idx}")
    f = next(iter(env.files.values()))
    rs = [o for o in env.objects if o.type.name == "RenderSettings"]
    d = rs[0].read_typetree(check_read=True)
    json.dump({"sceneIndex": idx, "externals": [e.path for e in f.externals], "renderSettings": jsonable(d)}, open(f"{out}/RenderSettings_{idx:02d}.json", "w"), indent=1)
    print(idx, "fog", d["m_Fog"], "ambientMode", d["m_AmbientMode"], "skybox", d["m_SkyboxMaterial"], "sun", d["m_Sun"]["m_PathID"])
