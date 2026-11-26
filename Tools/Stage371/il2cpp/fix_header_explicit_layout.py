"""Convert Il2CppDumper il2cpp.h to a Ghidra-parsable header and fix explicit-layout (union-like) value types.

Il2CppDumper emits every field of a value type sequentially, so a struct whose fields overlap (e.g.
UnityEngine.Color32: int rgba @0 and byte r,g,b,a @0..3) becomes too large (Color32_Fields = 8 bytes instead of 4),
which shifts every later field of every class embedding it.  For each value type whose instance-field offsets in
dump.cs overlap, this keeps (in offset order) only fields that start at or after the end of the previous kept
field, using primitive sizes; it pads with uint8_t arrays to keep later offsets exact.
Usage: python3 -I fix_header_explicit_layout.py <dump.cs> <il2cpp.h> <out il2cpp_ghidra.h>
"""
import sys, re

dump, hdr, out = sys.argv[1:4]
PRIM = {'bool': 1, 'byte': 1, 'sbyte': 1, 'char': 2, 'short': 2, 'ushort': 2, 'int': 4, 'uint': 4, 'float': 4,
        'long': 8, 'ulong': 8, 'double': 8, 'IntPtr': 8, 'UIntPtr': 8}
CT = {'bool': 'bool', 'byte': 'uint8_t', 'sbyte': 'int8_t', 'char': 'uint16_t', 'short': 'int16_t',
      'ushort': 'uint16_t', 'int': 'int32_t', 'uint': 'uint32_t', 'float': 'float', 'long': 'int64_t',
      'ulong': 'uint64_t', 'double': 'double', 'IntPtr': 'intptr_t', 'UIntPtr': 'uintptr_t'}

lines = open(dump, encoding='utf-8').read().split('\n')
ns = ''
explicit = {}  # C name -> list of (offset, cstype, name)
i = 0
while i < len(lines):
    l = lines[i]
    if l.startswith('// Namespace: '):
        ns = l[14:].strip()
    m = re.match(r'^(?:public|internal|private|protected)?[\w ]*\bstruct (\S+)', l)
    if m and '// TypeDefIndex' in l and not l.startswith('\t'):
        name = m.group(1)
        fields = []
        j = i + 1
        while j < len(lines) and not lines[j].startswith('}'):
            s = lines[j].strip()
            if s.startswith('// Properties') or s.startswith('// Methods'):
                break
            fm = re.match(r'^(?:public|private|internal|protected)[\w ]*? (\S+) (\S+); // 0x([0-9A-F]+)$', s)
            if fm and ' static ' not in ' ' + s and ' const ' not in ' ' + s:
                fields.append((int(fm.group(3), 16), fm.group(1), fm.group(2)))
            j += 1
        offs = [f[0] for f in fields]
        if any(offs[k] <= offs[k - 1] for k in range(1, len(offs))) and all(f[1] in PRIM for f in fields):
            full = (ns + '.' + name) if ns else name
            cname = re.sub(r'[^0-9A-Za-z_]', '_', full)
            explicit[cname] = fields
        i = j
    i += 1

h = open(hdr, encoding='utf-8').read()
fixed = []
for cname, fields in explicit.items():
    pat = re.compile(r'struct ' + re.escape(cname) + r'_Fields \{\n(.*?)\n\};', re.S)
    m = pat.search(h)
    if not m:
        continue
    kept, end, pad = [], 0, 0
    for off, t, n in sorted(fields, key=lambda f: f[0]):
        if off < end:
            continue
        if off > end:
            kept.append('\tuint8_t _pad%d[%d];' % (pad, off - end)); pad += 1
        kept.append('\t%s %s;' % (CT[t], re.sub(r'[^0-9A-Za-z_]', '_', n)))
        end = off + PRIM[t]
    h = h[:m.start()] + 'struct ' + cname + '_Fields {\n' + '\n'.join(kept) + '\n};' + h[m.end():]
    fixed.append(cname)

pre = ("typedef unsigned char uint8_t;\ntypedef unsigned short uint16_t;\ntypedef unsigned int uint32_t;\n"
       "typedef unsigned long long uint64_t;\ntypedef signed char int8_t;\ntypedef short int16_t;\ntypedef int int32_t;\n"
       "typedef long long int64_t;\ntypedef long long intptr_t;\ntypedef unsigned long long uintptr_t;\n"
       "typedef unsigned long long size_t;\ntypedef _Bool bool;\n")
h = re.sub(r": (\w+) {", r"{\n \1 super;", h)
open(out, 'w', encoding='utf-8').write(pre + h)
print('explicit-layout structs fixed:', len(fixed))
print(' '.join(sorted(fixed)[:80]))
