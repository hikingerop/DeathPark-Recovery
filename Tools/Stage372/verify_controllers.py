# Stage37.2: verification of AssetRipper's rebuilt AnimatorControllers (.controller) against the runtime
# ControllerConstant in the APK (UnityPy strict read). Names are checked through the controller's own TOS table and by
# recomputing CRC32 of AssetRipper's names. Compared: parameters (name, type, default), layers (name, blending, weight,
# IK pass, sync), states (name, full path hash, tag, speed, cycle offset, mirror, IK on feet, write defaults, speed/mirror/
# cycle/time parameters, motion -> clip object), blend trees (type, parameters, children, thresholds), every transition
# (destination, conditions with mode/parameter/threshold, duration, offset, exit time, flags), any-state and entry
# transitions, default state.
# Usage: python3 -I verify_controllers.py <apk work> <AR Assets> <ar_map.json> <out.json>
import sys, os, json, zlib, collections
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import UnityPy
from ar_yaml import load_docs, same32

work, ar_assets, map_path, out = sys.argv[1:5]
amap = json.load(open(map_path))
guid_to_key = {}
for k, r in amap["objects"].items():
    if r.get("guid"): guid_to_key.setdefault(r["guid"], k)
crc = lambda s: zlib.crc32((s or "").encode("utf-8")) & 0xFFFFFFFF
rep = {"controllers": {}}
for key, row in sorted(amap["objects"].items()):
    if row["type"] != "AnimatorController": continue
    fname, pid = key.rsplit(":", 1)
    env = UnityPy.load(f"{work}/{fname}")
    o = [x for x in env.objects if x.path_id == int(pid)][0]
    d = o.read_typetree(check_read=True)
    tos = {h: n for h, n in d["m_TOS"]}
    C = d["m_Controller"]
    docs = {fid: (cid, next(iter(v.values()))) for cid, fid, v in load_docs(os.path.join(ar_assets, row["file"]))}
    ctrl = docs[row["fileID"]][1]
    P = []; T = collections.Counter()
    def chk(ok, what):
        T["checks"] += 1
        if not ok: P.append(what)
    # parameters
    vals = C["m_Values"]["data"]["m_ValueArray"]; dv = C["m_DefaultValues"]["data"]
    pars = ctrl.get("m_AnimatorParameters") or []
    chk(len(pars) == len(vals), f"parameter count {len(pars)} vs {len(vals)}")
    for p, v in zip(pars, vals):
        T["parameters"] += 1
        name = tos.get(v["m_ID"])
        chk(p["m_Name"] == name and crc(p["m_Name"]) == v["m_ID"], f"param name {p['m_Name']} vs {name}")
        chk(int(p["m_Type"]) == v["m_Type"], f"param {name} type {p['m_Type']} vs {v['m_Type']}")
        if v["m_Type"] == 1: chk(same32(p["m_DefaultFloat"], dv["m_FloatValues"][v["m_Index"]]), f"param {name} default")
        elif v["m_Type"] == 3: chk(int(p["m_DefaultInt"]) == dv["m_IntValues"][v["m_Index"]], f"param {name} default")
        elif v["m_Type"] in (4, 9): chk(int(p["m_DefaultBool"]) == int(dv["m_BoolValues"][v["m_Index"]]), f"param {name} default")
    # layers
    layers = ctrl["m_AnimatorLayers"]
    chk(len(layers) == len(C["m_LayerArray"]), "layer count")
    for li, (L, LC) in enumerate(zip(layers, C["m_LayerArray"])):
        lc = LC["data"]; T["layers"] += 1
        chk(crc(L["m_Name"]) == lc["m_Binding"] and tos.get(lc["m_Binding"]) == L["m_Name"], f"layer {li} name {L['m_Name']}")
        chk(int(L["m_BlendingMode"]) == lc["(int&)m_LayerBlendingMode"], f"layer {li} blending")
        chk(same32(L["m_DefaultWeight"], lc["m_DefaultWeight"]), f"layer {li} weight")
        chk(int(L["m_IKPass"]) == int(lc["m_IKPass"]), f"layer {li} IK pass")
        chk(int(L["m_SyncedLayerAffectsTiming"]) == int(lc["m_SyncedLayerAffectsTiming"]), f"layer {li} sync timing")
        sm_c = C["m_StateMachineArray"][lc["m_StateMachineIndex"]]["data"]
        # flatten AR state machine hierarchy into (fullPath, state)
        states = []
        def walk(sm_fid, prefix):
            sm = docs[sm_fid][1]
            for cs in sm.get("m_ChildStates") or []:
                st = docs[cs["m_State"]["fileID"]][1]; states.append((prefix + "." + st["m_Name"], cs["m_State"]["fileID"], st))
            for csm in sm.get("m_ChildStateMachines") or []:
                sub = docs[csm["m_StateMachine"]["fileID"]][1]; walk(csm["m_StateMachine"]["fileID"], prefix + "." + sub["m_Name"])
            return sm
        root_sm = walk(L["m_StateMachine"]["fileID"], L["m_Name"])
        sc = [s["data"] for s in sm_c["m_StateConstantArray"]]
        chk(len(states) == len(sc), f"layer {li} state count {len(states)} vs {len(sc)}")
        by_full = {crc(fp): (fp, fid, st) for fp, fid, st in states}
        idx_to_fid = {}
        for si, s in enumerate(sc):
            m = by_full.get(s["m_FullPathID"])
            if not m: P.append(f"state {tos.get(s['m_NameID'])}: no AR state with full path hash"); continue
            fp, fid, st = m; idx_to_fid[si] = fid; T["states"] += 1
            chk(st["m_Name"] == tos.get(s["m_NameID"]), f"state {fp} name")
            chk(crc(st.get("m_Tag") or "") == s["m_TagID"] or (not st.get("m_Tag") and s["m_TagID"] == 0), f"state {fp} tag")
            for a, b in (("m_Speed", "m_Speed"), ("m_CycleOffset", "m_CycleOffset")): chk(same32(st[a], s[b]), f"state {fp} {a}")
            for a in ("m_IKOnFeet", "m_WriteDefaultValues", "m_Mirror"): chk(int(st[a]) == int(s[a]), f"state {fp} {a}")
            for nm, idk, act in (("m_SpeedParameter", "m_SpeedParamID", "m_SpeedParameterActive"), ("m_MirrorParameter", "m_MirrorParamID", "m_MirrorParameterActive"),
                                 ("m_CycleOffsetParameter", "m_CycleOffsetParamID", "m_CycleOffsetParameterActive"), ("m_TimeParameter", "m_TimeParamID", "m_TimeParameterActive")):
                if int(st[act]): chk(crc(st[nm]) == s[idk], f"state {fp} {nm}")
                else: chk(s[idk] == 0, f"state {fp} {nm} inactive in AR but set in APK")
            # motion
            bts = s["m_BlendTreeConstantArray"]
            mref = st["m_Motion"]
            if not bts: chk(not mref.get("fileID"), f"state {fp} motion should be empty")
            else:
                nodes = bts[0]["data"]["m_NodeArray"]
                def motion_of(ref, ni):
                    n = nodes[ni]["data"]
                    if not n["m_ChildIndices"]:
                        cid = n["m_ClipID"]
                        want = None
                        if cid != 0xFFFFFFFF and cid < len(d["m_AnimationClips"]):
                            pp = d["m_AnimationClips"][cid]
                            want = f"{fname}:{pp['m_PathID']}" if pp["m_FileID"] == 0 else None
                        got = guid_to_key.get(ref.get("guid")) if ref.get("guid") else None
                        chk(got == want, f"state {fp} motion clip {got} vs {want}"); T["motions"] += 1
                        return
                    bt = docs[ref["fileID"]][1]; T["blendTrees"] += 1
                    chk(int(bt["m_BlendType"]) == n["m_BlendType"], f"blendtree {fp} type")
                    chk(crc(bt["m_BlendParameter"]) == n["m_BlendEventID"], f"blendtree {fp} param")
                    if n["m_BlendType"] in (1, 2, 3): chk(crc(bt["m_BlendParameterY"]) == n["m_BlendEventYID"], f"blendtree {fp} paramY")
                    ch = bt["m_Childs"]; chk(len(ch) == len(n["m_ChildIndices"]), f"blendtree {fp} child count")
                    thr = n["m_Blend1dData"]["data"]["m_ChildThresholdArray"]
                    for k, (c, ci) in enumerate(zip(ch, n["m_ChildIndices"])):
                        if n["m_BlendType"] == 0: chk(same32(c["m_Threshold"], thr[k]), f"blendtree {fp} threshold {k}")
                        motion_of(c["m_Motion"], ci)
                motion_of(mref, 0)
        # transitions (state, any-state, entry)
        def cmp_tr(tdoc, tc, where):
            T["transitions"] += 1
            dest = tc["m_DestinationState"]
            if dest < 30000:
                chk(tdoc["m_DstState"]["fileID"] == idx_to_fid.get(dest), f"{where}: destination")
            else:
                chk(int(tdoc.get("m_IsExit", 0)) == 1 or tdoc["m_DstStateMachine"]["fileID"] != 0, f"{where}: exit/state machine destination")
            conds = tdoc["m_Conditions"] or []; cc = [c["data"] for c in tc["m_ConditionConstantArray"]]
            chk(len(conds) == len(cc), f"{where}: condition count")
            for c, k in zip(conds, cc):
                T["conditions"] += 1
                chk(int(c["m_ConditionMode"]) == k["m_ConditionMode"] and crc(c["m_ConditionEvent"]) == k["m_EventID"] and same32(c["m_EventTreshold"], k["m_EventThreshold"]),
                    f"{where}: condition {c} vs {k}")
            for a in ("m_TransitionDuration", "m_TransitionOffset", "m_ExitTime"): chk(same32(tdoc[a], tc[a]), f"{where}: {a}")
            for a in ("m_HasExitTime", "m_HasFixedDuration", "m_InterruptionSource", "m_OrderedInterruption", "m_CanTransitionToSelf"):
                chk(int(tdoc[a]) == int(tc[a]), f"{where}: {a}")
        for si, s in enumerate(sc):
            if si not in idx_to_fid: continue
            st = docs[idx_to_fid[si]][1]; trs = st.get("m_Transitions") or []
            chk(len(trs) == len(s["m_TransitionConstantArray"]), f"state {st['m_Name']} transition count {len(trs)} vs {len(s['m_TransitionConstantArray'])}")
            for ti, (tr, tc) in enumerate(zip(trs, s["m_TransitionConstantArray"])):
                cmp_tr(docs[tr["fileID"]][1], tc["data"], f"{st['m_Name']}#{ti}")
        anys = root_sm.get("m_AnyStateTransitions") or []
        chk(len(anys) == len(sm_c["m_AnyStateTransitionConstantArray"]), "any-state transition count")
        for ti, (tr, tc) in enumerate(zip(anys, sm_c["m_AnyStateTransitionConstantArray"])):
            cmp_tr(docs[tr["fileID"]][1], tc["data"], f"AnyState#{ti}")
        chk(root_sm["m_DefaultState"]["fileID"] == idx_to_fid.get(sm_c["m_DefaultState"]), "default state")
        entry_sel = [x["data"] for x in sm_c["m_SelectorStateConstantArray"] if x["data"]["m_IsEntry"] and x["data"]["m_FullPathID"] == crc(L["m_Name"])]
        ent = root_sm.get("m_EntryTransitions") or []
        # the root entry selector always holds the default-state transition last; explicit entry transitions precede it
        if entry_sel:
            explicit = entry_sel[0]["m_TransitionConstantArray"][:-1]
            chk(len(ent) == len(explicit), f"entry transition count {len(ent)} vs {len(explicit)}")
    rep["controllers"][key] = {"name": d["m_Name"], "file": row["file"], "status": "EXACT" if not P else "MISMATCH", "problems": P, "counts": dict(T)}
    print(key, d["m_Name"], "EXACT" if not P else "MISMATCH", dict(T), P[:5])
json.dump(rep, open(out, "w"), indent=1, ensure_ascii=False)
