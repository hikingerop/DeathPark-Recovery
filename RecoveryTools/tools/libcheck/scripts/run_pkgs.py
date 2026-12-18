import sys, json, glob, os, re
sys.path.insert(0,'/home/user/park/tools/libcheck/scripts')
import pkgcheck as pk
X='/home/user/park/tools/libcheck/dl/registry/x'
DD='/home/user/park/tools/libcheck/dump/DummyDll'
W='/home/user/park/tools/libcheck/work/pkgs'
jobs={'com.unity.postprocessing':('Unity.Postprocessing.Runtime','141166b789e3'),
      'com.unity.timeline':('Unity.Timeline','8cd8509afae5'),
      'com.unity.ai.navigation':('Unity.AI.Navigation','42d896194035')}
sel=sys.argv[1:] or list(jobs)
for pkg in sel:
    asm,h=jobs[pkg]
    vers=sorted([d.split(pkg+'-')[1] for d in os.listdir(X) if d.startswith(pkg+'-')],key=pk.vkey)
    res=[]
    for v in vers:
        r=pk.check(pkg,v,f'{X}/{pkg}-{v}/package',asm,f'{DD}/{asm}.dll',h,f'{W}/{pkg}/{v}')
        res.append(r)
        print(pkg,v,'errs' if r['compile_errors'] else '', 'api_mm',r.get('api',{}).get('mismatch_total'),'absent',sum(r.get('api',{}).get('absent_in_apk',{}).values()) if r.get('api') else None,
              'str_mm',r.get('strings',{}).get('mismatch'),'call_incons',r.get('callcheck',{}).get('inconsistent'),'ms_exact',r.get('monoscript',{}).get('exact'),flush=True)
        if r['compile_errors']: print('   ',r['compile_errors'][:2])
    json.dump(res,open(f'{W}/{pkg}_results.json','w'),indent=1)
