"""Infer the identity of IL2CPP TypeInfo slots whose initial values in libil2cpp.so are not readable
(the 6,390 slots 0x1ED4038..0x1EE07E0 hold scrambled values in the APK file, so Il2CppDumper cannot label them).

Evidence is taken only from the compiled code itself:
  C (object_new):  slot -> il2cpp_codegen_object_new(*slot) -> first following call to "<Type>$$.ctor"
                   on the new object  => slot is <Type>_TypeInfo
  A (.cctor):      inside "<Type>$$.cctor", a store into the static-field block of *slot  => <Type>
  G (accessor):    inside "<Type>$$get_*/set_*/.cctor", the static-field block of *slot is loaded => <Type>
                   (vote; a property getter may read another type's statics, so it is counted with C/A)
  D (class init, heuristic vote): "ldr wN,[*slot,#0xe4]" (cctor_finished check) followed, within 10
                   instructions, by the first call to a named method "<Type>$$<static method>"  => <Type>
The TypeInfo usage table is sorted by type index, so each inferred name is also reported with its position.
Output: JSON {slot_hex: {"name":..., "evidence": {rule: count}, "conflicts": {...}}}
Usage: python3 -I infer_scrambled_typeinfo.py <libil2cpp.so> <script.json> <out.json>
"""
import sys, json, struct, collections, capstone

SO, SCRIPT, OUT = sys.argv[1:4]
f = open(SO, 'rb').read()
LO, HI = 0x1ED4038, 0x1EE07E8


def v2o(v):
    if 0xC48410 <= v < 0x1D22A40: return v - 0x4000
    if 0x1D22A40 <= v < 0x1E7FBC0: return v - 0x8000
    if 0x1E7FBC0 <= v: return v - 0xC000
    return v


# GOT relocations (R_AARCH64_RELATIVE) to follow "adrp; ldr xR,[xR,#got]"
from elftools.elf.elffile import ELFFile
rel = {}
e = ELFFile(open(SO, 'rb'))
for s in e.iter_sections():
    if s.name == '.rela.dyn':
        for r in s.iter_relocations():
            if r['r_info_type'] == 1027:
                rel[r['r_offset']] = r['r_addend']

d = json.load(open(SCRIPT))
meths = sorted((x['Address'], x['Name']) for x in d['ScriptMethod'] if x['Address'])
name_at = {a: n for a, n in meths}
OBJ_NEW = 0xD21804
md = capstone.Cs(capstone.CS_ARCH_ARM64, capstone.CS_MODE_ARM)
md.detail = False
ev = collections.defaultdict(lambda: collections.defaultdict(collections.Counter))


def typename(n):
    return n.split('$$')[0]


for i, (a, n) in enumerate(meths):
    end = meths[i + 1][0] if i + 1 < len(meths) else a + 0x400
    size = min(end - a, 0x4000)
    if size <= 0: continue
    page = {}      # reg -> adrp page
    slotptr = {}   # reg -> slot address (value of reg is &slot)
    klass = {}     # reg -> slot whose content (TypeInfo) the reg holds
    statics = {}   # reg -> slot whose static field block the reg holds
    pending = None  # (slot, countdown) after object_new
    pendD = None    # (slot, countdown) after class-init check
    insns = list(md.disasm(f[v2o(a):v2o(a) + size], a))
    for k, ins in enumerate(insns):
        m = ins.mnemonic
        ops = ins.op_str.replace('[', '').replace(']', '').replace('!', '').split(', ')
        if m == 'adrp':
            page[ops[0]] = int(ops[1].lstrip('#'), 16); slotptr.pop(ops[0], None); klass.pop(ops[0], None); continue
        if m == 'add' and len(ops) == 3 and ops[1] in page and ops[2].startswith('#'):
            t = page[ops[1]] + int(ops[2].lstrip('#'), 16)
            if LO <= t < HI: slotptr[ops[0]] = t
            else: slotptr.pop(ops[0], None)
            klass.pop(ops[0], None); continue
        if m == 'ldr' and len(ops) >= 2:
            dst, base = ops[0], ops[1]
            off = int(ops[2].lstrip('#'), 16) if len(ops) > 2 and ops[2].startswith('#') else 0
            if base in page and len(ops) > 2:
                t = page[base] + off
                if t in rel and LO <= rel[t] < HI:
                    slotptr[dst] = rel[t]; klass.pop(dst, None); statics.pop(dst, None); continue
                if LO <= t < HI:
                    klass[dst] = t; slotptr.pop(dst, None); statics.pop(dst, None); continue
            if base in slotptr and off == 0:
                klass[dst] = slotptr[base]; slotptr.pop(dst, None); statics.pop(dst, None); continue
            if base in klass and off == 0xE4:
                pendD = (klass[base], 10)
            if base in klass and off == 0xB8:
                tn = n.split('$$')
                if len(tn) == 2 and (tn[1].startswith('get_') or tn[1].startswith('set_') or tn[1] == '.cctor'):
                    ev[klass[base]]['G'][tn[0]] += 1
                statics[dst] = klass[base]; klass.pop(dst, None); slotptr.pop(dst, None); continue
            for r in (dst,): slotptr.pop(r, None); klass.pop(r, None); statics.pop(r, None)
            continue
        if m in ('str', 'stp', 'stur') and len(ops) >= 2:
            base = ops[-2] if ops[-1].startswith('#') else ops[-1]
            if base in statics and n.endswith('$$.cctor'):
                ev[statics[base]]['A'][typename(n)] += 1
            continue
        if m == 'mov' and len(ops) == 2:
            src, dst = ops[1], ops[0]
            for tbl in (slotptr, klass, statics):
                if src in tbl: tbl[dst] = tbl[src]
                else: tbl.pop(dst, None)
            continue
        if m == 'bl':
            t = int(ops[0].lstrip('#'), 16)
            if pendD and t in name_at:
                ev[pendD[0]]['D'][typename(name_at[t])] += 1
                pendD = None
            if t == OBJ_NEW and 'x0' in klass:
                pending = (klass['x0'], 12)
            elif pending and name_at.get(t, '').endswith('$$.ctor'):
                ev[pending[0]]['C'][typename(name_at[t])] += 1
                pending = None
            # caller-saved registers are clobbered by the call; x19..x28 survive
            for tbl in (slotptr, klass, statics):
                for r in [r for r in tbl if not (r.startswith('x') and r[1:].isdigit() and 19 <= int(r[1:]) <= 28)]:
                    del tbl[r]
            continue
        if m == 'ret':
            pending = None
        if pending:
            pending = (pending[0], pending[1] - 1) if pending[1] > 1 else None
        if pendD:
            pendD = (pendD[0], pendD[1] - 1) if pendD[1] > 1 else None

res = {}
for slot in sorted(ev):
    tot = collections.Counter()
    for rule, c in ev[slot].items():
        if rule != 'D': tot.update(c)
    rule_used = 'C/A'
    if not tot:
        tot.update(ev[slot]['D']); rule_used = 'D'
    best, cnt = tot.most_common(1)[0]
    share = cnt / sum(tot.values())
    res[hex(slot)] = {"name": best, "index_in_table": (slot - LO) // 8,
                      "evidence": {r: dict(c) for r, c in ev[slot].items()},
                      "unanimous": len(tot) == 1, "rule": rule_used, "share": round(share, 3)}
json.dump(res, open(OUT, 'w'), indent=1)
print('slots inferred:', len(res), 'unanimous:', sum(1 for v in res.values() if v['unanimous']))
