"""Per-method direct-callee check (IL-derived property vs native code).
Every *named* direct call target (ARM64 BL) found in the APK's native code of a method must be explained by the
candidate's IL for that method: either it is a call/newobj/ldftn target of the method itself, or (because IL2CPP/clang
inline small callees) a direct callee of one of those targets (taken from the candidate IL for candidate methods, or from
the APK native code for engine/BCL methods). Unnamed targets (IL2CPP runtime helpers) are ignored."""
import json, re, collections
_SM=None; _BYADDR=None
def _load():
    global _SM,_BYADDR
    if _SM is None:
        s=json.load(open('/home/user/park/tools/libcheck/dump/script.json'))
        _SM=collections.defaultdict(list); _BYADDR=collections.defaultdict(list)
        for x in s['ScriptMethod']:
            k=norm_native(x['Name'])
            _SM[k].append(x['Address']); _BYADDR[x['Address']].append(k)
    return _SM,_BYADDR
def strip_generics(s):
    prev=None
    while prev!=s:
        prev=s; s=re.sub(r'<[^<>]*>','',s)
    return s
def norm_native(name):
    t,_,m=name.partition('$$')
    return re.sub(r'`\d+','',strip_generics(t)).replace('/','.')+'$$'+strip_generics(m)
def il_key(call):
    body=call.split(' ',1)[1]
    decl,rest=body.split('::',1)
    name=rest.split('(',1)[0]
    name=re.sub(r'`\d+$','',name)
    return re.sub(r'`\d+','',strip_generics(decl)).replace('/','.')+'$$'+strip_generics(name)
# IL constructs that IL2CPP lowers to a differently named runtime method
RUNTIME_MAP={'System.String$$.ctor':'System.String$$CreateString'}
# Bodies of generic BCL/engine methods whose specialized instantiations IL2CPP inlines but which have no named native
# function of their own in the dump (so their callees cannot be read from the APK). Taken from the BCL / UnityEngine sources:
#   List<T>.Clear()          -> Array.Clear(_items, 0, _size)
#   ObjectPool<T>.Release(x) -> if (m_CollectionCheck && CountInactive > 0) ...
INLINE_EXPANSIONS={'System.Collections.Generic.List$$Clear':{'System.Array$$Clear'},
                   'UnityEngine.Pool.ObjectPool$$Release':{'UnityEngine.Pool.ObjectPool$$get_CountInactive'}}
def check(A, C, native, strcheck):
    SM,BY=_load()
    cand=collections.defaultdict(list)
    for tn,t in C.items():
        for m in t['methods']:
            cand[re.sub(r'`\d+','',strip_generics(tn)).replace('/','.')+'$$'+re.sub(r'`\d+$','',m['name'])].append(m)
    ncache={}
    def ncallees(addr):
        if addr not in ncache:
            r=native.analyze(addr)
            ncache[addr]=set(k for c in (r['callees'] if r else []) for k in BY.get(c,[]))
        return ncache[addr]
    def il_keys(m):
        keys={il_key(c) for c in m.get('calls',[])}
        # 'constrained. T' + 'callvirt I::M' is devirtualized by IL2CPP into a direct call to T::M
        cons=[re.sub(r'`\d+','',strip_generics(t.split(' ',1)[1])).replace('/','.') for t in m.get('types',[]) if t.startswith('constrained.')]
        if cons:
            names={k.split('$$',1)[1] for k in keys}
            keys|={c+'$$'+n for c in cons for n in names}
        return keys
    def explain(m, depth):
        keys=il_keys(m); out=set(keys)
        if depth<=0: return out
        for k in keys:
            for cm in cand.get(k,[]): out|=explain(cm,depth-1)
            for a in SM.get(k,[]): out|=ncallees(a)
        return out
    res={'methods_checked':0,'consistent':0,'inconsistent':0,'details':[],'il_callees_seen_in_native':0,'il_callees_total':0}
    for tn in sorted(set(A)&set(C)):
        cm={m['sig']:m for m in C[tn]['methods']}
        for m in A[tn]['methods']:
            g=cm.get(m['sig'])
            if not g: continue
            rva=strcheck.rva_of(m)
            if not rva: continue
            info=native.analyze(rva)
            if info is None: continue
            res['methods_checked']+=1
            named=set(k for c in info['callees'] for k in BY.get(c,[]))
            # a BL may hit an ICF-folded address carrying several names: count it as explained if any name is
            per_target=[set(BY.get(c,[])) for c in info['callees'] if BY.get(c)]
            exp=explain(g,3)
            exp|={RUNTIME_MAP[k] for k in exp if k in RUNTIME_MAP}
            exp|={x for k in list(exp) for x in INLINE_EXPANSIONS.get(k,())}
            exp_types={k.split('$$',1)[0] for k in exp}
            exp_names={k.split('$$',1)[1] for k in exp}
            def ok(t):
                if t & exp: return True
                for k in t:
                    ty,nm=k.split('$$',1)
                    # explicit interface implementation compiled under its qualified name (e.g. PooledObject$$System.IDisposable.Dispose)
                    if ty in exp_types and any(nm.endswith('.'+n) for n in exp_names): return True
                    # constrained call on an enum/value type that does not override the method -> System.Enum/ValueType/Object
                    if ty in ('System.Enum','System.ValueType','System.Object') and nm in exp_names and any(c.startswith('constrained.') for c in g.get('types',[])): return True
                return False
            bad=[sorted(t) for t in per_target if not ok(t)]
            ik=il_keys(g); res['il_callees_total']+=len(ik); res['il_callees_seen_in_native']+=len(ik & named)
            if bad:
                res['inconsistent']+=1
                res['details'].append({'method':tn+'::'+m['sig'],'native_callees_not_in_candidate_IL':bad,'rva':hex(rva)})
            else: res['consistent']+=1
    return res
