# Stage37.2: semantic verification of AssetRipper's editor AudioMixer (.mixer) against the runtime AudioMixerConstant.
# Every snapshot value (all parameters, in constant order) must equal the APK value bit-exactly and be attached to the
# right parameter: group volume/pitch GUIDs, effect wet-mix and parameter GUIDs; group hierarchy, effect order and types,
# send targets, snapshot names/GUIDs and exposed parameters (by name CRC32) are checked too.
# Usage: python3 -I verify_mixer.py <apk work> <AR Assets> <ar_map.json> <out.json>
import sys, os, json, zlib
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import UnityPy
from ar_yaml import load_docs, same32
work, ar_assets, map_path, out = sys.argv[1:5]
amap = json.load(open(map_path))
key = next(k for k, r in amap["objects"].items() if r["type"] == "AudioMixerController")
row = amap["objects"][key]
env = UnityPy.load(f"{work}/{key.rsplit(':', 1)[0]}")
objs = {o.path_id: o for o in env.objects}
d = objs[int(key.rsplit(":", 1)[1])].read_typetree(check_read=True); mc = d["m_MixerConstant"]
docs = {fid: (cid, next(iter(v.values()))) for cid, fid, v in load_docs(os.path.join(ar_assets, row["file"]), raw=True)}
def guid(g): return "".join(f"{g[f'data[{i}]']:08x}"[::-1] for i in range(4))
P = []; n = 0
def chk(ok, what):
    global n; n += 1
    if not ok: P.append(what)
groups = {v["m_GroupID"]: (fid, v) for fid, (cid, v) in docs.items() if cid == 243}
effects = {v["m_EffectID"]: (fid, v) for fid, (cid, v) in docs.items() if cid == 244}
snaps = {v["m_SnapshotID"]: (fid, v) for fid, (cid, v) in docs.items() if cid == 245}
gguids = [guid(g) for g in mc["groupGUIDs"]]; eguids = [guid(g) for g in mc["effectGUIDs"]]; sguids = [guid(g) for g in mc["snapshotGUIDs"]]
chk(sorted(gguids) == sorted(groups), "group GUID set"); extra = sorted(set(effects) - set(eguids))
chk(set(eguids) <= set(effects), "effect GUID set (APK effects missing in export)")
# the editor requires an Attenuation effect in every group; the runtime constant has none for groups whose fader is the
# group volume only. Extra effects are accepted only if they are such Attenuation effects (no runtime data, no parameters).
chk(all(effects[g][1]["m_EffectName"] == "Attenuation" and not (effects[g][1]["m_Parameters"] or []) for g in extra), "extra effects other than Attenuation"); chk(sorted(sguids) == sorted(snaps), "snapshot GUID set")
param_at = {}   # value index -> AR parameter GUID
for gi, (g, gc) in enumerate(zip(gguids, mc["groups"])):
    fid, gv = groups[g]
    param_at[gc["volumeIndex"]] = gv["m_Volume"]; param_at[gc["pitchIndex"]] = gv["m_Pitch"]
    parent = gc["parentConstantIndex"]
    if parent >= 0: chk(any(int(c["fileID"]) == fid for c in (groups[gguids[parent]][1]["m_Children"] or [])), f"group {gv['m_Name']} parent")
    for b in ("mute", "solo", "bypassEffects"): chk(int(gv["m_" + b[0].upper() + b[1:]] if b != "bypassEffects" else gv["m_BypassEffects"]) == int(gc[b]), f"group {gv['m_Name']} {b}")
    # effect order within the group
    order = [eguids[i] for i, e in enumerate(mc["effects"]) if e["groupConstantIndex"] == gi]
    got = [docs[int(e["fileID"])][1]["m_EffectID"] for e in (gv["m_Effects"] or [])]
    got = [x for x in got if x in set(eguids)]
    chk(order == got, f"group {gv['m_Name']} effect order")
TYPES = {-1: "?", -2: "Attenuation", -3: "Send", -4: "Receive", -5: "Duck Volume"}
for ei, (e, ec) in enumerate(zip(eguids, mc["effects"])):
    fid, ev = effects[e]
    if ec["type"] in TYPES and ec["type"] != -1: chk(ev["m_EffectName"] == TYPES[ec["type"]], f"effect {ei} type {ev['m_EffectName']} vs {ec['type']}")
    if ec["wetMixLevelIndex"] != 0xFFFFFFFF: param_at[ec["wetMixLevelIndex"]] = ev["m_MixLevel"]
    for k, pi in enumerate(ec["parameterIndices"]): param_at[pi] = ev["m_Parameters"][k]["m_GUID"]
    if ec["sendTargetEffectIndex"] != 0xFFFFFFFF:
        chk(int(ev["m_SendTarget"]["fileID"]) == effects[eguids[ec["sendTargetEffectIndex"]]][0], f"effect {ei} send target")
    chk(int(ev["m_Bypass"]) == int(ec["bypass"]), f"effect {ei} bypass")
values = 0
for si, (s, sc) in enumerate(zip(sguids, mc["snapshots"])):
    fid, sv = snaps[s]
    chk(zlib.crc32(sv["m_Name"].encode()) == sc["nameHash"], f"snapshot {sv['m_Name']} name hash")
    fv = sv["m_FloatValues"] or {}
    for vi, v in enumerate(sc["values"]):
        if vi not in param_at: continue
        values += 1
        chk(param_at[vi] in fv and same32(fv[param_at[vi]], v), f"snapshot {sv['m_Name']} value {vi}")
    chk(len(fv) == len(param_at), f"snapshot {sv['m_Name']} has {len(fv)} values, constant maps {len(param_at)}")
ctrl = docs[row["fileID"]][1]
exp = ctrl["m_ExposedParameters"] or []
chk(sorted(zlib.crc32(x["name"].encode()) for x in exp) == sorted(mc["exposedParameterNames"]), "exposed parameter name hashes")
for x, h, idx in zip(exp, mc["exposedParameterNames"], mc["exposedParameterIndices"]):
    chk(param_at.get(idx) == x["guid"], f"exposed {x['name']} -> parameter")
unmapped = [i for i in range(len(mc["snapshots"][0]["values"])) if i not in param_at]
r = {"key": key, "checks": n, "editorOnlyAttenuationEffectsAdded": len(extra), "problems": P, "snapshotValuesCompared": values, "valueIndicesWithoutParameter": unmapped,
     "groups": len(gguids), "effects": len(eguids), "snapshots": len(sguids), "status": "EXACT" if not P else "MISMATCH",
     "effectParameterNames": sorted({p["m_ParameterName"] for _, (c, v) in docs.items() if c == 244 for p in (v["m_Parameters"] or [])}),
     "exposedNamesInExport": [x["name"] for x in exp]}
json.dump(r, open(out, "w"), indent=1, ensure_ascii=False); print(json.dumps(r, ensure_ascii=False)[:1500])
