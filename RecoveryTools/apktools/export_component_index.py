# Component index per scene: APK component pathId -> [GameObject pathId, type, ordinal among same type on that GameObject, script class].
# Usage: python3 -I export_component_index.py <apk work dir> <out dir>
import sys, os, json, collections
import UnityPy
work, out = sys.argv[1], sys.argv[2]
os.makedirs(out, exist_ok=True)
scripts = {}
for o in UnityPy.load(f"{work}/globalgamemanagers.assets").objects:
    if o.type.name == "MonoScript":
        m = o.read(); scripts[o.path_id] = (m.m_Namespace + "." if m.m_Namespace else "") + m.m_ClassName
for idx in range(12):
    env = UnityPy.load(f"{work}/level{idx}", f"{work}/globalgamemanagers.assets")
    objs = {o.path_id: o for o in env.objects if o.assets_file.name == f"level{idx}"}
    index = {}
    for pid, o in objs.items():
        if o.type.name != "GameObject": continue
        g = o.read_typetree()
        seen = collections.Counter()
        for c in g["m_Component"]:
            cp = c["component"]["m_PathID"]
            if cp not in objs: continue
            t = objs[cp].type.name; cls = None
            if t == "MonoBehaviour":
                d = objs[cp].read_typetree(check_read=False) if False else None
                try:
                    raw = objs[cp].read(check_read=False); cls = scripts.get(raw.m_Script.m_PathID)
                except Exception: cls = None
                key = "MB:" + (cls or "?")
            else:
                key = t
            index[str(cp)] = [str(pid), t, seen[key], cls]
            seen[key] += 1
    json.dump(index, open(f"{out}/ComponentIndex_{idx:02d}.json", "w"), ensure_ascii=False)
    print(idx, len(index), flush=True)
