#!/usr/bin/env python3
# Generate mapping.tsv (old obf symbol docid -> new readable name) from inventory.tsv + names.tsv
import csv, re, sys, collections

INV = sys.argv[1] if len(sys.argv) > 1 else 'inventory.tsv'
NAMES = sys.argv[2] if len(sys.argv) > 2 else 'names.tsv'
OUT = sys.argv[3] if len(sys.argv) > 3 else 'mapping.tsv'

def is_obf(t):
    if len(t) < 18: return False
    up = sum(1 for c in t if 'I' <= c <= 'Z')
    return up >= len(t) * 0.8

def load(path):
    with open(path, encoding='utf-8') as f:
        header = f.readline().rstrip('\n').split('\t')
        rows = []
        for line in f:
            line = line.rstrip('\n')
            if not line: continue
            parts = line.split('\t')
            while len(parts) < len(header): parts.append('')
            rows.append(dict(zip(header, parts)))
        return rows

inv_rows = load(INV)
inv = {r['key']: r for r in inv_rows}
name_rows = load(NAMES)
name_scope = {}
used = collections.defaultdict(set)   # scope -> used names (readable originals + generated)
for r in name_rows:
    name_scope[r['key']] = r['scope']
    if r['key'] not in inv and r['name']:
        used[r['scope']].add(r['name'])

# also reserve readable keywords / common names
for scope in list(used):
    pass

KEYWORDS = set('''abstract as base bool break byte case catch char checked class const continue decimal default delegate do double else enum event explicit extern false finally fixed float for foreach goto if implicit in int interface internal is lock long namespace new null object operator out override params private protected public readonly ref return sbyte sealed short sizeof stackalloc static string struct switch this throw true try typeof uint ulong unchecked unsafe ushort using virtual void volatile while'''.split())

# ---------- union-find over relation groups (override / interface impl) ----------
parent = {}
def find(x):
    parent.setdefault(x, x)
    while parent[x] != x:
        parent[x] = parent[parent[x]]
        x = parent[x]
    return x
def union(a, b):
    ra, rb = find(a), find(b)
    if ra != rb: parent[rb] = ra

for r in inv_rows:
    k = r['key']
    find(k)
    for rel in r['rel'].split(';'):
        if not rel: continue
        if rel.startswith('override:') or rel.startswith('impl:'):
            t = rel.split(':', 1)[1]
            if t in inv:
                union(k, t)

groups = collections.defaultdict(list)
for r in inv_rows:
    groups[find(r['key'])].append(r)

# ---------- type naming ----------
# type rows: kind NamedType; old simple name -> list of keys
type_rows = [r for r in inv_rows if r['kind'] == 'NamedType']
old_type_name_to_keys = collections.defaultdict(list)
for r in type_rows:
    old_type_name_to_keys[r['name']].append(r['key'])

new_type_simple = {}   # key -> new simple name
type_by_key = {r['key']: r for r in type_rows}

def scope_of(r):
    k = r['key']
    if k in name_scope and name_scope[k]:
        return name_scope[k]
    if r['kind'] == 'NamedType':
        return r['containerKey'] if r['containerKey'] else ('NS:' + r['container'])
    return r['containerKey']

def base_root(typename):
    # strip generic args and namespaces, return simple root name
    t = typename.strip()
    if t.startswith('base '): t = t[5:]
    t = t.split(' ifaces ')[0]
    t = re.sub(r'<.*>', '', t)
    t = t.split('.')[-1]
    return t

def is_obf_type_name(simple):
    return is_obf(simple)

def type_category(r):
    k2 = r['kind2']
    if k2 == 'Enum': return 'Enum'
    if k2 == 'Interface': return 'Interface'
    if k2 == 'Struct': return 'Struct'
    if k2 == 'Delegate': return 'Delegate'
    # class: follow base chain through obf types to find root readable base
    base = r['base'].split(';')[0]
    if base.startswith('base='): base = base[5:]
    seen = set()
    cur = base
    while True:
        if not cur: break
        simple = base_root(cur)
        if not is_obf(simple):
            if simple in ('MonoBehaviour',): return 'MonoBehaviour'
            if simple in ('ScriptableObject',): return 'ScriptableData'
            if simple in ('Attribute',): return 'Attribute'
            if simple in ('StateMachineBehaviour',): return 'StateMachine'
            if simple in ('Exception',): return 'Exception'
            break
        keys = old_type_name_to_keys.get(simple)
        if not keys or simple in seen: break
        seen.add(simple)
        prev = cur
        cur = type_by_key.get(keys[0], {}).get('base', '').split(';')[0]
        if cur.startswith('base='): cur = cur[5:]
        if cur == prev: break
    flags = r['flags'].split(',')
    if 'static' in flags and 'abstract' in flags and 'sealed' in flags:
        return 'StaticClass'
    return 'Class'

# assign types in deterministic decl order: top-level first then nested
def sort_decl(r):
    try: ln = int(r['declline'] or 0)
    except: ln = 0
    return (r['declfile'], ln, r['key'])

# Global registry of every name in the assembly (readable originals + generated).
# Generated names are globally unique so a rename never creates shadowing/hiding
# between base/derived types, fields vs parameters, methods vs Unity base members, etc.
global_used = set(KEYWORDS)
for r in name_rows:
    if r['key'] not in inv and r['name']:
        global_used.add(r['name'])
type_global_counters = collections.Counter()
for r in sorted(type_rows, key=sort_decl):
    scope = scope_of(r)
    cat = type_category(r)
    n = type_global_counters[cat] + 1
    while True:
        cand = f'{cat}{n:03d}'
        if cand not in global_used and cand not in KEYWORDS:
            break
        n += 1
    type_global_counters[cat] = n
    global_used.add(cand)
    used[scope].add(cand)
    new_type_simple[r['key']] = cand

# old obf type simple name -> new simple (if unique)
old_type_to_new = {}
for oldname, keys in old_type_name_to_keys.items():
    news = {new_type_simple[k] for k in keys}
    if len(news) == 1:
        old_type_to_new[oldname] = next(iter(news))
    else:
        old_type_to_new[oldname] = None  # ambiguous

# ---------- type display -> base name ----------
TYPE_MAP = {
    'String': 'Text', 'string': 'Text',
    'Boolean': 'Flag', 'bool': 'Flag',
    'Int32': 'Number', 'Int64': 'Number', 'Int16': 'Number', 'Byte': 'Number',
    'UInt32': 'Number', 'UInt64': 'Number', 'SByte': 'Number', 'UInt16': 'Number',
    'Single': 'Number', 'Double': 'Number', 'Decimal': 'Number', 'float': 'Number', 'int': 'Number',
    'Char': 'Char', 'char': 'Char', 'Object': 'Object', 'object': 'Object',
    'GameObject': 'GameObject', 'Transform': 'Transform', 'RectTransform': 'RectTransform',
    'Vector2': 'Vector2', 'Vector3': 'Vector3', 'Vector4': 'Vector4',
    'Quaternion': 'Rotation', 'Color': 'Color', 'Color32': 'Color', 'Rect': 'Rect',
    'Texture': 'Texture', 'Texture2D': 'Texture', 'RenderTexture': 'RenderTexture',
    'Sprite': 'Sprite', 'Material': 'Material', 'Shader': 'Shader',
    'AudioClip': 'AudioClip', 'AudioSource': 'AudioSource', 'AudioListener': 'AudioListener',
    'Animation': 'Animation', 'Animator': 'Animator', 'Canvas': 'Canvas', 'CanvasGroup': 'CanvasGroup',
    'Button': 'Button', 'Image': 'Image', 'RawImage': 'RawImage', 'Text': 'Label', 'UILabel': 'Label',
    'UISprite': 'Sprite', 'UITexture': 'Texture', 'UITweener': 'Tweener', 'UIPanel': 'Panel',
    'Camera': 'Camera', 'Light': 'Light', 'Mesh': 'Mesh', 'Renderer': 'Renderer', 'MeshRenderer': 'Renderer',
    'SkinnedMeshRenderer': 'Renderer', 'Collider': 'Collider', 'BoxCollider': 'Collider',
    'SphereCollider': 'Collider', 'CapsuleCollider': 'Collider', 'MeshCollider': 'Collider',
    'Rigidbody': 'Rigidbody', 'CharacterController': 'CharacterController',
    'Dictionary': 'Dictionary', 'HashSet': 'Set', 'Queue': 'Queue', 'Stack': 'Stack',
    'IEnumerator': 'Routine', 'Coroutine': 'Coroutine', 'Task': 'Task', 'Action': 'Callback',
    'UnityAction': 'Callback', 'UnityEvent': 'Event', 'PhotonView': 'PhotonView',
    'InputField': 'InputField', 'Slider': 'Slider', 'Toggle': 'Toggle', 'ScrollView': 'ScrollView',
    'TweenPosition': 'TweenPosition', 'TweenScale': 'TweenScale', 'TweenAlpha': 'TweenAlpha',
}

def type_base(t):
    """Return PascalCase base label for a C# type display string."""
    t = t.strip()
    if not t: return 'Ref'
    # strip ref/out/params prefixes
    m = re.match(r'^(?:ref|out|in|params)\s+(.*)$', t)
    if m: t = m.group(1)
    if t.startswith('returns '): t = t[8:]
    t = t.strip()
    while t.endswith('?'):
        t = t[:-1].strip()
    mdim = re.match(r'^(.*)\[[,\s*]*\]$', t)
    if mdim and mdim.group(1):
        return 'ArrayOf' + type_base(mdim.group(1))
    if t.startswith(('List<', 'System.Collections.Generic.List<')):
        inner = t[t.index('<') + 1: t.rindex('>')]
        return 'ListOf' + type_base(inner)
    if t.startswith(('Dictionary<', 'System.Collections.Generic.Dictionary<')):
        return 'Dictionary'
    if t.startswith(('Nullable<', 'System.Nullable<')):
        inner = t[t.index('<') + 1: t.rindex('>')]
        return type_base(inner)
    if '<' in t:
        # generic user type e.g. SomeType<T>
        t = t[:t.index('<')]
    t = t.replace('global::', '')
    simple = t.split('.')[-1]
    if simple in TYPE_MAP:
        return TYPE_MAP[simple]
    if is_obf(simple):
        nn = old_type_to_new.get(simple)
        return nn if nn else 'Ref'
    if simple.startswith('I') and len(simple) > 1 and simple[1].isupper():
        # readable interface: keep name
        return simple
    if simple.startswith('Action'):
        return 'Callback'
    if simple.startswith('UnityAction'):
        return 'Callback'
    simple = re.sub(r'[^A-Za-z0-9_]', '', simple)
    if not simple or not simple[0].isalpha():
        simple = 'Ref' + simple
    if simple in KEYWORDS:
        simple = simple + 'Value'
    return simple

def camel(base):
    if len(base) >= 2 and base[1].isupper():
        # acronym like UI... leave? lower first only
        pass
    if not base: return 'value'
    return base[0].lower() + base[1:]

def with_num(base_lower, n, first_no_num=True):
    if n == 1 and first_no_num:
        return base_lower
    sep = '_' if base_lower and base_lower[-1].isdigit() else ''
    return f'{base_lower}{sep}{n}'

# ---------- union group member handling ----------
# Fields / properties / events / methods grouped only via rel (groups dict)
kind_order = {'NamedType': 0, 'Field': 1, 'Property': 2, 'Event': 3, 'Method': 4,
              'Parameter': 5, 'Local': 6, 'RangeVariable': 7}
assigned = {}

# Pre-assign types already done
for k, v in new_type_simple.items():
    assigned[k] = v

# group assignment for members (non-types)
member_kinds = {'Field', 'Property', 'Event', 'Method'}
member_groups = []
for root, members in groups.items():
    mems = [r for r in members if r['kind'] in member_kinds]
    if mems:
        member_groups.append(mems)

# deterministic order: by rep decl position
member_groups.sort(key=lambda ms: sort_decl(sorted(ms, key=lambda r: r['key'])[0]))

# ---------- global counters for members / parameters / locals ----------
field_base_counters = collections.Counter()
prop_base_counters = collections.Counter()
event_counter = [0]
method_counters = collections.Counter()
method_shared = {}
method_shared_counter = [0]
param_base_counters = collections.Counter()

def fresh_suffixed(base, counters, key):
    n = counters[key] + 1
    while True:
        sep = '_' if base and base[-1].isdigit() else ''
        cand = f'{base}{sep}{n}'
        if cand not in global_used and cand not in KEYWORDS:
            break
        n += 1
    counters[key] = n
    return cand

for mems in member_groups:
    unique = {r['key']: r for r in mems}
    ms = list(unique.values())
    kinds = {r['kind'] for r in ms}
    rep = sorted(ms, key=lambda r: (kind_order.get(r['kind'], 9), r['key']))[0]
    kind = rep['kind']
    scopes = []
    for r in ms:
        sc = scope_of(r)
        if sc not in scopes: scopes.append(sc)
    if kind == 'Field':
        base_label = None
        for r in ms:
            if base_label is None: base_label = camel(type_base(r['type']))
        if not base_label or base_label in KEYWORDS: base_label = 'value'
        cand = fresh_suffixed(base_label, field_base_counters, base_label)
    elif kind == 'Property':
        base_label = None
        for r in ms:
            if base_label is None: base_label = type_base(r['type'])
        if not base_label or base_label in KEYWORDS: base_label = 'Value'
        cand = fresh_suffixed(base_label + 'Prop', prop_base_counters, base_label)
    elif kind == 'Event':
        event_counter[0] += 1
        n = event_counter[0]
        while True:
            cand = f'Event{n:03d}'
            if cand not in global_used and cand not in KEYWORDS: break
            n += 1
        event_counter[0] = n
    elif kind == 'Method':
        # Methods sharing the same obfuscated old name are renamed together to a
        # single new name (as in the original obfuscated assembly). This keeps
        # runtime string lookups by method name unambiguous and preserves overloads.
        old_name = rep['name']
        if old_name in method_shared:
            cand = method_shared[old_name]
        else:
            n = method_shared_counter[0] + 1
            while True:
                cand = f'Method{n:05d}'
                if cand not in global_used and cand not in KEYWORDS: break
                n += 1
            method_shared_counter[0] = n
            method_shared[old_name] = cand
    else:
        continue
    global_used.add(cand)
    for sc in scopes: used[sc].add(cand)
    for r in ms: assigned[r['key']] = cand

# ---------- parameters / locals / range variables ----------
for kind_name in ('Parameter', 'Local', 'RangeVariable'):
    rows = [r for r in inv_rows if r['kind'] == kind_name]
    rows.sort(key=sort_decl)
    for r in rows:
        k = r['key']
        if k in assigned: continue
        sc = scope_of(r)
        base_label = camel(type_base(r['type']))
        if not base_label or base_label in KEYWORDS:
            base_label = 'value'
        cand = fresh_suffixed(base_label, param_base_counters, base_label)
        global_used.add(cand)
        used[sc].add(cand)
        assigned[k] = cand

# verify all assigned
missing = [r['key'] for r in inv_rows if r['key'] not in assigned]
if missing:
    print('MISSING ASSIGNMENTS', len(missing), missing[:5])
    for k in missing:
        assigned[k] = 'Unnamed' + str(len(assigned))

# sanity: duplicates new names within same scope
dup_errors = []
seen_scope = collections.defaultdict(dict)
for r in inv_rows:
    sc = scope_of(r)
    nn = assigned[r['key']]
    # overloaded methods may share; skip method dup check (names from groups unique anyway)
    if r['kind'] in ('Method', 'NamedType') and r['kind'] == 'NamedType':
        if nn in seen_scope[sc]:
            dup_errors.append((sc, nn, seen_scope[sc][nn], r['key']))
        seen_scope[sc][nn] = r['key']
print('dup type names in scope:', len(dup_errors))
for d in dup_errors[:5]: print(' ', d)

bad = {k: v for k, v in assigned.items() if not re.fullmatch(r'[A-Za-z_][A-Za-z0-9_]*', v) or v in KEYWORDS}
if bad:
    print('BAD NAMES:', len(bad), list(bad.items())[:10])
    for k, v in bad.items():
        assigned[k] = 'Fixed' + str(abs(hash(k)) % 100000)
with open(OUT, 'w', encoding='utf-8') as f:
    f.write('# key\tnew_name\tkind\told_name\n')
    for r in inv_rows:
        k = r['key']
        f.write(f"{k}\t{assigned[k]}\t{r['kind']}\t{r['name']}\n")
print('wrote', OUT, len(inv_rows), 'rows')

# summary samples
cnt = collections.Counter()
for r in inv_rows:
    cnt[r['kind']] += 1
print(cnt)
for sample_kind in ('NamedType', 'Method', 'Field', 'Property', 'Parameter', 'Local'):
    ex = [r for r in inv_rows if r['kind'] == sample_kind][:5]
    print('--', sample_kind)
    for r in ex:
        print('  ', r['name'][:24], '->', assigned[r['key']], '|', r['type'][:40], '|', r['container'][:40])
# save group stats
print('groups:', len(groups), 'member groups:', len(member_groups))
