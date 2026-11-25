# Independent check of the Stage38.5 package against the APK: 13 clown AnimationClips (sharedassets0 983-994, 1004)
# and Avatars SClown (1133) / PennyClown (1132). Usage: python3 -I verify_stage385_animation.py <apk work dir> <Imports/Stage385_Verified>
import sys, json, struct, math, glob, UnityPy
work, imp = sys.argv[1], sys.argv[2]
objs = {o.path_id: o for o in UnityPy.load(f"{work}/sharedassets0.assets").objects}
def streamed(words):
    raw = struct.pack('<%dI' % len(words), *words); out = []; i = 0
    while i + 8 <= len(raw):
        t = struct.unpack_from('<f', raw, i)[0]; n = struct.unpack_from('<I', raw, i + 4)[0]; i += 8; keys = []
        for _ in range(n):
            keys.append([struct.unpack_from('<i', raw, i)[0], *struct.unpack_from('<4f', raw, i + 4)]); i += 20
        out.append({'time': t, 'keys': keys})
    return out
def num(x): return float({'+Infinity': 'inf', 'Infinity': 'inf', '-Infinity': '-inf'}.get(x, x)) if isinstance(x, str) else x
def same(a, b):
    a, b = num(a), num(b)
    if isinstance(a, float) or isinstance(b, float):
        a, b = float(a), float(b); return (math.isnan(a) and math.isnan(b)) or a == b
    return a == b
ok = True; values = 0
for f in sorted(glob.glob(f"{imp}/DecodedAnimation/clip_*.json")):
    pid = int(f.split('_')[-1].split('.')[0]); m = json.load(open(f)); d = objs[pid].read_typetree(check_read=True)
    mc = d['m_MuscleClip']; cd = mc['m_Clip']['data']; dn = cd['m_DenseClip']; cn = cd['m_ConstantClip']['data']; st = streamed(cd['m_StreamedClip']['data'])
    checks = [d['m_Name'] == m['name'], same(d['m_SampleRate'], m['sampleRate']), same(mc['m_StartTime'], m['startTime']), same(mc['m_StopTime'], m['stopTime']),
              dn['m_FrameCount'] == m['denseFrameCount'], dn['m_CurveCount'] == m['denseCurveCount'],
              len(dn['m_SampleArray']) == len(m['denseSamples']) and all(same(a, b) for a, b in zip(dn['m_SampleArray'], m['denseSamples'])),
              len(cn) == len(m['constantSamples']) and all(same(a, b) for a, b in zip(cn, m['constantSamples'])),
              len(st) == len(m['streamFrames']) and all(same(x['time'], y['time']) and all(all(same(p, q) for p, q in zip(k1, k2)) for k1, k2 in zip(x['keys'], y['keys'])) for x, y in zip(st, m['streamFrames'])),
              all(b['path'] == x['pathHash'] and b['attribute'] == x['attribute'] and b['typeID'] == x['classId'] for b, x in zip(d['m_ClipBindingConstant']['genericBindings'], m['bindings'])) and len(d['m_ClipBindingConstant']['genericBindings']) == len(m['bindings']),
              len(d['m_Events']) == len(m['events']) and all(same(e['time'], x['time']) and e['functionName'] == x['function'] for e, x in zip(d['m_Events'], m['events']))]
    values += len(dn['m_SampleArray']) + len(cn) + sum(len(fr['keys']) * 4 for fr in st)
    print(pid, d['m_Name'], 'EXACT' if all(checks) else 'MISMATCH'); ok &= all(checks)
def fl(x): return [x['t']['x'], x['t']['y'], x['t']['z'], x['q']['x'], x['q']['y'], x['q']['z'], x['q']['w'], x['s']['x'], x['s']['y'], x['s']['z']]
def fm(x): return list(x['position']) + list(x['rotation']) + list(x['scale'])
for n, pid in (('SClown', 1133), ('PennyClown', 1132)):
    m = json.load(open(f"{imp}/Avatar_{n}_Decoded.json")); a = objs[pid].read_typetree()['m_Avatar']; sk = a['m_AvatarSkeleton']['data']
    checks = [[x['m_ParentId'] for x in sk['m_Node']] == [x['parent'] for x in m['avatarSkeleton']['nodes']], list(sk['m_ID']) == list(m['avatarSkeleton']['ids']),
              all(fl(x) == fm(y) for x, y in zip(a['m_AvatarSkeletonPose']['data']['m_X'], m['avatarPose'])), all(fl(x) == fm(y) for x, y in zip(a['m_DefaultPose']['data']['m_X'], m['defaultPose'])),
              list(a['m_Human']['data']['m_HumanBoneIndex']) == list(m['human']['humanBoneIndex'])]
    print(n, 'EXACT' if all(checks) else 'MISMATCH'); ok &= all(checks)
print('values compared', values, 'RESULT', 'EXACT' if ok else 'MISMATCH')
