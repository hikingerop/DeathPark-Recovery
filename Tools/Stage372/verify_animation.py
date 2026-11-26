# Stage37.2: independent verification of AssetRipper's editor AnimationClips (.anim) against the runtime clips in the APK.
# APK side: UnityPy strict type-tree read of each AnimationClip; streamed/dense/constant data decoded here.
# Checked per clip: name, sample rate, wrap mode, legacy flag, bounds, all clip settings (start/stop, loop, mirror, ...),
# events (all fields), every binding (path CRC32, attribute (CRC32 of the property name, transform kind, or humanoid
# muscle index -> name), class ID, script), and every value: streamed keys (time, value, out-slope bit-exact,
# in-slope recomputed from the Hermite coefficients), dense samples (bit-exact), constant values (bit-exact),
# PPtr keyframes (target object). Usage:
#   python3 -I verify_animation.py <apk work> <AR Assets> <ar_map.json> <muscle_names.json> <out.json>
import sys, os, json, struct, zlib, math, collections
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import UnityPy
from ar_yaml import main_doc, f32, same32

work, ar_assets, map_path, muscles_path, out = sys.argv[1:6]
# optional 6th argument: project root -> verify the imported project files (Recovery372) instead of the AssetRipper export
proj = sys.argv[6] if len(sys.argv) > 6 else None
amap = json.load(open(map_path))
muscle_names = json.load(open(muscles_path)) if os.path.exists(muscles_path) else None
crc = lambda s: zlib.crc32((s or "").encode("utf-8")) & 0xFFFFFFFF

def streamed_frames(words):
    raw = struct.pack("<%dI" % len(words), *words); out = []; i = 0
    while i + 8 <= len(raw):
        t = struct.unpack_from("<f", raw, i)[0]; n = struct.unpack_from("<I", raw, i + 4)[0]; i += 8; keys = []
        for _ in range(n):
            keys.append((struct.unpack_from("<i", raw, i)[0],) + struct.unpack_from("<4f", raw, i + 4)); i += 20
        out.append((t, keys))
    return out

def dim(b):
    if b["typeID"] == 4: return 4 if b["attribute"] == 2 else 3
    return 1

def ar_curves(clip):
    """binding identity -> list of components -> list of keys (time, value, in, out)"""
    res = {}
    def vec(kind, lst, comps):
        for c in lst or []:
            keys = c["curve"]["m_Curve"]
            res[(kind, c["path"] or "")] = [[(k["time"], k["value"][x], k["inSlope"][x], k["outSlope"][x]) for k in keys] for x in comps]
    vec("pos", clip.get("m_PositionCurves"), "xyz")
    vec("rot", clip.get("m_RotationCurves"), "xyzw")
    vec("scale", clip.get("m_ScaleCurves"), "xyz")
    vec("euler", clip.get("m_EulerCurves"), "xyz")
    for c in clip.get("m_FloatCurves") or []:
        keys = c["curve"]["m_Curve"]
        res[("float", c["path"] or "", c["attribute"] or "", int(c["classID"]))] = [[(k["time"], k["value"], k["inSlope"], k["outSlope"]) for k in keys]]
    for c in clip.get("m_PPtrCurves") or []:
        res[("pptr", c["path"] or "", c["attribute"] or "", int(c["classID"]))] = [[(k["time"], k["value"]) for k in c["curve"]]]
    return res

report = {"clips": {}, "totals": collections.Counter(), "mode": "project" if proj else "assetripper"}
pidx = json.load(open(os.path.join(proj, "Assets/ParkProject/Recovery372/AssetIndex.json")))["assets"] if proj else {}
guid_key = {e["guid"] + ":" + str(e.get("fileID")): k for k, e in pidx.items() if e.get("guid")}
objs_by_file = collections.defaultdict(list)
for key, row in amap["objects"].items():
    if row["type"] == "AnimationClip": objs_by_file[key.rsplit(":", 1)[0]].append((int(key.rsplit(":", 1)[1]), row))

for fname, rows in sorted(objs_by_file.items()):
    env = UnityPy.load(f"{work}/{fname}")
    objs = {o.path_id: o for o in env.objects}
    sf = list(env.files.values())[0]
    exts = [e.path for e in sf.externals]
    for pid, row in sorted(rows):
        key = f"{fname}:{pid}"; problems = []; T = collections.Counter()
        d = objs[pid].read_typetree(check_read=True)
        if proj:
            ie = pidx[key]; ar = main_doc(os.path.join(proj, ie["path"]), ie["fileID"])
        else:
            ar = main_doc(os.path.join(ar_assets, row["file"]), row["fileID"])
        def chk(ok, what):
            T["checks"] += 1
            if not ok: problems.append(what)
        chk(ar["m_Name"] == d["m_Name"], "name")
        chk(same32(ar["m_SampleRate"], d["m_SampleRate"]), "sampleRate")
        chk(int(ar["m_WrapMode"]) == d["m_WrapMode"], "wrapMode")
        chk(int(ar["m_Legacy"]) == int(d["m_Legacy"]), "legacy")
        for a in ("m_Center", "m_Extent"):
            for x in "xyz": chk(same32(ar["m_Bounds"][a][x], d["m_Bounds"][a][x]), f"bounds.{a}.{x}")
        mc = d["m_MuscleClip"]; st = ar["m_AnimationClipSettings"]
        for k in ("m_StartTime", "m_StopTime", "m_OrientationOffsetY", "m_Level", "m_CycleOffset"):
            chk(same32(st[k], mc[k]), "settings." + k)
        for k in ("m_LoopTime", "m_LoopBlend", "m_LoopBlendOrientation", "m_LoopBlendPositionY", "m_LoopBlendPositionXZ",
                  "m_KeepOriginalOrientation", "m_KeepOriginalPositionY", "m_KeepOriginalPositionXZ", "m_HeightFromFeet", "m_Mirror"):
            chk(int(st[k]) == int(mc[k]), "settings." + k)
        # events
        ev_a, ev_d = ar.get("m_Events") or [], d["m_Events"]
        chk(len(ev_a) == len(ev_d), "events.count")
        for x, y in zip(ev_a, ev_d):
            chk(same32(x["time"], y["time"]) and x["functionName"] == y["functionName"] and (x.get("data") or "") == (y.get("data") or "")
                and same32(x["floatParameter"], y["floatParameter"]) and int(x["intParameter"]) == y["intParameter"]
                and int(x["messageOptions"]) == y["messageOptions"], f"event@{y['time']}:{y['functionName']}")
            T["events"] += 1
        # bindings -> curve index layout (same order Unity uses to lay out the value array)
        bindings = d["m_ClipBindingConstant"]["genericBindings"]
        cd = mc["m_Clip"]["data"]; S = cd["m_StreamedClip"]["curveCount"] + cd["m_StreamedClip"].get("discreteCurveCount", 0); dn = cd["m_DenseClip"]; D = dn["m_CurveCount"]; C = cd["m_ConstantClip"]["data"]
        layout = []; idx = 0
        for b in bindings:
            for comp in range(dim(b)): layout.append((b, comp))
        chk(len(layout) == S + D + len(C), f"curveCount layout={len(layout)} apk={S}+{D}+{len(C)}")
        curves = ar_curves(ar); used = set()
        pptr_map = d["m_ClipBindingConstant"]["pptrCurveMapping"]
        def find(b):
            path_ok = lambda p: crc(p) == b["path"]
            if b["typeID"] == 4 and b["customType"] in (0, 4):
                kind = {1: "pos", 2: "rot", 3: "scale", 4: "euler"}[b["attribute"]]
                for k in curves:
                    if k[0] == kind and path_ok(k[1]): return k, "exact"
                return None, None
            if b["customType"] == 8:
                for k in curves:
                    if k[0] == "float" and k[3] == 95 and k[1] == "":
                        if muscle_names is not None:
                            if k[2] == muscle_names.get(str(b["attribute"])): return k, "muscle-table"
                return None, None
            kinds = ("pptr",) if b["isPPtrCurve"] else ("float",)
            cands = [k for k in curves if k[0] in kinds and int(k[3]) == b["typeID"] and path_ok(k[1])]
            exact = [k for k in cands if crc(k[2]) == b["attribute"]]
            if exact: return exact[0], "crc"
            if b["customType"] != 0 and len(cands) >= 1:
                rest = [k for k in cands if k not in used]
                return (rest[0] if rest else cands[0]), f"converter-name(customType {b['customType']})"
            return None, None
        bmatch = {}
        for bi, b in enumerate(bindings):
            k, how = find(b)
            T["bindings"] += 1
            if k is None:
                problems.append(f"binding {bi} typeID={b['typeID']} attr={b['attribute']} custom={b['customType']} path={b['path']}: no AR curve")
                continue
            if k in used and b["customType"] != 8: problems.append(f"binding {bi}: AR curve used twice {k}")
            used.add(k); bmatch[bi] = k; T["binding:" + how] += 1
            if k[0] in ("float", "pptr") and "path_0x" in k[1]: T["unresolvedPathName"] += 1; report["totals"]["unresolvedPathName"] += 1
        chk(len(used) == len(curves), f"AR has {len(curves) - len(used)} curves without APK binding")
        # values
        frames = streamed_frames(cd["m_StreamedClip"]["data"])
        per_curve = collections.defaultdict(list)
        for fi, (t, keys) in enumerate(frames):
            for kk in keys: per_curve[kk[0]].append((fi, t, kk[1:]))
        bindex = {id(b): bi for bi, b in enumerate(bindings)}
        for ci, (b, comp) in enumerate(layout):
            bi = bindex[id(b)]
            if bi not in bmatch: continue
            arc = curves[bmatch[bi]][comp]
            if ci < S:
                keys = [(fi, t, co) for fi, t, co in per_curve.get(ci, []) if 0 < fi < len(frames) - 1]
                if b["isPPtrCurve"]:
                    keys = [(fi, (0.0 if fi == 0 else t), co) for fi, t, co in per_curve.get(ci, []) if fi < len(frames) - 1]
                    ok = len(keys) == len(arc)
                    for (fi, t, co), ak in zip(keys, arc):
                        tgt = pptr_map[int(co[3])]
                        ext = "self" if tgt["m_FileID"] == 0 else os.path.basename(exts[tgt["m_FileID"] - 1])
                        want = f"{fname if ext == 'self' else ext}:{tgt['m_PathID']}"
                        got = (guid_key if proj else amap["refs"]).get(f"{ak[1].get('guid')}:{ak[1].get('fileID')}")
                        ok &= same32(ak[0], t) and got == want
                    chk(ok, f"pptr curve {ci}"); T["pptrKeys"] += len(keys); continue
                ok = len(keys) == len(arc)
                if not ok: problems.append(f"streamed curve {ci}: {len(keys)} APK keys vs {len(arc)} AR keys"); continue
                maxin = 0.0
                for j, ((fi, t, (a, bb, c, v)), ak) in enumerate(zip(keys, arc)):
                    T["streamedKeys"] += 1
                    special = (a, bb, c) == (0.0, 0.0, 0.0)
                    if not same32(ak[0], t): ok = False; problems.append(f"streamed curve {ci} key {j}: time"); break
                    if not same32(ak[1], v):
                        # Converter rule for step keys (segment coefficients 0,0,0): the key value is written as the
                        # left-sided limit of the previous cubic segment (its end value), with an infinite out-slope.
                        lim = None
                        if special and j > 0:
                            pt, (pa, pb, pc, pv) = keys[j - 1][1], keys[j - 1][2]
                            dt = float(t) - float(pt); lim = ((pa * dt + pb) * dt + pc) * dt + pv
                        if lim is not None and abs(f32(ak[1]) - lim) <= 1e-5 * max(1.0, abs(lim)):
                            dv = abs(f32(ak[1]) - v); T["stepKeyLeftLimit"] += 1
                            T["stepKeyMaxAbsDiff"] = max(T.get("stepKeyMaxAbsDiff", 0.0), dv)
                            T["stepKeyMaxRelDiff"] = max(T.get("stepKeyMaxRelDiff", 0.0), dv / max(1e-6, abs(v)))
                            continue
                        ok = False; problems.append(f"streamed curve {ci} key {j}: value {ak[1]} vs {v} (lim {lim})"); break
                    if not special and not same32(ak[3], c): ok = False; problems.append(f"streamed curve {ci} key {j}: outSlope"); break
                    if j > 0:
                        pt, (pa, pb, pc, pv) = keys[j - 1][1], keys[j - 1][2]
                        if (pa, pb, pc) != (0.0, 0.0, 0.0):
                            dt = float(t) - float(pt); want = 3 * pa * dt * dt + 2 * pb * dt + pc
                            got = f32(ak[2]); err = abs(got - want) / max(1.0, abs(want))
                            maxin = max(maxin, err)
                            if err > 1e-4: ok = False; problems.append(f"streamed curve {ci} key {j}: inSlope {got} vs {want}"); break
                T["maxInSlopeRelErr"] = max(T.get("maxInSlopeRelErr", 0), maxin)
                chk(ok, f"streamed curve {ci}")
            elif ci < S + D:
                c0 = ci - S; n = dn["m_FrameCount"]
                vals = [dn["m_SampleArray"][fi * D + c0] for fi in range(n)]
                ok = len(arc) == n and all(same32(ak[1], v) for ak, v in zip(arc, vals))
                ok &= all(same32(ak[0], f32(fi / f32(dn["m_SampleRate"]) + dn["m_BeginTime"])) or abs(f32(ak[0]) - (fi / dn["m_SampleRate"] + dn["m_BeginTime"])) < 1e-6 for fi, ak in enumerate(arc))
                T["denseSamples"] += n; chk(ok, f"dense curve {ci}")
            else:
                if ci - S - D >= len(C): problems.append(f"curve {ci} beyond APK value arrays"); continue
                v = C[ci - S - D]
                ok = len(arc) in (1, 2) and all(same32(ak[1], v) for ak in arc)
                T["constantValues"] += 1; chk(ok, f"constant curve {ci}")
        T["dense"] = int(D > 0); T["humanoid"] = int(any(b["customType"] == 8 for b in bindings))
        status = "EXACT" if not problems else "MISMATCH"
        report["clips"][key] = {"name": d["m_Name"], "file": row["file"], "status": status, "problems": problems[:20], "counts": dict(T)}
        for k, v in T.items():
            if k in ("maxInSlopeRelErr", "stepKeyMaxAbsDiff", "stepKeyMaxRelDiff"): report["totals"][k] = max(report["totals"].get(k, 0), v)
            else: report["totals"][k] += v
        report["totals"][status] += 1
        if problems: print(key, d["m_Name"], status, problems[:3], flush=True)
json.dump(report, open(out, "w"), indent=1, ensure_ascii=False)
print(json.dumps(report["totals"], indent=0))
