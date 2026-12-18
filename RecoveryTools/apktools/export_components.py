# Export full type-tree data of engine components that the generated scenes do not have yet.
# Usage: python3 -I export_components.py <apk work dir> <out dir>
import sys, os, json, collections
import UnityPy

work, out = sys.argv[1], sys.argv[2]
os.makedirs(out, exist_ok=True)
TYPES = {"Rigidbody", "Camera", "AudioListener", "NavMeshObstacle", "NavMeshAgent", "OcclusionPortal", "OcclusionArea",
         "LightProbeGroup", "LODGroup", "AudioReverbZone", "ReflectionProbe", "ParticleSystem", "ParticleSystemRenderer",
         "Animator", "Animation", "PlayableDirector", "Canvas", "CanvasRenderer", "CanvasGroup", "MeshCollider", "MeshFilter",
         "MeshRenderer", "SkinnedMeshRenderer", "FlareLayer", "Skybox", "LineRenderer", "TrailRenderer", "Projector",
         "CharacterController", "HingeJoint", "FixedJoint", "SpringJoint", "ConfigurableJoint", "WindZone", "SpriteRenderer"}

def jsonable(v):
    if isinstance(v, dict): return {k: jsonable(x) for k, x in v.items()}
    if isinstance(v, (list, tuple)): return [jsonable(x) for x in v]
    if isinstance(v, (bytes, bytearray)): return {"bytesHex": v.hex()} if len(v) <= 4096 else {"bytesLen": len(v)}
    if isinstance(v, float) and v != v: return "NaN"
    return v

summary = {}
for idx in range(12):
    env = UnityPy.load(f"{work}/level{idx}")
    f = next(iter(env.files.values()))
    externals = [e.path for e in f.externals]
    rows = []; c = collections.Counter(); fails = collections.Counter()
    for o in env.objects:
        t = o.type.name
        if t not in TYPES: continue
        try:
            d = o.read_typetree(check_read=True)
        except Exception as e:
            fails[t] += 1; continue
        go = d.get("m_GameObject", {}).get("m_PathID")
        rows.append({"type": t, "pathId": str(o.path_id), "gameObject": str(go),
                     "data": jsonable({k: v for k, v in d.items() if k not in ("m_GameObject",)})})
        c[t] += 1
    json.dump({"sceneIndex": idx, "externals": externals, "components": rows}, open(f"{out}/Components_{idx:02d}.json", "w"), ensure_ascii=False)
    summary[idx] = {"counts": dict(c), "readFailed": dict(fails)}
    print(idx, dict(c), "FAILED:" if fails else "", dict(fails) if fails else "", flush=True)
json.dump(summary, open(f"{out}/Components_summary.json", "w"), indent=1)
