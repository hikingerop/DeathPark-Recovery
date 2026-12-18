# Extract UIEffect-related Shader objects (name, properties, keywords, passes) from the APK's serialized files.
import UnityPy, os, json, sys, glob, re
D='/home/user/park/apk/apkdata/assets/bin/Data'
OUT='/home/user/park/tools/libcheck/work/shaders/apk_uieffect_shaders.json'
tmp='/home/user/park/tools/libcheck/work/shaders/joined'
os.makedirs(tmp,exist_ok=True)
# join split files
for base in ['sharedassets0.assets']:
    parts=sorted(glob.glob(f'{D}/{base}.split*'),key=lambda p:int(p.rsplit('split',1)[1]))
    with open(f'{tmp}/{base}','wb') as o:
        for p in parts: o.write(open(p,'rb').read())
for f in ['globalgamemanagers','globalgamemanagers.assets']:
    os.system(f'cp "{D}/{f}" "{tmp}/"')
env=UnityPy.load(tmp)
res=[]
for o in env.objects:
    if o.type.name!='Shader': continue
    try: tt=o.read_typetree()
    except Exception as e: continue
    pf=tt.get('m_ParsedForm',{})
    name=pf.get('m_Name','')
    if 'Effect' not in name and 'UI/' not in name: continue
    props=[{'name':p['m_Name'],'desc':p['m_Description'],'type':p['m_Type'],'flags':p['m_Flags'],'default':p['m_DefValue[0]'] if 'm_DefValue[0]' in p else [p.get('m_DefValue[%d]'%i) for i in range(4)],'tex':p.get('m_DefTexture',{})} for p in pf.get('m_PropInfo',{}).get('m_Props',[])]
    kw=pf.get('m_KeywordNames',[])
    subs=[]
    for s in pf.get('m_SubShaders',[]):
        ps=[]
        for p in s['m_Passes']:
            ps.append({'name':p.get('m_Name'),'tags':p.get('m_Tags',{}).get('tags'),'state_name':p.get('m_State',{}).get('m_Name'),
                       'progs':{k:len(p[k].get('m_SubPrograms',[]) if isinstance(p.get(k),dict) else []) for k in ('progVertex','progFragment')},
                       'vertex_keywords':sorted({kk for sp in p.get('progVertex',{}).get('m_SubPrograms',[]) for kk in []})})
        subs.append({'passes':ps,'tags':s.get('m_Tags',{}).get('tags'),'lod':s.get('m_LOD')})
    res.append({'file':o.assets_file.name,'path_id':o.path_id,'name':name,'props':props,'keywords':kw,'subshaders':subs,
                'dependencies':[], 'fallback':pf.get('m_FallbackName'),'custom_editor':pf.get('m_CustomEditorName'),
                'keys':sorted(tt.keys())})
json.dump(res,open(OUT,'w'),indent=1,default=str)
for r in res: print(r['file'],r['name'],len(r['props']),r['keywords'][:20])
