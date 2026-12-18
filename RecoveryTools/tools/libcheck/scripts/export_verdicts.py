# Machine-readable verdicts (supporting data) for the libraries decided so far.
import json, os
O='/home/user/park/reports/libraries/verdicts.json'
W='/home/user/park/tools/libcheck/work'
def pkgres(pkg,ver):
    for r in json.load(open(f'{W}/pkgs/{pkg}_results.json')):
        if r['version']==ver: return r
def counts(api):
    return {k:api.get(k) for k in ('types_apk','types_cand','types_matched','fields_apk','fields_matched','methods_apk','methods_matched','props_apk','props_matched','events_apk','events_matched','mismatch_total','absent_in_apk')}
V={'unity_version':'6000.0.66f2','status':'partial','libraries':{}}
ug=json.load(open('/home/user/park/reports/libraries/com.unity.ugui_2.0.0.json'))
V['libraries']['com.unity.ugui']={'verdict':'EXACT','version':'2.0.0 (built-in, Unity 6000.0.66f2)','manifest':'"com.unity.ugui": "2.0.0"',
  'api':counts(ug['api_summary']),'strings':ug['string_literal_check'],'apk_path_prefix':'Library\\PackageCache\\com.unity.ugui@cec3688a7c38'}
V['libraries']['Unity.TextMeshPro']={'verdict':'UNDECIDABLE (assembly fully stripped; 0 types in metadata)','version':'part of com.unity.ugui 2.0.0','manifest':None}
for pkg,ver,h in (('com.unity.postprocessing','3.5.4','141166b789e3'),('com.unity.timeline','1.8.12','8cd8509afae5'),('com.unity.ai.navigation','2.0.13','42d896194035')):
    r=pkgres(pkg,ver)
    allr=json.load(open(f'{W}/pkgs/{pkg}_results.json'))
    V['libraries'][pkg]={'verdict':'EXACT','version':ver,'manifest':f'"{pkg}": "{ver}"','apk_packagecache_hash':h,
      'registry_shasum_prefix_match':ver,'api':counts(r['api']),'strings':{k:r['strings'][k] for k in ('methods_checked','equal','native_extra_explained_by_inlining','mismatch')},
      'monoscript_table_exact':r['monoscript'].get('exact'),
      'all_versions':{x['version']:{'api_mismatches':x.get('api',{}).get('mismatch_total'),'absent_in_apk':sum(x.get('api',{}).get('absent_in_apk',{}).values()) if x.get('api') else None,
                     'string_mismatches':x.get('strings',{}).get('mismatch'),'monoscript_exact':x.get('monoscript',{}).get('exact')} for x in allr}}
V['libraries']['com.unity.postprocessing']['note']='project currently uses 3.4.0 -> NOT EXACT (10 API mismatches), must be 3.5.4'
ue=json.load(open('/home/user/park/reports/libraries/uieffect_commits.json'))
best=[x for x in ue if x.get('runtime_source_set')=='4fd2e701dffc']
m=[x for x in best if 'api_summary' in x][0]
V['libraries']['UIEffect (Coffee.UIExtensions)']={'verdict':'EXACT','version':'git tag v3.2.0 (7ed4146b2ec44ee4d212be2f3e759859abff9747)','manifest':None,
  'install':'copy runtime Scripts + UI-Effect-HSV/Shiny shaders + cgincs + Assets/UIEffect_Demo/*.cs from tag v3.2.0 into Assets/; do NOT define TMP_PRESENT',
  'identical_runtime_source_commits':[x['rev'] for x in best],'api':counts(m['api_summary']),'strings':m['string_literal_check'],
  'shaders_in_apk':['UI/Hidden/UI-Effect-HSV','UI/Hidden/UI-Effect-Shiny'],'shader_check':'properties/tags/state/keywords/GLSL logic match v3.2.0',
  'rejected':{'v3.1.0':'16 API mismatches (Play(bool,..)/Stop(bool)/m_Reverse missing; m_ImmediateCapturing extra)','4c7290d':'2 extra types MaterialEntity/MaterialRepository'}}
json.dump(V,open(O,'w'),indent=1)
print('written',O)
