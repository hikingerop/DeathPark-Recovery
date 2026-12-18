# Count MonoBehaviour instances per script class (assembly/namespace/class) across ALL serialized files of the APK
# (scenes, sharedassets, globalgamemanagers.assets, resources). Splits are joined into a scratch dir first.
import os, glob, json, collections, UnityPy, re
D='/home/user/park/apk/apkdata/assets/bin/Data'
J='/home/user/park/tools/libcheck/work/data'
OUT='/home/user/park/reports/libraries/apk_monobehaviour_usage.json'
os.makedirs(J,exist_ok=True)
groups=collections.defaultdict(list)
for f in os.listdir(D):
    p=os.path.join(D,f)
    if os.path.isdir(p): continue
    m=re.match(r'(.*)\.split(\d+)$',f)
    if m: groups[m.group(1)].append((int(m.group(2)),p))
    else: groups[f].append((0,p))
for name,parts in groups.items():
    dst=os.path.join(J,name)
    if not os.path.exists(dst):
        with open(dst,'wb') as o:
            for _,p in sorted(parts): o.write(open(p,'rb').read())
for f in os.listdir(D+'/Resources'):
    dst=os.path.join(J,f)
    if not os.path.exists(dst): os.system(f'cp "{D}/Resources/{f}" "{dst}"')
env=UnityPy.load(J)
scripts={}
for o in env.objects:
    if o.type.name=='MonoScript':
        try: tt=o.read_typetree()
        except Exception: continue
        scripts[(o.assets_file.name,o.path_id)]=(tt.get('m_AssemblyName'),tt.get('m_Namespace'),tt.get('m_ClassName'))
usage=collections.defaultdict(lambda: collections.Counter())
unresolved=collections.Counter()
for o in env.objects:
    if o.type.name!='MonoBehaviour': continue
    try:
        mb=o.read(check_read=False)
        sp=mb.m_Script
        fid,pid=sp.m_FileID,sp.m_PathID
        af=o.assets_file
        if fid==0: fname=af.name
        else: fname=os.path.basename(af.externals[fid-1].path)
        key=(fname,pid)
        s=scripts.get(key)
        if s is None: unresolved[key]+=1; continue
        usage[s][af.name]+=1
    except Exception as e:
        unresolved[('ERR',type(e).__name__)]+=1
res=[{'assembly':a,'namespace':n,'class':c,'total':sum(v.values()),'files':dict(v)} for (a,n,c),v in sorted(usage.items(),key=lambda x:(x[0][0] or '',x[0][1] or '',x[0][2] or ''))]
json.dump({'scripts_known':len(scripts),'usage':res,'unresolved':{str(k):v for k,v in unresolved.items()}},open(OUT,'w'),indent=1)
byasm=collections.Counter()
for r in res: byasm[r['assembly']]+=r['total']
print(json.dumps(byasm.most_common(),indent=0)); print('unresolved',sum(unresolved.values()), list(unresolved.items())[:5])
