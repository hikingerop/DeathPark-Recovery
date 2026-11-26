# Compare APK ground truth with the Unity dump of generated scenes. Usage: compare_audit.py <gt dir> <unity dir> <out json>
import sys, json, math, collections
gt_dir, un_dir, out = sys.argv[1:4]
SCRIPTLESS = {"Transform","RectTransform","MeshFilter","MeshRenderer","BoxCollider","SphereCollider","CapsuleCollider","MeshCollider","Light","AudioSource",
              "Camera","Animator","ParticleSystem","ParticleSystemRenderer","Rigidbody","Canvas","CanvasRenderer","SkinnedMeshRenderer","AudioListener",
              "NavMeshObstacle","NavMeshAgent","PlayableDirector","ReflectionProbe","LightProbeGroup","OcclusionPortal","OcclusionArea","AudioReverbZone",
              "Animation","CanvasGroup","LineRenderer","TrailRenderer","Projector","LODGroup","FlareLayer","Skybox","CharacterController","HingeJoint",
              "FixedJoint","SpringJoint","ConfigurableJoint","WindZone","Terrain","TerrainCollider","SpriteRenderer","Cloth","AudioLowPassFilter",
              "AudioHighPassFilter","AudioEchoFilter","AudioDistortionFilter","AudioChorusFilter","AudioReverbFilter","GUILayer","Halo","LensFlare","VideoPlayer","SortingGroup","SpriteMask","OffMeshLink"}
def close(a, b, tol): return all(abs(x - y) <= tol for x, y in zip(a, b))
def qnorm(q):
    n = math.sqrt(sum(x * x for x in q)) or 1.0
    return [x / n for x in q]
# Unity normalizes stored quaternions on load (the original game does the same), so compare normalized rotations.
def qclose(a, b, tol=2e-3): a, b = qnorm(a), qnorm(b); return close(a, b, tol) or close(a, [-x for x in b], tol)
# AspectRatioFitter (Unity UI, ExecuteAlways) drives RectTransform values from the parent/screen size; Unity recomputes them
# at every layout pass (in the game too). Which values it drives depends on its m_AspectMode (data from the APK).
import os
MBDIR = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'Assets', 'ParkProject', 'Recovery371', 'Scripts')
driven_rect = {}
for _i in range(12):
    _f = os.path.join(MBDIR, f'MonoBehaviours_{_i:02d}.json')
    if not os.path.exists(_f): continue
    for _m in json.load(open(_f))['monoBehaviours']:
        if _m.get('class') == 'AspectRatioFitter' and _m.get('enabled', True):
            mode = _m['data'].get('m_AspectMode', 0)
            fields = {1: {('sizeDelta', 1)}, 2: {('sizeDelta', 0)}, 3: {'anchorMin', 'anchorMax', 'anchoredPosition', 'sizeDelta'}, 4: {'anchorMin', 'anchorMax', 'anchoredPosition', 'sizeDelta'}}.get(mode, set())
            driven_rect.setdefault((_i, _m['gameObject']), set()).update(fields)
total = collections.Counter(); bad = collections.defaultdict(list); comp = collections.defaultdict(lambda: [0, 0])
shaders = collections.Counter(); per_scene = {}
for idx in range(12):
    g = json.load(open(f"{gt_dir}/GroundTruth_{idx:02d}.json"))["gameObjects"]
    u = json.load(open(f"{un_dir}/Unity_{idx:02d}.json"))["gameObjects"]
    sc = collections.Counter()
    def flag(kind, pid, detail):
        sc[kind] += 1
        if len(bad[kind]) < 25: bad[kind].append({"scene": idx, "pathId": pid, "name": g[pid]["name"] if pid in g else u.get(pid, {}).get("name"), **detail})
    for pid in set(g) - set(u): flag("missingInUnity", pid, {})
    for pid in set(u) - set(g): flag("extraInUnity", pid, {})
    for pid in set(g) & set(u):
        a, b = g[pid], u[pid]; total["objects"] += 1
        for k in ("name", "active", "layer", "tag", "parent"):
            if a[k] != b[k]: flag(k, pid, {"apk": a[k], "unity": b[k]})
        # A root Canvas in Screen Space (renderMode 0/1) drives its own RectTransform; Unity recomputes it at load.
        driven = a.get("canvasRenderMode") in (0, 1) and (a["parent"] == "0" or "Canvas" not in g.get(a["parent"], {}).get("components", {}))
        if driven: total["drivenCanvasRoots"] += 1
        elif "rect" in a:
            # UI: compare the serialized layout source (anchors, anchored position, size, pivot) instead of derived localPosition.
            ra, rb = a["rect"], b.get("rect", {})
            dr = driven_rect.get((idx, pid), set())
            for k in ra:
                if k in dr: total["drivenByAspectRatioFitter"] += 1; continue
                comps = [n for n in range(len(ra[k])) if (k, n) not in dr]
                if len(comps) < len(ra[k]): total["drivenByAspectRatioFitter"] += 1
                if k not in rb or not close([ra[k][n] for n in comps], [rb[k][n] for n in comps], 2e-3): flag("rect." + k, pid, {"apk": ra[k], "unity": rb.get(k)})
            if not qclose(a["rot"], b["rot"]): flag("rotation", pid, {"apk": a["rot"], "unity": b["rot"]})
            if not close(a["scale"], b["scale"], 2e-3): flag("scale", pid, {"apk": a["scale"], "unity": b["scale"]})
        else:
            if not close(a["pos"], b["pos"], 2e-3): flag("position", pid, {"apk": a["pos"], "unity": b["pos"]})
            if not qclose(a["rot"], b["rot"]): flag("rotation", pid, {"apk": a["rot"], "unity": b["rot"]})
            if not close(a["scale"], b["scale"], 2e-3): flag("scale", pid, {"apk": a["scale"], "unity": b["scale"]})
        ac, uc = a["components"], b["components"]
        for t, n in ac.items():
            if t == "MonoBehaviour":
                have = sum(v for k, v in uc.items() if k not in SCRIPTLESS) + b.get("missingScripts", 0)
            else:
                have = uc.get(t, 0)
            comp[t][0] += n; comp[t][1] += min(n, have)
            if have < n and t not in ("MonoBehaviour",): flag("component:" + t, pid, {"apk": n, "unity": have})
        # Components that the APK object does not have (for example auto-added by RequireComponent) are errors too.
        for t, n in uc.items():
            if t in SCRIPTLESS and n > ac.get(t, 0): flag("extraComponent:" + t, pid, {"apk": ac.get(t, 0), "unity": n})
        unity_mb = sum(v for k, v in uc.items() if k not in SCRIPTLESS) + b.get("missingScripts", 0)
        if unity_mb > ac.get("MonoBehaviour", 0): flag("extraComponent:MonoBehaviour", pid, {"apk": ac.get("MonoBehaviour", 0), "unity": unity_mb})
        for t in ("box", "sphere", "capsule", "meshCollider"):
            for i, x in enumerate(a.get(t, [])):
                ys = b.get(t, [])
                if i >= len(ys): continue
                y = ys[i]
                for k in x:
                    if k in y and (x[k] != y[k] if not isinstance(x[k], list) and not isinstance(x[k], float) else not close(x[k] if isinstance(x[k], list) else [x[k]], y[k] if isinstance(y[k], list) else [y[k]], 2e-3)):
                        flag(f"{t}.{k}", pid, {"apk": x[k], "unity": y[k]})
        if "light" in a and "light" in b:
            for k in a["light"]:
                x, y = a["light"][k], b["light"][k]
                if (abs(x - y) > 2e-3) if isinstance(x, float) else x != y: flag("light." + k, pid, {"apk": x, "unity": y})
        if "camera" in a and "camera" in b:
            for k in a["camera"]:
                x, y = a["camera"][k], b["camera"][k]
                if (abs(x - y) > 2e-3) if isinstance(x, float) else x != y: flag("camera." + k, pid, {"apk": x, "unity": y})
        for i, x in enumerate(a.get("audio", [])):
            ys = b.get("audio", [])
            if i >= len(ys): continue
            y = ys[i]
            if x["clipPathId"] != 0 and not y["clip"]: flag("audio.clipMissing", pid, {})
            for k in ("loop", "playOnAwake", "enabled"):
                if x[k] != y[k]: flag("audio." + k, pid, {"apk": x[k], "unity": y[k]})
            if abs(x["volume"] - y["volume"]) > 2e-3: flag("audio.volume", pid, {"apk": x["volume"], "unity": y["volume"]})
        if "mr" in a and "mr" in b:
            x, y = a["mr"], b["mr"]
            if x["enabled"] != y["enabled"]: flag("renderer.enabled", pid, {"apk": x["enabled"], "unity": y["enabled"]})
            if x["materials"] != y["materials"]: flag("renderer.materialCount", pid, {"apk": x["materials"], "unity": y["materials"]})
            if x["castShadows"] != y["castShadows"]: flag("renderer.castShadows", pid, {"apk": x["castShadows"], "unity": y["castShadows"]})
            if bool(x["receiveShadows"]) != bool(y["receiveShadows"]): flag("renderer.receiveShadows", pid, {"apk": x["receiveShadows"], "unity": y["receiveShadows"]})
            li = x["lightmapIndex"]
            if li is not None and li < 65534 and y["lightmapIndex"] != li: flag("renderer.lightmapIndex", pid, {"apk": li, "unity": y["lightmapIndex"]})
            for s in y["shaders"]: shaders[s] += 1
            refs = x.get("materialRefs") or [[0, 1]] * len(y["shaders"])
            for slot, (sh, mn) in enumerate(zip(y["shaders"], y["materialNames"])):
                apk_null = slot < len(refs) and refs[slot][1] == 0
                unity_null = sh == "null"
                if apk_null and unity_null: continue                      # empty in the APK too: exact
                if unity_null or "UNRESOLVED" in mn: flag("renderer.unresolvedMaterial", pid, {"slot": slot})
                elif apk_null: flag("renderer.materialNotNullInApk", pid, {"slot": slot})
        if "mr" in a and "mr" not in b: pass  # counted in component check
    per_scene[idx] = dict(sc)
    for k, v in sc.items(): total[k] += v
coverage = {t: {"apk": n, "unity": h, "pct": round(100 * h / n, 1)} for t, (n, h) in sorted(comp.items(), key=lambda kv: -kv[1][0])}
json.dump({"totals": total, "componentCoverage": coverage, "shaders": shaders.most_common(), "perScene": per_scene, "examples": bad}, open(out, "w"), indent=1, ensure_ascii=False)
print("objects compared:", total["objects"])
for k, v in sorted(total.items(), key=lambda kv: -kv[1]):
    if k != "objects": print(f"  {k}: {v}")
print("component coverage:")
for t, c in coverage.items(): print(f"  {t:24s} {c['unity']:5d}/{c['apk']:5d}  {c['pct']}%")
print("shaders:", shaders.most_common(12))
