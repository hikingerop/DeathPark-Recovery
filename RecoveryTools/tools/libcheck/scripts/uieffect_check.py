import sys, os, subprocess, hashlib, json, collections
sys.path.insert(0,'/home/user/park/tools/libcheck/scripts')
import pcompile as pc, apicompare as ac, strcheck, native, callcheck
REPO='/home/user/park/thirdparty/UIEffect'
W='/home/user/park/tools/libcheck/work/uieffect'
UGUI='/home/user/park/tools/libcheck/work/ugui/UnityEngine.UI.dll'
APK_API=W+'/apk_api.json'
os.makedirs(W,exist_ok=True)
pc.apidump('/home/user/park/tools/libcheck/dump/DummyDll/Assembly-CSharp.dll',APK_API,ns=['Coffee'],types=['Packer'])
def git(*a): return subprocess.run(['git','-C',REPO]+list(a),capture_output=True,check=True).stdout
def runtime_files(rev):
    files=git('ls-tree','-r','--name-only',rev).decode().splitlines()
    out=[]
    for f in files:
        if not f.endswith('.cs') or not f.startswith('Assets/'): continue
        parts=f.split('/')
        if 'Editor' in parts[:-1]: continue
        out.append(f)
    return sorted(out)
revs=[l.split()[0] for l in git('log','--format=%h %ad','--date=short','v3.0.0^..3d618d1').decode().splitlines()]
revs+= ['v2.8.3','v3.0.0','v3.0.4','v3.1.0','v3.2.0','4b7e8e1']
seen={}; results=[]
N=native.get()
for rev in revs:
    full=git('rev-parse',rev+'^{commit}').decode().strip()
    files=runtime_files(rev)
    h=hashlib.sha1()
    blobs={}
    for f in files:
        b=git('show',rev+':'+f); blobs[f]=b; h.update(f.encode()+b'\0'+b)
    key=h.hexdigest()[:12]
    if key in seen:
        results.append({'rev':rev,'commit':full,'source_set':key,'same_as':seen[key]}); continue
    seen[key]=rev
    d=os.path.join(W,'src',key); os.makedirs(d,exist_ok=True)
    paths=[]
    for f,b in blobs.items():
        p=os.path.join(d,f); os.makedirs(os.path.dirname(p),exist_ok=True); open(p,'wb').write(b); paths.append(p)
    syms=pc.symbols_used(paths)
    variants={'noTMP':[]}
    for vname,extra in variants.items():
        outd=os.path.join(W,'bin',key+'_'+vname)
        dll,errs,_=pc.compile('Assembly-CSharp',paths,outd,refs=[UGUI],defines=extra+['UNITY_POST_PROCESSING_STACK_V2'])
        r={'rev':rev,'commit':full,'source_set':key,'variant':vname,'files':len(paths),'symbols':syms,'compile_errors':errs[:5]}
        if dll:
            cj=os.path.join(outd,'api.json'); pc.apidump(dll,cj,ns=['Coffee'],types=['Packer'],dirs=[os.path.dirname(UGUI)])
            R,A,C=ac.compare(APK_API,cj)
            r['api']=ac.summary(R)
            S=strcheck.check(A,C,N)
            r['strings']={k:v for k,v in S.items() if k not in ('details',)}
            r['string_mismatches']=[x for x in S['details'] if x['status']=='mismatch']
            r['mismatches']=R['mismatches']; r['absent_in_apk']=R['stripped']
            K=callcheck.check(A,C,N,strcheck); r['callcheck']={k:v for k,v in K.items() if k!='details'}; r['callcheck_inconsistent']=K['details']
        results.append(r)
        print(rev, key, vname, 'files',len(paths), 'ERR' if not dll else '', r.get('api',{}).get('mismatch_total'), r.get('strings',{}).get('mismatch'), r.get('callcheck',{}).get('inconsistent'), flush=True)
json.dump(results,open(W+'/results.json','w'),indent=1)
