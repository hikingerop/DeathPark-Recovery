# Export concise per-version comparison results into /home/user/park/reports/libraries/*.json
import json, os
W='/home/user/park/tools/libcheck/work'; O='/home/user/park/reports/libraries'
def slim(r):
    out={k:r[k] for k in ('package','version','assembly','asmdef','sources','version_defines','compile_errors') if k in r}
    out['api_summary']=r.get('api'); out['api_mismatches']=r.get('api_mismatches',[]); out['present_in_candidate_absent_in_apk']=r.get('absent_in_apk',[])
    out['string_literal_check']=r.get('strings'); out['string_literal_mismatches']=r.get('string_mismatches',[])
    out['string_literal_inlined_extras']=r.get('string_inlined',[])
    out['monoscript_table']=r.get('monoscript')
    return out
for pkg in ('com.unity.postprocessing','com.unity.timeline','com.unity.ai.navigation'):
    p=f'{W}/pkgs/{pkg}_results.json'
    if os.path.exists(p):
        R=json.load(open(p))
        json.dump([slim(r) for r in R],open(f'{O}/{pkg}_versions.json','w'),indent=1)
# UIEffect
p=f'{W}/uieffect/results.json'
if os.path.exists(p):
    R=json.load(open(p)); out=[]
    for r in R:
        if 'same_as' in r: out.append({'rev':r['rev'],'commit':r['commit'],'runtime_source_set':r['source_set'],'identical_runtime_cs_to':r['same_as']}); continue
        out.append({'rev':r['rev'],'commit':r['commit'],'runtime_source_set':r['source_set'],'files':r.get('files'),'symbols_in_source':r.get('symbols'),
                    'compile_errors':r.get('compile_errors'),'api_summary':r.get('api'),'api_mismatches':r.get('mismatches',[]),
                    'present_in_candidate_absent_in_apk':r.get('absent_in_apk',[]),'string_literal_check':r.get('strings'),
                    'string_literal_mismatches':r.get('string_mismatches',[])})
    json.dump(out,open(f'{O}/uieffect_commits.json','w'),indent=1)
# ugui
if os.path.exists(f'{W}/ugui/compare.json'):
    C=json.load(open(f'{W}/ugui/compare.json')); S=json.load(open(f'{W}/ugui/strings.json'))
    import sys; sys.path.insert(0,'/home/user/park/tools/libcheck/scripts'); import apicompare as ac
    d={'package':'com.unity.ugui','version':'2.0.0 (built into Unity 6000.0.66f2)','assembly':'UnityEngine.UI',
       'api_summary':ac.summary(C),'api_mismatches':C['mismatches'],'present_in_candidate_absent_in_apk':C['stripped'],
       'string_literal_check':{k:v for k,v in S.items() if k!='details'},'string_literal_details':S['details']}
    ms=f'{W}/pkgs/com.unity.ugui/2.0.0/monoscript.json'
    if os.path.exists(ms): d['monoscript_table']=json.load(open(ms))
    json.dump(d,open(f'{O}/com.unity.ugui_2.0.0.json','w'),indent=1)
print('exported')
