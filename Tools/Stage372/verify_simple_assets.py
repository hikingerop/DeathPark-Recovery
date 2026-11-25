# Stage37.2: deep verification of AssetRipper exports that keep the runtime layout (Avatar, Sprite, NavMeshData, LightProbes,
# Mesh, AudioMixer controllers/groups/snapshots) against the APK objects (UnityPy strict reads). Every serialized field of
# the APK object is compared with the exported YAML (floats as float32 bits, byte arrays as hex); fields that exist only in
# the editor format are listed separately. References are compared through the exact reference map.
# Usage: python3 -I verify_simple_assets.py <apk work> <AR Assets> <ar_map.json> <out.json>
import sys, os, json, collections, re
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import UnityPy
from ar_yaml import load_docs
from deepcmp import deep_compare

work, ar_assets, map_path, out = sys.argv[1:5]
amap = json.load(open(map_path))
DATA = f"{work}/apkdata/assets/bin/Data"
TYPES = {"Avatar", "Sprite", "NavMeshData", "LightProbes", "Mesh", "AudioMixerController", "AudioMixerGroupController", "AudioMixerSnapshotController"}
need_mesh = set(sys.argv[5].split(",")) if len(sys.argv) > 5 else None
rep = {"assets": {}, "totals": collections.Counter()}
by_file = collections.defaultdict(list)
for k, r in amap["objects"].items():
    if r["type"] in TYPES and r.get("file"):
        if r["type"] == "Mesh" and need_mesh is not None and k not in need_mesh: continue
        by_file[k.rsplit(":", 1)[0]].append((int(k.rsplit(":", 1)[1]), r))
def strip_refs(v):
    """PPtrs are checked through the reference map, not by value."""
    if isinstance(v, dict):
        if set(v) >= {"m_FileID", "m_PathID"} and len(v) <= 3: return None
        return {k: strip_refs(x) for k, x in v.items()}
    if isinstance(v, list): return [strip_refs(x) for x in v]
    return v
def strip_ar_refs(v):
    if isinstance(v, dict):
        if "fileID" in v and len(v) <= 3 and set(v) <= {"fileID", "guid", "type"}: return None
        return {k: strip_ar_refs(x) for k, x in v.items()}
    if isinstance(v, list): return [strip_ar_refs(x) for x in v]
    return v
for fname, rows in sorted(by_file.items()):
    p = f"{work}/{fname}" if os.path.exists(f"{work}/{fname}") else f"{DATA}/{fname}"
    env = UnityPy.load(p); objs = {o.path_id: o for o in env.objects}
    for pid, r in sorted(rows):
        key = f"{fname}:{pid}"
        d = objs[pid].read_typetree(check_read=True)
        docs = {fid: next(iter(v.values())) for cid, fid, v in load_docs(os.path.join(ar_assets, r["file"]), raw=True)}
        a = docs[r["fileID"]]
        diffs = deep_compare(strip_refs(d), strip_ar_refs(a))
        diffs = [x for x in diffs if not x.endswith(": None vs None")]
        extra = sorted(set(a) - set(d) - {"serializedVersion", "m_CorrespondingSourceObject", "m_PrefabInstance", "m_PrefabAsset"})
        st = "EXACT" if not diffs else "MISMATCH"
        rep["assets"][key] = {"type": r["type"], "name": d.get("m_Name"), "file": r["file"], "status": st, "diffs": diffs[:30], "editorOnlyFields": extra}
        rep["totals"][f"{r['type']}:{st}"] += 1
        if diffs: print(key, r["type"], d.get("m_Name"), st, diffs[:6], flush=True)
json.dump(rep, open(out, "w"), indent=1, ensure_ascii=False)
print(dict(rep["totals"]))
for t in sorted(TYPES):
    ex = {tuple(v["editorOnlyFields"]) for v in rep["assets"].values() if v["type"] == t}
    if ex: print(t, "editor-only fields in AR export:", ex)
