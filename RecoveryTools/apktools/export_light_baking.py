# Export original Light baking/culling fields per scene, keyed by GameObject pathId (matches Stage35SourceReference).
import sys, json, UnityPy
out_dir = sys.argv[1]
summary = {}
for idx in range(12):
    env = UnityPy.load(f"level{idx}")
    rows = []
    for o in env.objects:
        if o.type.name != "Light": continue
        d = o.read_typetree()
        bo = d.get("m_BakingOutput", {}); mode = bo.get("lightmapBakeMode", {})
        rows.append({
            "lightPathId": str(o.path_id), "gameObjectPathId": str(d["m_GameObject"]["m_PathID"]),
            "isBaked": bool(bo.get("isBaked")), "lightmapBakeType": mode.get("lightmapBakeType"), "mixedLightingMode": mode.get("mixedLightingMode"),
            "occlusionMaskChannel": bo.get("occlusionMaskChannel"), "probeOcclusionLightIndex": bo.get("probeOcclusionLightIndex"),
            "lightmapping": d.get("m_Lightmapping"), "cullingMask": d["m_CullingMask"]["m_Bits"], "renderMode": d.get("m_RenderMode"),
            "bounceIntensity": d.get("m_BounceIntensity"), "shadowCasterMode": d.get("m_LightShadowCasterMode"), "enabled": bool(d.get("m_Enabled", 1)),
        })
    json.dump({"sceneIndex": idx, "source": f"APK assets/bin/Data/level{idx}", "lights": rows}, open(f"{out_dir}/LightBaking_{idx:02d}.json", "w"), indent=1)
    summary[idx] = (len(rows), sum(r["isBaked"] for r in rows))
print(summary)
