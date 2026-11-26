# Stage37.2: exports the baked occlusion culling data of the level files (OcclusionCullingSettings: PVS bytes, static renderer
# and portal lists as component pathIds with GameObject/type/ordinal) to Recovery372/SceneData/Occlusion/. Index only: the
# editor keeps this data in an OcclusionCullingData asset whose renderer/portal binding is engine-internal, so it is not wired.
# Usage: python3 -I export_occlusion.py <apk work> <project root>
import sys, os, json, hashlib, UnityPy
work, proj = sys.argv[1:3]
out = os.path.join(proj, "Assets/ParkProject/Recovery372/SceneData/Occlusion"); os.makedirs(out, exist_ok=True)
for i in range(12):
    env = UnityPy.load(f"{work}/level{i}")
    for o in env.objects:
        if o.type.name != "OcclusionCullingSettings": continue
        d = o.read_typetree(check_read=True)
        if not d["m_StaticRenderers"] and not d["m_Portals"]: continue
        # Unity 6 players keep the PVS in a separate OcclusionCullingData object; record whether the APK contains it
        ref = d["m_OcclusionCullingData"]; ext = o.assets_file.externals[ref["m_FileID"] - 1].path if ref["m_FileID"] else f"level{i}"
        tgt = UnityPy.load(f"{work}/{os.path.basename(ext)}")
        present = any(x.path_id == ref["m_PathID"] for x in tgt.objects)
        pvs = b""
        ci = json.load(open(os.path.join(proj, f"Assets/ParkProject/Recovery371/Components/ComponentIndex_{i:02d}.json")))
        loc = lambda pp: {"pathId": pp["m_PathID"], "where": ci.get(str(pp["m_PathID"]))} if pp["m_FileID"] == 0 else {"fileID": pp["m_FileID"], "pathId": pp["m_PathID"]}
        json.dump({"scene": i, "sceneGUID": d.get("m_SceneGUID"), "occlusionCullingData": f"{os.path.basename(ext)}:{ref['m_PathID']}",
                   "occlusionCullingDataPresentInApk": present, "staticRenderers": [loc(x) for x in d["m_StaticRenderers"]], "portals": [loc(x) for x in d["m_Portals"]]},
                  open(f"{out}/Occlusion_{i:02d}.json", "w"), indent=0)
        print(i, "data present:", present, len(d["m_StaticRenderers"]), len(d["m_Portals"]))
