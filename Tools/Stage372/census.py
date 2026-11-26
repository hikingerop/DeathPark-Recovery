# Stage37.2: reference census of the level files (engine components, MonoBehaviours, scene settings -> asset keys).
# Usage: python3 -I census.py <apk work> <project root> <out census.json>
# Reference census: every PPtr from level files (engine components + MonoBehaviours + scene settings) to assets outside the level.
import sys, json, collections, re, os
import UnityPy
work, proj, out = sys.argv[1], sys.argv[2], sys.argv[3]
R371 = f"{proj}/Assets/ParkProject/Recovery371"
def norm_ext(p):
    if "unity default resources" in p: return "unity default resources"
    if "unity_builtin_extra" in p: return "unity_builtin_extra"
    return os.path.basename(p)
def walk(v, path, cb):
    if isinstance(v, dict):
        if set(v.keys()) == {"m_FileID", "m_PathID"}:
            cb(path, v["m_FileID"], v["m_PathID"]); return
        for k, x in v.items(): walk(x, f"{path}.{k}" if path else k, cb)
    elif isinstance(v, list):
        for i, x in enumerate(v): walk(x, f"{path}[]", cb)
refs = []  # (level, srcType, srcClass, srcPathId, gameObject, field, targetFile, targetPathId)
SETTINGS = {"LightmapSettings", "NavMeshSettings", "OcclusionCullingSettings", "RenderSettings", "AudioSource"}
level_settings = {}
for i in range(12):
    comps = json.load(open(f"{R371}/Components/Components_{i:02d}.json"))
    exts = [norm_ext(e) for e in comps["externals"]]
    def tgt(f):
        return f"level{i}" if f == 0 else (exts[f - 1] if 0 < f <= len(exts) else f"?{f}")
    for r in comps["components"]:
        def cb(path, f, p, r=r):
            if p and f != 0: refs.append([i, r["type"], "", r["pathId"], r["gameObject"], path, tgt(f), p])
            elif p and f == 0 and r["type"] in ("Animator","PlayableDirector","Animation","MeshFilter","ReflectionProbe"):
                if path.startswith(("m_Avatar","m_Controller","m_PlayableAsset","m_Animation","m_Mesh","m_BakedTexture","m_CustomBakedTexture")) or path.startswith("m_SceneBindings[].key"):
                    refs.append([i, r["type"], "", r["pathId"], r["gameObject"], path, tgt(f), p])
        walk(r["data"], "", cb)
    mbs = json.load(open(f"{R371}/Scripts/MonoBehaviours_{i:02d}.json"))
    for m in mbs["monoBehaviours"]:
        if "data" not in m: continue
        def cb(path, f, p, m=m):
            if p and f != 0: refs.append([i, "MonoBehaviour", f"{m['namespace']}.{m['class']}".strip("."), m["pathId"], m["gameObject"], path, tgt(f), p])
        walk(m["data"], "", cb)
    env = UnityPy.load(f"{work}/level{i}")
    sf = next(iter(env.files.values()))
    assert [norm_ext(e.path) for e in sf.externals] == exts, (i, exts)
    ls = {}
    for o in env.objects:
        t = o.type.name
        if t not in SETTINGS: continue
        d = o.read_typetree()
        if t != "AudioSource":
            ls[t] = d
        def cb(path, f, p, o=o, t=t, d=d):
            if p and (f != 0 or t != "AudioSource"):
                refs.append([i, t, "", str(o.path_id), str(d.get("m_GameObject", {}).get("m_PathID", "")), path, tgt(f), p])
        walk({k: v for k, v in d.items() if k != "m_GameObject"}, "", cb)
    level_settings[i] = {k: {kk: (vv if not isinstance(vv, (bytes, bytearray)) else {"bytesLen": len(vv)}) for kk, vv in v.items() if kk not in ("m_PVSData",)} | ({"m_PVSDataLen": len(v["m_PVSData"])} if "m_PVSData" in v else {}) for k, v in ls.items()}
    print(i, len(refs), flush=True)
# resolve target types/names
targets = collections.defaultdict(set)
for r in refs: targets[r[6]].add(r[7])
info = {}
for f, ids in targets.items():
    path = f"{work}/{f}" if os.path.exists(f"{work}/{f}") else None
    if f.startswith("level"): path = f"{work}/{f}"
    if path is None:
        cand = f"{work}/apkdata/assets/bin/Data/{f}" if not f.startswith("unity") else f"{work}/apkdata/assets/bin/Data/Resources/{f}"
        path = cand if os.path.exists(cand) else None
    if path is None: print("missing file", f); continue
    env = UnityPy.load(path)
    objs = {o.path_id: o for o in env.objects if o.assets_file.name == os.path.basename(path) or True}
    for p in ids:
        o = objs.get(p)
        if o is None: info[f"{f}:{p}"] = {"type": "?", "name": None}; continue
        try: n = o.peek_name()
        except Exception: n = None
        info[f"{f}:{p}"] = {"type": o.type.name, "name": n}
json.dump({"refs": refs, "targets": info, "levelSettings": level_settings}, open(out, "w"), ensure_ascii=False, default=str)
c = collections.Counter()
for r in refs:
    t = info.get(f"{r[6]}:{r[7]}", {}).get("type", "?")
    c[(r[1] if r[1] != "MonoBehaviour" else "MB:" + r[2].split(".")[-1], re.sub(r"\[\]", "[]", r[5]), t)] += 1
for k, v in sorted(c.items(), key=lambda kv: -kv[1]): print(v, k)
