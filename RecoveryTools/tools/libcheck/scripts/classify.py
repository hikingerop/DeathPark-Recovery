import json, re, collections, os, subprocess
D='/home/user/park/tools/libcheck/dump'
txt=open(D+'/dump.cs',encoding='utf-8').read()
imgs=[(m.group(2),int(m.group(3))) for m in re.finditer(r'^// Image (\d+): (\S+) - (\d+)$',txt,re.M)]
imgs.sort(key=lambda x:x[1])
counts={}
for i,(n,s) in enumerate(imgs):
    e=imgs[i+1][1] if i+1<len(imgs) else 11440
    counts[n]=e-s
SA=json.load(open('/home/user/park/apk/apkdata/assets/bin/Data/ScriptingAssemblies.json'))['names']
mb=json.load(open('/home/user/park/reports/libraries/apk_monobehaviour_usage.json'))['usage']
use=collections.defaultdict(int)
for r in mb: use[r['assembly']+'.dll']+=r['total']
rio=json.load(open('/home/user/park/apk/apkdata/assets/bin/Data/RuntimeInitializeOnLoads.json'))['root']
rioa=collections.Counter(x['assemblyName']+'.dll' for x in rio)
ms=json.load(open('/home/user/park/reports/libraries/apk_monoscript_files.json'))
pc={}
for a,v in ms.items():
    for f in v.get('files',[]):
        m=re.search(r'PackageCache\\([^\\]+)\\',f['path'])
        if m: pc[a]=m.group(1); break
        m=re.match(r'\\Assets\\([^\\]+\\[^\\]+)',f['path'])
        if m and a!='Assembly-CSharp.dll': pc.setdefault(a,'Assets\\'+m.group(1))
# Assembly-CSharp references to other assemblies (Cecil assembly refs of the DummyDll are derived from signatures)
p=subprocess.run(['/opt/unity/6000.0.66f2/Editor/Data/NetCoreRuntime/dotnet','apidump/ApiDump.dll',D+'/DummyDll/Assembly-CSharp.dll','/tmp/x.json','--ns','__none__'],capture_output=True,text=True)
refs=json.load(open('/tmp/x.json'))['references']; os.remove('/tmp/x.json')
rows=[]
for a in SA:
    if a.startswith('UnityEngine.') and a!='UnityEngine.UI.dll': continue
    rows.append({'assembly':a,'types_in_metadata':counts.get(a,0),'monobehaviour_instances':use.get(a,0),
                 'runtime_initialize_on_load':rioa.get(a,0),'source':pc.get(a),'referenced_by_Assembly-CSharp_signatures':a[:-4] in refs})
json.dump({'assembly_csharp_references':refs,'rows':rows},open('/home/user/park/reports/libraries/assembly_classification_data.json','w'),indent=1)
for r in rows: print(r)
print(refs)
