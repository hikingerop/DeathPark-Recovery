# Builds the ChatGPT work package (game-code systems assigned to ChatGPT). Usage: python3 -I build_package.py <out_dir>
import sys, os, re, json, glob, hashlib, shutil, collections

OUT = sys.argv[1]
P = '/home/user/park/project'
D = '/home/user/park/il2cpp_dump'
READ = '/home/user/park/chatgpt/readable'
if os.path.exists(OUT): shutil.rmtree(OUT)
os.makedirs(OUT)

assigned = [l.strip() for l in open('/home/user/park/chatgpt/classes.txt') if l.strip()]
# --- type index of Assembly-CSharp (diffable C#) ---
base = f'{D}/diffable-cs/DiffableCs/Assembly-CSharp'
types = {}
for f in glob.glob(base + '/**/*.cs', recursive=True):
    rel = os.path.relpath(f, base)[:-3].replace('/', '.')
    types[rel] = f
def decl_path(name): return types.get(name)
# --- scene class usage and owners ---
scene_rows = collections.defaultdict(list)
for f in sorted(glob.glob(f'{P}/Assets/ParkProject/Recovery371/Scripts/MonoBehaviours_[0-9]*.json')):
    idx = int(f[-7:-5])
    for m in json.load(open(f))['monoBehaviours']:
        if m['assembly'] != 'Assembly-CSharp': continue
        full = (m['namespace'] + '.' if m['namespace'] else '') + m['class']
        scene_rows[full].append((idx, m))
claude_systems = {
    'doors_keys_triggers (agent stage371-gamecode)': ['Door', 'TriggerDoor', 'DoorWithKey', 'ChangeLevelDoor', 'CutsceneDoor', 'CutsceneDoorLastRoom', 'DoorKnock', 'Lever', 'ArenaLeverArm', 'SlideBox', 'BedsideTableBox', 'RotateBox', 'TriggerOnEnter', 'TriggerOnEnterFive', 'TriggerMessage', 'TargetTrigger', 'PlayerLevelStart', 'EnemyLevelStart', 'Systems.RoomSystem.Room', 'Systems.RoomSystem.RoomTrigger'],
    'clown_enemies': ['Enemy', 'EnemyCanDead', 'EnemyChangeSpeed', 'EnemyCheckbox', 'EnemyEars', 'EnemyLook', 'EnemyPerks', 'Jack', 'AnimatorClownSpeedController', 'ClownFootsteps', 'LabyrinthChase', 'FirstAppearance'],
    'inventory_items_puzzles_world': ['InventoryItem', 'ItemDragAndDropHandler', 'ItemMoving', 'InventoryButton', 'Gold', 'GoldManager', 'DogFood', 'FoodTrack', 'Chain', 'WeaponButton', 'WeaponPanel', 'CodeLock', 'LettersLock', 'Lock', 'ValveBase', 'ValveRotate', 'MedicineDoor', 'MedicineRack', 'MedicineRoom', 'BedsideTable', 'TableBox', 'CageTrigger', 'Bridge', 'Horse', 'BoatPanel', 'FerrisWheelPanel', 'TrainTerminal', 'PlayerInCabin', 'Freezing', 'WindowHit', 'BloodFountain', 'TentHole', 'HoleToExitBack', 'EnterBasement', 'ExitBasement', 'EnterBedroom', 'Coridor', 'CoridorFake', 'MarkerFirstRoom', 'MarkerSecondRoom', 'MarkerThirdRoom', 'MarkerFourthRoom', 'CompletedFiveRooms', 'FiveRoomsOnTrigger', 'ParkController', 'Bedroom'],
}
monetization = sorted(k for k in scene_rows if k.startswith('Shop') or k in ('ShopMenu', 'IapManager', 'Managers.CASAdsManager', 'AppodealMenu', 'Menu.AdsConfirmMenu', 'Menu.BannerMenu', 'ServerManager', 'Settings.RemoteSettingsManager', 'TicketShow', 'DonateMenu', 'DonateSlider'))
owners = {}
for c in assigned: owners[c] = 'ChatGPT'
for sysname, cs in claude_systems.items():
    for c in cs: owners.setdefault(c, 'Claude/' + sysname)
for c in monetization: owners.setdefault(c, 'ON HOLD (monetization: owner decision pending)')
for c in scene_rows: owners.setdefault(c, 'Claude (unassigned yet)')
# --- scene helpers: compact object index per scene for PathID lookups ---
os.makedirs(f'{OUT}/reference/scenes', exist_ok=True)
scene_names = {}
for i in range(12):
    gt = json.load(open(f'{P}/Reports/Stage371_GroundTruth/GroundTruth_{i:02d}.json'))['gameObjects']
    def path(pid, seen=0):
        g = gt[pid]; return (path(g['parent'], seen + 1) + '/' if g['parent'] in gt and seen < 64 else '') + g['name']
    idx = {pid: {'name': g['name'], 'path': path(pid), 'active': g['active'], 'tag': g['tag'], 'layer': g['layer'], 'components': g['components']} for pid, g in gt.items()}
    json.dump(idx, open(f'{OUT}/reference/scenes/GameObjects_{i:02d}.json', 'w'), ensure_ascii=False)
    shutil.copy(f'{P}/Assets/ParkProject/Recovery371/Components/ComponentIndex_{i:02d}.json', f'{OUT}/reference/scenes/')
    ext = json.load(open(f'{P}/Assets/ParkProject/Recovery371/Components/Components_{i:02d}.json'))['externals']
    json.dump({'fileID_to_file': {str(n + 1): e for n, e in enumerate(ext)}, 'note': 'fileID 0 = this scene file (level%d); PPtr pathID then refers to GameObjects_XX / ComponentIndex_XX' % i}, open(f'{OUT}/reference/scenes/Externals_{i:02d}.json', 'w'), indent=1)
# --- per class ---
call_re = re.compile(r'\b([A-Za-z_][A-Za-z0-9_]*?)__([A-Za-z_<>][A-Za-z0-9_<>]*)\s*\(')
str_re = re.compile(r'STR\("((?:[^"\\]|\\.)*)"\)')
meth_re = re.compile(r'^// ===== (\S+)\s+@ VA (0x[0-9A-Fa-f]+)', re.M)
flat_to_type = {k.replace('.', '_'): k for k in types}
deps_all = collections.Counter(); missing_decomp = []
def deps_of(text, self_name):
    out = set()
    for tok in set(re.findall(r'\b([A-Za-z_][A-Za-z0-9_.]*)\b', text)):
        t = tok if tok in types else flat_to_type.get(tok.rstrip('_o').rstrip('_c'))
        if t and t != self_name: out.add(t)
    return out
for c in assigned:
    cdir = f'{OUT}/classes/{c}'; os.makedirs(cdir)
    dp = decl_path(c)
    decl = open(dp).read() if dp else ''
    if dp: shutil.copy(dp, f'{cdir}/declaration.cs')
    rp = f'{READ}/{c}.txt'
    calls = {}; strings = {}
    if os.path.exists(rp):
        txt = open(rp).read(); shutil.copy(rp, f'{cdir}/decompiled.txt')
        marks = list(meth_re.finditer(txt))
        for n, mk in enumerate(marks):
            body = txt[mk.end(): marks[n + 1].start() if n + 1 < len(marks) else len(txt)]
            key = f'{mk.group(1)} @ {mk.group(2)}'
            calls[key] = sorted({f'{a}::{b}' for a, b in call_re.findall(body) if not body[:0]})
            strings[key] = sorted(set(str_re.findall(body)))
    else:
        missing_decomp.append(c)
    json.dump(calls, open(f'{cdir}/calls.json', 'w'), indent=1, ensure_ascii=False)
    json.dump(strings, open(f'{cdir}/strings.json', 'w'), indent=1, ensure_ascii=False)
    rows = [{'scene': i, 'componentPathId': m['pathId'], 'gameObjectPathId': m['gameObject'], 'enabled': m.get('enabled'), 'data': m.get('data')} for i, m in scene_rows.get(c, [])]
    json.dump(rows, open(f'{cdir}/scene_data.json', 'w'), indent=1, ensure_ascii=False)
    d = deps_of(decl + (open(rp).read() if os.path.exists(rp) else ''), c)
    json.dump(sorted(d), open(f'{cdir}/dependencies.json', 'w'), indent=1)
    deps_all.update(d)
# --- dependency declarations (types used by assigned classes: base classes, enums, managers, other systems) ---
os.makedirs(f'{OUT}/dependencies')
dep_list = {}
for t in sorted(deps_all):
    if t in assigned: continue
    shutil.copy(types[t], f'{OUT}/dependencies/{t}.cs')
    src = open(types[t]).read()
    kind = 'enum' if re.search(r'\benum\s', src) else ('struct' if re.search(r'\bstruct\s', src) else 'class')
    dep_list[t] = {'kind': kind, 'owner': owners.get(t, 'not a scene component: ChatGPT may implement it only if just its systems need it; otherwise stub (exact signatures) and report'), 'usedByAssignedClasses': deps_all[t]}
json.dump(dep_list, open(f'{OUT}/dependencies/DEPENDENCIES.json', 'w'), indent=1, ensure_ascii=False)
# --- reference material ---
shutil.copy(f'{P}/Packages/manifest.json', f'{OUT}/reference/manifest.json')
shutil.copy(f'{D}/il2cppdumper/stringliteral.json', f'{OUT}/reference/stringliteral.json')
shutil.copy('/home/user/park/reports/libraries/REPORT.md', f'{OUT}/reference/LIBRARIES_REPORT.md')
for f in ('TOOLCHAIN.txt',):
    for cand in glob.glob(f'/home/user/park/**/{f}', recursive=True)[:1]: shutil.copy(cand, f'{OUT}/reference/{f}')
json.dump(owners, open(f'{OUT}/OWNERS.json', 'w'), indent=1, ensure_ascii=False, sort_keys=True)
open(f'{OUT}/ASSIGNED_CLASSES.txt', 'w').write('\n'.join(assigned) + '\n')
json.dump({'missingDecompilation': missing_decomp}, open(f'{OUT}/reference/PACKAGE_STATUS.json', 'w'), indent=1)
print('assigned', len(assigned), 'deps', len(dep_list), 'missing decomp', missing_decomp)
