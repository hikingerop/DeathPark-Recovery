# Export the exact API of every Lean.* type (Lean.Localization + Lean.Common) as found in the APK metadata,
# enriched with per-method native facts (code size, string literals, metadata usages, named direct callees).
import sys, json, collections, re
sys.path.insert(0,'/home/user/park/tools/libcheck/scripts')
import native, strcheck, callcheck
N=native.get(); SM,BY=callcheck._load()
J=json.load(open('/home/user/park/tools/libcheck/work/lean/apk_lean.json'))
MS=json.load(open('/home/user/park/reports/libraries/apk_monoscript_files.json'))['Assembly-CSharp.dll']['files']
def clean_attrs(lst):
    return [{k:a[k] for k in ('type','args','named') if k in a} for a in lst if not a['type'].startswith('Il2CppDummyDll.')]
def dummy(lst,name):
    for a in lst:
        if a['type']=='Il2CppDummyDll.'+name: return a.get('named',{})
    return None
types=[]
all_strings=collections.OrderedDict()
for t in J['types']:
    tt={'full_name':t['name'],'namespace':t['name'].split('/')[0].rsplit('.',1)[0],'kind':t['kind'],'type_attributes':t['attrs'],
        'base_type':t['base'],'interfaces':t['interfaces'],'generic_parameters':t['generic_params'],'custom_attributes':clean_attrs(t['custom_attrs']),
        'nested_types':t['nested'],'metadata_token':(dummy(t['custom_attrs'],'TokenAttribute') or {}).get('Token')}
    tt['fields']=[]
    for f in t['fields']:
        fd={'name':f['name'],'type':f['type'],'attributes':f['attrs'],'static':f['static'],'custom_attributes':clean_attrs(f['custom_attrs'])}
        if 'const' in f: fd['constant']=f['const']
        off=dummy(f['custom_attrs'],'FieldOffsetAttribute')
        if off: fd['offset']=off.get('Offset')
        tok=dummy(f['custom_attrs'],'TokenAttribute')
        if tok: fd['metadata_token']=tok.get('Token')
        tt['fields'].append(fd)
    tt['methods']=[]
    for m in t['methods']:
        md={'name':m['name'],'signature':m['sig'],'attributes':m['attrs'],'impl_attributes':m['impl_attrs'],'generic_parameters':m['generic_params'],
            'parameters':[{'name':p['name'],'type':p['type'],'attributes':p['attrs'],'default':p['default'],'custom_attributes':clean_attrs(p['custom_attrs'])} for p in m['params']],
            'return_custom_attributes':clean_attrs(m['ret_custom_attrs']),'custom_attributes':clean_attrs(m['custom_attrs'])}
        tok=dummy(m['custom_attrs'],'TokenAttribute')
        if tok: md['metadata_token']=tok.get('Token')
        rva=strcheck.rva_of(m)
        if rva:
            info=N.analyze(rva)
            md['native']={'rva':hex(rva),'code_size':info['size'] if info else None,
                          'string_literals':info['strings'] if info else None,
                          'metadata_usages':(info['meta']+info['methodrefs']) if info else None,
                          'direct_callees':sorted({k for c in (info['callees'] if info else []) for k in BY.get(c,[])})}
            for s in (info['strings'] if info else []): all_strings.setdefault(s,[]).append(t['name']+'::'+m['sig'])
        else: md['native']=None
        tt['methods'].append(md)
    tt['properties']=[{'name':p['name'],'type':p['type'],'index_parameters':p['params'],'getter':p['get'],'setter':p['set'],'custom_attributes':clean_attrs(p['custom_attrs'])} for p in t['properties']]
    tt['events']=[{'name':e['name'],'type':e['type'],'add':e['add'],'remove':e['remove']} for e in t['events']]
    if t['kind']=='enum':
        tt['enum_values']={f['name']:f.get('const') for f in t['fields'] if f['static']}
    types.append(tt)
files=[{'path':f['path'],'types':f['types']} for f in MS if f['path'].startswith('\\Assets\\Lean\\')]
out={'source':'APK com.eg.deathpark: global-metadata.dat v31 + libil2cpp.so (arm64), Il2CppDumper 6.7.46 DummyDll + own ARM64 analysis',
     'assembly':'Assembly-CSharp','namespaces':sorted({t['namespace'] for t in types}),
     'type_count':len(types),'field_count':sum(len(t['fields']) for t in types),'method_count':sum(len(t['methods']) for t in types),
     'property_count':sum(len(t['properties']) for t in types),
     'original_source_files':files,'types':types,'string_literals':[{'value':k,'used_by':v} for k,v in all_strings.items()]}
json.dump(out,open('/home/user/park/reports/libraries/LeanLocalization_API.json','w'),indent=1,ensure_ascii=False)
print(out['type_count'],out['field_count'],out['method_count'],out['property_count'],len(all_strings))
for k in all_strings: print(repr(k))
