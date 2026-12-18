"""Per-method string-literal check: native string-literal references (from ARM64 code of the APK) vs IL ldstr of candidate.
Native code may contain extra literals from callees inlined by IL2CPP/clang; an extra literal is accepted only if a
method that this method calls in IL (directly, or through one more level of calls) references that literal."""
import collections, json, re
_SM=None
def script_methods():
    global _SM
    if _SM is None:
        s=json.load(open('/home/user/park/tools/libcheck/dump/script.json'))
        _SM=collections.defaultdict(list)
        for x in s['ScriptMethod']: _SM[x['Name']].append(x['Address'])
    return _SM
def rva_of(m):
    for a in m['custom_attrs']:
        if a['type']=='Il2CppDummyDll.AddressAttribute':
            v=a.get('named',{}).get('RVA')
            if v: return int(v,16)
    return None
def _callkey(call):
    # "call Decl::Name(args):ret<gen>" -> ("Decl","Name")
    body=call.split(' ',1)[1]
    decl,rest=body.split('::',1)
    name=rest.split('(',1)[0]
    name=re.sub(r'`\d+$','',name)
    decl=re.sub(r'<.*>$','',decl) if not decl.startswith('<') else decl
    decl=re.sub(r'<[^<>]*(<[^<>]*>[^<>]*)*>','',decl)
    return decl.replace('/','.'), name, body.split('<')[0] if False else body
def check(A, C, native):
    SM=script_methods()
    cand_methods={}
    for tn,t in C.items():
        for m in t['methods']: cand_methods[tn+'::'+m['sig']]=m
    by_declname=collections.defaultdict(list)
    for k,m in cand_methods.items():
        tn,sig=k.split('::',1); by_declname[(tn.replace('/','.'),m['name'])].append(m)
    native_cache={}
    def nstr(addr):
        if addr not in native_cache:
            r=native.analyze(addr); native_cache[addr]=set(r['strings']) if r else set()
        return native_cache[addr]
    def callee_strings(m, depth):
        out=set()
        for c in m.get('calls',[]):
            decl,name,_=_callkey(c)
            for a in SM.get(decl+'$$'+name,[]): out|=nstr(a)
            for cm in by_declname.get((decl,name),[]):
                out|=set(cm.get('strings',[]))
                if depth>1: out|=callee_strings(cm,depth-1)
        return out
    res={'methods_checked':0,'equal':0,'native_extra_explained_by_inlining':0,'mismatch':0,'no_code':0,'details':[]}
    union_native=set(); union_il=set()
    for tn in sorted(set(A)&set(C)):
        cm={m['sig']:m for m in C[tn]['methods']}
        for m in A[tn]['methods']:
            g=cm.get(m['sig'])
            if not g: continue
            rva=rva_of(m)
            info=native.analyze(rva) if rva else None
            if info is None:
                res['no_code']+=1; continue
            res['methods_checked']+=1
            ns=set(info['strings']); il=set(g.get('strings',[]))
            union_native|=ns; union_il|=il
            if ns==il: res['equal']+=1; continue
            extra=ns-il; missing=il-ns
            if not missing and extra<=callee_strings(g,2):
                res['native_extra_explained_by_inlining']+=1
                res['details'].append({'method':tn+'::'+m['sig'],'status':'inlined_extra','extra':sorted(extra)})
                continue
            res['mismatch']+=1
            res['details'].append({'method':tn+'::'+m['sig'],'status':'mismatch','native_only':sorted(extra),'il_only':sorted(missing),'rva':hex(rva)})
    res['union_native']=len(union_native); res['union_il_of_present_methods']=len(union_il)
    res['union_native_minus_il']=sorted(union_native-union_il); res['union_il_minus_native']=sorted(union_il-union_native)
    return res
