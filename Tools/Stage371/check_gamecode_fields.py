#!/usr/bin/env python3
"""Stage37.1 field-layout check for the recovered game code (Assets/ParkProject/GameCode).

Two checks per recovered class:
  1. C# vs IL2CPP metadata: the complete instance+static field list of the C# class (declared fields, auto-property
     backing fields, field-like event fields) must equal the metadata field list from Il2CppDumper's dump.cs:
     same names, types, order, access, static-ness.
  2. C# vs APK scene data: the Unity-serialized subset of the C# fields (instance, non-readonly, public or
     [SerializeField], serializable type) must equal, in order, the type-tree fields present in every row of
     Assets/ParkProject/Recovery371/Scripts/MonoBehaviours_XX.json for that class, and each JSON value must be
     compatible with the C# field type (PPtr for UnityEngine.Object references, number for int/float/enum,
     bool, string, list for arrays/List<T>).
Usage: python3 -I check_gamecode_fields.py <GameCode dir> <dump.cs> <Scripts dir with MonoBehaviours_XX.json> <out.json>
Exit code 0 = all checks pass.
"""
import sys, os, re, json, glob

code_dir, dump_cs, scripts_dir, out_path = sys.argv[1:5]

# ---------------------------------------------------------------- C# parsing (the formatting used in GameCode)
ACCESS = ('public', 'private', 'protected', 'internal')


def parse_cs(path):
    """Return {(namespace, class): [field dicts]} for classes declared in a C# file."""
    src = open(path, encoding='utf-8').read()
    src = re.sub(r'//[^\n]*', '', src)
    src = re.sub(r'=>\s*\{\s*\}', '=> EMPTY_LAMBDA', src)  # field initialiser lambdas such as "= () => { };"
    out = {}
    ns = ''
    m = re.search(r'namespace\s+([\w.]+)', src)
    if m:
        ns = m.group(1)
    for cm in re.finditer(r'(?:public|internal)\s+(?:abstract\s+|static\s+|sealed\s+)*class\s+(\w+)(?:<[^>]*>)?[^{]*\{', src):
        name = cm.group(1)
        # body: brace matching
        i = cm.end(); depth = 1; j = i
        while depth and j < len(src):
            if src[j] == '{': depth += 1
            elif src[j] == '}': depth -= 1
            j += 1
        body = src[i:j - 1]
        fields = []
        # walk top-level statements of the body (depth 0)
        depth = 0; buf = ''; k = 0
        stmts = []
        while k < len(body):
            ch = body[k]
            if ch == '{' and depth == 0 and re.search(r'=\s*new\b[^;]*$', buf):
                # collection/object initialiser of a field ("= new List<T> { ... };"): part of the statement
                d2 = 0; m2 = k
                while m2 < len(body):
                    if body[m2] == '{': d2 += 1
                    elif body[m2] == '}':
                        d2 -= 1
                        if d2 == 0: break
                    m2 += 1
                buf += body[k:m2 + 1]; k = m2 + 1
                continue
            if ch == '{':
                if depth == 0:
                    stmts.append(('block', buf.strip())); buf = ''
                depth += 1
            elif ch == '}':
                depth -= 1
                if depth == 0:
                    # a property initialiser "= value;" may follow an auto-property
                    rest = body[k + 1:]
                    mm = re.match(r'\s*=[^;{}]*;', rest)
                    if mm:
                        k += mm.end()
            elif depth == 0:
                buf += ch
                if ch == ';':
                    stmts.append(('stmt', buf.strip())); buf = ''
            k += 1
        for kind, text in stmts:
            text = re.sub(r'\s+', ' ', text).strip()
            attrs = re.findall(r'\[([A-Za-z]+)', text.split(']')[-2] if False else text)
            attrs = re.findall(r'\[(\w+)[^\]]*\]', text)
            decl = re.sub(r'^(\s*\[[^\]]*\]\s*)+', '', text).strip()
            if kind == 'stmt':
                if '(' in decl.split('=')[0]:
                    continue  # method declaration without body (abstract) or call
                mm = re.match(r'((?:(?:public|private|protected|internal|static|readonly|new|event)\s+)*)([\w.<>,\[\]? ]+?)\s+(\w+)\s*(=.*)?;$', decl, re.S)
                if not mm:
                    continue
                mods = mm.group(1).split()
                if 'abstract' in mods:
                    continue
                # the field generated for a field-like event is private (compiler-generated)
                acc = 'private' if 'event' in mods else next((a for a in mods if a in ACCESS), 'private')
                fields.append({'name': mm.group(3), 'type': mm.group(2).replace(' ', ''), 'access': acc,
                               'static': 'static' in mods, 'readonly': 'readonly' in mods, 'event': 'event' in mods,
                               'serializeField': 'SerializeField' in attrs, 'nonSerialized': 'NonSerialized' in attrs})
            else:
                # property: auto-property if its block (next statement) contains only get;/set;
                mm = re.match(r'((?:(?:public|private|protected|internal|static|override|virtual|abstract|new)\s+)*)([\w.<>,\[\]? ]+?)\s+(\w+)$', decl)
                if not mm or 'abstract' in mm.group(1).split():
                    continue
                fields.append({'property': True, 'name': mm.group(3), 'type': mm.group(2).replace(' ', ''),
                               'static': 'static' in mm.group(1).split(), 'pos': len(fields)})
        out[(ns, name)] = (fields, src)
    return out


def resolve_auto_props(path, classes):
    """Keep only auto-properties (bodies with bare get;/set;) and turn them into backing fields."""
    res = {}
    for key, (fields, src) in classes.items():
        final = []
        for f in fields:
            if f.get('property'):
                pat = re.compile(r'\b' + re.escape(f['name']) + r'\s*\{([^{}]*)\}', re.S)
                m = pat.search(src)
                if m and re.fullmatch(r'\s*(?:(?:private|protected|internal)\s+)?get\s*;\s*(?:(?:private|protected|internal)\s+)?set\s*;\s*|\s*get\s*;\s*', m.group(1)):
                    final.append({'name': '<%s>k__BackingField' % f['name'], 'type': f['type'], 'access': 'private',
                                  'static': f['static'], 'readonly': False, 'event': False, 'serializeField': False,
                                  'nonSerialized': False, 'backing': True})
            else:
                final.append(f)
        res[key] = final
    return res


cs_classes = {}
stub_classes = set()
for p in sorted(glob.glob(os.path.join(code_dir, '**', '*.cs'), recursive=True)):
    parsed = resolve_auto_props(p, parse_cs(p))
    for k, v in parsed.items():
        cs_classes[k] = v
        if os.sep + 'Stubs' + os.sep in p:
            stub_classes.add(k)

# ---------------------------------------------------------------- metadata fields from dump.cs
lines = open(dump_cs, encoding='utf-8').read().split('\n')
meta = {}
ns = ''
i = 0
while i < len(lines):
    l = lines[i]
    if l.startswith('// Namespace: '):
        ns = l[14:].strip()
    m = re.match(r'^(?:public|internal|private|protected)?[\w ]*\b(class|struct|enum) (\S+?)(?: :|$| //)', l)
    if m and '// TypeDefIndex' in l and not l.startswith('\t'):
        name = m.group(2)
        fl = []
        j = i + 1
        while j < len(lines) and not lines[j].startswith('}'):
            s = lines[j].strip()
            if s.startswith('// Properties') or s.startswith('// Methods'):
                break
            # generic types may contain spaces ("Dictionary<string, Action>")
            fm = re.match(r'^((?:(?:public|private|internal|protected|static|readonly|const|volatile)\s+)+)(.+?) (\S+); // 0x([0-9A-F]+)$', s)
            if fm:
                mods = fm.group(1).split()
                fl.append({'name': fm.group(3), 'type': fm.group(2).replace(' ', ''), 'access': mods[0], 'static': 'static' in mods,
                           'readonly': 'readonly' in mods, 'offset': fm.group(4)})
            j += 1
        if '.' not in name:  # skip nested compiler-generated types
            meta[(ns, re.sub(r'<.*>$', '', name))] = fl
        i = j
    i += 1

TYPE_ALIASES = {'Boolean': 'bool', 'Int32': 'int', 'Single': 'float', 'String': 'string'}


def norm(t):
    t = t.replace('System.', '').replace('UnityEngine.', '')
    t = re.sub(r'^([\w.]+)\?$', r'Nullable<\1>', t)  # C# "T?" = Nullable<T>
    for a, b in TYPE_ALIASES.items():
        t = re.sub(r'\b' + a + r'\b', b, t)
    return t


report = {'classes': {}, 'summary': {}}
ok_all = True

for key in sorted(cs_classes):
    if key in stub_classes:
        continue
    cs = cs_classes[key]
    mf = meta.get(key)
    entry = {'metadataCheck': None, 'sceneCheck': None}
    if mf is None:
        entry['metadataCheck'] = {'status': 'NO_METADATA_CLASS'}
        ok_all = False
    else:
        cs_list = [(f['name'], norm(f['type']), f['access'], f['static']) for f in cs]
        mt_list = [(f['name'], norm(f['type']), f['access'], f['static']) for f in mf if not f['name'] == 'value__']
        diffs = []
        for idx in range(max(len(cs_list), len(mt_list))):
            a = cs_list[idx] if idx < len(cs_list) else None
            b = mt_list[idx] if idx < len(mt_list) else None
            if a != b:
                diffs.append({'index': idx, 'csharp': a, 'metadata': b})
        entry['metadataCheck'] = {'status': 'PASS' if not diffs else 'FAIL', 'fields': len(mt_list), 'diffs': diffs}
        if diffs:
            ok_all = False
    report['classes']['.'.join(x for x in key if x)] = entry

# ---------------------------------------------------------------- scene data check
UNITY_OBJECT_TYPES = None


def serialized(fields, known_enums, known_serializable_classes, unity_objects):
    out = []
    for f in fields:
        if f['static'] or f.get('readonly') or f.get('event') or f.get('backing') or f.get('nonSerialized'):
            continue
        if f['access'] != 'public' and not f.get('serializeField'):
            continue
        if re.match(r'^(System\.)?(Action|Func|EventHandler|Delegate)(<.*>)?$', f['type']):
            continue  # delegate fields are never serialized by Unity
        out.append(f)
    return out


rows = {}
for p in sorted(glob.glob(os.path.join(scripts_dir, 'MonoBehaviours_*.json'))):
    if 'summary' in p:
        continue
    d = json.load(open(p, encoding='utf-8'))
    for r in d['monoBehaviours']:
        if r['assembly'] != 'Assembly-CSharp':
            continue
        rows.setdefault((r['namespace'], r['class']), []).append((d['sceneIndex'], r))

enum_names = set()
for p in sorted(glob.glob(os.path.join(code_dir, '**', '*.cs'), recursive=True)):
    for m in re.finditer(r'\benum\s+(\w+)', open(p, encoding='utf-8').read()):
        enum_names.add(m.group(1))
VALUE_STRUCTS = {'Vector3', 'Vector2', 'Quaternion', 'Color', 'Color32'}
PRIMS = {'bool', 'int', 'float', 'string', 'byte', 'double', 'long', 'short'}


def value_ok(t, v):
    t = norm(t)
    if t.endswith('[]') or t.startswith('List<'):
        inner = t[:-2] if t.endswith('[]') else t[5:-1]
        return isinstance(v, list) and all(value_ok(inner, x) for x in v)
    if t == 'bool':
        return isinstance(v, bool) or v in (0, 1)
    if t in ('int', 'byte', 'long', 'short') or t in enum_names:
        return isinstance(v, int) and not isinstance(v, bool)
    if t in ('float', 'double'):
        return isinstance(v, (int, float)) and not isinstance(v, bool)
    if t == 'string':
        return isinstance(v, str)
    if t in VALUE_STRUCTS:
        return isinstance(v, dict)
    # everything else used in GameCode fields is a UnityEngine.Object reference
    return isinstance(v, dict) and set(v) >= {'m_FileID', 'm_PathID'}


for key in sorted(cs_classes):
    if key in stub_classes:
        continue
    name = '.'.join(x for x in key if x)
    ser = serialized(cs_classes[key], None, None, None)
    # inherited serialized fields (base classes declared in GameCode)
    src_all = ''
    rlist = rows.get(key)
    if not rlist:
        continue
    # base class chain
    chain = []
    base_src = None
    for p in glob.glob(os.path.join(code_dir, '**', '*.cs'), recursive=True):
        t = open(p, encoding='utf-8').read()
        m = re.search(r'class\s+' + re.escape(key[1]) + r'\b[^:{]*:\s*(\w+)', t)
        if m:
            base_src = m.group(1)
    if base_src and ('', base_src) in cs_classes:
        ser = serialized(cs_classes[('', base_src)], None, None, None) + ser
    expected = [f['name'] for f in ser]
    problems = []
    for scene, r in rlist:
        keys = list(r['data'].keys())
        if keys != expected:
            problems.append({'scene': scene, 'pathId': r['pathId'], 'jsonFields': keys, 'csharpSerialized': expected})
            continue
        for f in ser:
            if not value_ok(f['type'], r['data'][f['name']]):
                problems.append({'scene': scene, 'pathId': r['pathId'], 'field': f['name'], 'type': f['type'],
                                 'value': r['data'][f['name']]})
    report['classes'][name]['sceneCheck'] = {'status': 'PASS' if not problems else 'FAIL', 'rows': len(rlist),
                                             'serializedFields': expected, 'problems': problems[:20]}
    if problems:
        ok_all = False

meta_pass = sum(1 for v in report['classes'].values() if v['metadataCheck'] and v['metadataCheck']['status'] == 'PASS')
scene_checked = [v for v in report['classes'].values() if v['sceneCheck']]
scene_pass = sum(1 for v in scene_checked if v['sceneCheck']['status'] == 'PASS')
rows_checked = sum(v['sceneCheck']['rows'] for v in scene_checked)
report['summary'] = {'classesChecked': len(report['classes']), 'metadataPass': meta_pass,
                     'sceneClassesChecked': len(scene_checked), 'scenePass': scene_pass,
                     'sceneRowsChecked': rows_checked, 'result': 'PASS' if ok_all else 'FAIL'}
json.dump(report, open(out_path, 'w', encoding='utf-8'), indent=1, ensure_ascii=False)
for n, v in report['classes'].items():
    mc = v['metadataCheck']['status'] if v['metadataCheck'] else '-'
    sc = ('%s (%d rows)' % (v['sceneCheck']['status'], v['sceneCheck']['rows'])) if v['sceneCheck'] else '-'
    print('%-36s metadata:%-6s scene:%s' % (n, mc, sc))
    if v['metadataCheck'] and v['metadataCheck'].get('diffs'):
        for dd in v['metadataCheck']['diffs'][:5]:
            print('      ', dd)
    if v['sceneCheck'] and v['sceneCheck']['problems']:
        for dd in v['sceneCheck']['problems'][:3]:
            print('      ', dd)
print(json.dumps(report['summary']))
sys.exit(0 if ok_all else 1)
