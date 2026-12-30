import json, re, os
raw = json.load(open('/tmp/chassis.json'))

def slug(s):
    s = s.lower().replace("'", "")
    return re.sub(r'[^a-z0-9]+', '-', s).strip('-')

def text_of(c):
    out = []
    for block in c.get('content') or []:
        v = block.get('value')
        if isinstance(v, str):
            out.append(v)
    return ' '.join(out)

def trim(s, n=200):
    s = ' '.join(s.split())
    if len(s) <= n: return s
    cut = s[:n].rsplit(' ', 1)[0]
    return cut.rstrip(',.;:') + '…'

items = []
for c in raw:
    tl = c.get('techLevel')
    tl_num = tl if isinstance(tl, (int, float)) else None
    tl_label = str(tl)
    items.append({
        'slug': slug(c['name']),
        'name': c['name'],
        'source': c.get('source', ''),
        'tech': tl_label,
        'techNum': tl_num,
        'sp': c.get('structurePoints'),
        'ep': c.get('energyPoints'),
        'heat': c.get('heatCapacity'),
        'sys': c.get('systemSlots'),
        'mod': c.get('moduleSlots'),
        'cargo': c.get('cargoCapacity'),
        'salvage': c.get('salvageValue'),
        'ability': (c.get('chassisAbilities') or [''])[0] if c.get('chassisAbilities') else '',
        'patterns': [p['name'] for p in (c.get('patterns') or [])],
        'desc': trim(text_of(c)),
        'full': ' '.join(text_of(c).split()),
    })

sources = sorted({i['source'] for i in items})
techs = sorted({i['tech'] for i in items})
print('sources:', sources)
print('techs:', techs)
print('count:', len(items))
print('tl5/6 sample:', [(i['name'], i['tech'], i['techNum']) for i in items if i['tech'] not in ('1','2','3','4')])

js = "// Salvage Union chassis data, from the public SRD API at salvageunion.io/api/v1/chassis.json\nexport const CHASSIS = " + json.dumps(items, ensure_ascii=False, indent=1) + ";\n"
os.makedirs('site', exist_ok=True)
open('site/data.js','w').write(js)
print('wrote site/data.js', len(js), 'bytes')
