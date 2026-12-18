"""Compare a candidate assembly model (compiled from source, dumped by ApiDump) against the APK model
(Il2CppDumper DummyDll dumped by ApiDump). Produces a structured diff."""
import json, re, collections
SKIP_TYPES=re.compile(r'^(<PrivateImplementationDetails>|<Module>|UnitySourceGeneratedAssemblyMonoScriptTypes_v1)(/|$)|^\$')
DUMMY_ATTR_NS='Il2CppDummyDll.'
def load(path):
    j=json.load(open(path))
    types={}
    for t in j['types']:
        if SKIP_TYPES.search(t['name']): continue
        types[t['name']]=t
    return j, types
def attrs_norm(lst):
    out=[]
    for a in lst:
        if a['type'].startswith(DUMMY_ATTR_NS): continue
        out.append(json.dumps({k:a[k] for k in ('type','args','named','error') if k in a},sort_keys=True))
    return sorted(out)
def dummy_attr(lst,name):
    for a in lst:
        if a['type']==DUMMY_ATTR_NS+name: return a.get('named',{})
    return None
def ms_diff(a,b):
    ca,cb=collections.Counter(a),collections.Counter(b)
    return sorted((ca-cb).elements()), sorted((cb-ca).elements())
# attributes UnityLinker is known to remove or that il2cpp metadata does not keep (filled in from evidence)
LINKER_REMOVABLE_ATTRS=set()
def compare(apk_path, cand_path, type_filter=None):
    _,A=load(apk_path); _,C=load(cand_path)
    if type_filter:
        A={k:v for k,v in A.items() if type_filter(k)}; C={k:v for k,v in C.items() if type_filter(k)}
    R={'types_apk':len(A),'types_cand':len(C),'types_matched':0,'apk_only_types':sorted(set(A)-set(C)),
       'cand_only_types':sorted(set(C)-set(A)),'mismatches':[],'stripped':[],'counts':collections.Counter()}
    mm=R['mismatches']; st=R['stripped']; cnt=R['counts']
    def M(kind,where,apk=None,cand=None):
        mm.append({'kind':kind,'where':where,'apk':apk,'cand':cand})
    for tn in sorted(set(A)&set(C)):
        a,c=A[tn],C[tn]; R['types_matched']+=1
        for k in ('kind','base','attrs'):
            if a[k]!=c[k]: M('type.'+k,tn,a[k],c[k])
        if sorted(a['interfaces'])!=sorted(c['interfaces']):
            ao,co=ms_diff(a['interfaces'],c['interfaces'])
            if ao: M('type.interfaces',tn,ao,co)
            else: st.append({'kind':'interface_removed','where':tn,'cand':co})
        if json.dumps(a['generic_params'])!=json.dumps(c['generic_params']): M('type.generic_params',tn,a['generic_params'],c['generic_params'])
        ao,co=ms_diff(attrs_norm(a['custom_attrs']),attrs_norm(c['custom_attrs']))
        if ao or co: M('type.custom_attrs',tn,ao,co)
        # fields
        cf={f['name']:f for f in c['fields']}; af={f['name']:f for f in a['fields']}
        cnt['fields_apk']+=len(af); cnt['fields_cand']+=len(cf)
        for f in a['fields']:
            g=cf.get(f['name'])
            where=tn+'::'+f['name']
            if not g: M('field.apk_only',where,f['type'],None); continue
            ok=True
            for k in ('type','attrs','static','const'):
                if f.get(k)!=g.get(k): M('field.'+k,where,f.get(k),g.get(k)); ok=False
            ao,co=ms_diff(attrs_norm(f['custom_attrs']),attrs_norm(g['custom_attrs']))
            if ao or co: M('field.custom_attrs',where,ao,co); ok=False
            if ok: cnt['fields_matched']+=1
        for n in cf:
            if n not in af: st.append({'kind':'field_absent_in_apk','where':tn+'::'+n,'cand':cf[n]['type'],'cand_attrs':cf[n]['attrs']})
        order_a=[f['name'] for f in a['fields'] if f['name'] in cf]
        order_c=[f['name'] for f in c['fields'] if f['name'] in af]
        if order_a!=order_c: M('field.order',tn,order_a,order_c)
        # methods
        cm={m['sig']:m for m in c['methods']}; am={m['sig']:m for m in a['methods']}
        cnt['methods_apk']+=len(am); cnt['methods_cand']+=len(cm)
        for s,m in am.items():
            where=tn+'::'+s
            g=cm.get(s)
            if not g: M('method.apk_only',where); continue
            ok=True
            for k in ('attrs','impl_attrs'):
                if m[k]!=g[k]: M('method.'+k,where,m[k],g[k]); ok=False
            if json.dumps(m['generic_params'])!=json.dumps(g['generic_params']): M('method.generic_params',where,m['generic_params'],g['generic_params']); ok=False
            for pa,pc in zip(m['params'],g['params']):
                for k in ('name','attrs','default'):
                    if pa[k]!=pc[k]: M('param.'+k,where+' '+pc['name'],pa[k],pc[k]); ok=False
                ao,co=ms_diff(attrs_norm(pa['custom_attrs']),attrs_norm(pc['custom_attrs']))
                if ao or co: M('param.custom_attrs',where+' '+pc['name'],ao,co); ok=False
            ao,co=ms_diff(attrs_norm(m['custom_attrs']),attrs_norm(g['custom_attrs']))
            if ao or co: M('method.custom_attrs',where,ao,co); ok=False
            ao,co=ms_diff(attrs_norm(m['ret_custom_attrs']),attrs_norm(g['ret_custom_attrs']))
            if ao or co: M('method.ret_custom_attrs',where,ao,co); ok=False
            # explicit overrides (MethodImpl) are not represented in Il2CppDumper output -> not compared
            if ok: cnt['methods_matched']+=1
        for s in cm:
            if s not in am: st.append({'kind':'method_absent_in_apk','where':tn+'::'+s})
        # properties / events
        cp={(p['name'],tuple(p['params'])):p for p in c['properties']}; ap={(p['name'],tuple(p['params'])):p for p in a['properties']}
        cnt['props_apk']+=len(ap); cnt['props_cand']+=len(cp)
        for k,p in ap.items():
            where=tn+'::'+k[0]
            g=cp.get(k)
            if not g: M('property.apk_only',where); continue
            ok=True
            for kk in ('type','attrs'):
                if p[kk]!=g[kk]: M('property.'+kk,where,p[kk],g[kk]); ok=False
            for kk in ('get','set'):
                if p[kk]!=g[kk]:
                    if p[kk] is None: st.append({'kind':'property_accessor_absent_in_apk','where':where+'.'+kk})
                    else: M('property.'+kk,where,p[kk],g[kk]); ok=False
            ao,co=ms_diff(attrs_norm(p['custom_attrs']),attrs_norm(g['custom_attrs']))
            if ao or co: M('property.custom_attrs',where,ao,co); ok=False
            if ok: cnt['props_matched']+=1
        for k in cp:
            if k not in ap: st.append({'kind':'property_absent_in_apk','where':tn+'::'+k[0]})
        ce={e['name']:e for e in c['events']}; ae={e['name']:e for e in a['events']}
        cnt['events_apk']+=len(ae); cnt['events_cand']+=len(ce)
        for n,e in ae.items():
            g=ce.get(n)
            if not g: M('event.apk_only',tn+'::'+n); continue
            ok=True
            for kk in ('type','add','remove'):
                if e[kk]!=g[kk]: M('event.'+kk,tn+'::'+n,e[kk],g[kk]); ok=False
            ao,co=ms_diff(attrs_norm(e['custom_attrs']),attrs_norm(g['custom_attrs']))
            if ao or co: M('event.custom_attrs',tn+'::'+n,ao,co); ok=False
            if ok: cnt['events_matched']+=1
        for n in ce:
            if n not in ae: st.append({'kind':'event_absent_in_apk','where':tn+'::'+n})
    for tn in R['apk_only_types']: M('type.apk_only',tn)
    for tn in R['cand_only_types']: st.append({'kind':'type_absent_in_apk','where':tn})
    R['counts']=dict(cnt)
    return R, A, C
def summary(R):
    k=collections.Counter(m['kind'] for m in R['mismatches'])
    s=collections.Counter(x['kind'] for x in R['stripped'])
    return {'types_apk':R['types_apk'],'types_cand':R['types_cand'],'types_matched':R['types_matched'],**R['counts'],
            'mismatch_total':len(R['mismatches']),'mismatch_kinds':dict(k),'absent_in_apk':dict(s)}
