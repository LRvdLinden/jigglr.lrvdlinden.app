import json, os, sys
from PIL import Image
sys.path.insert(0, os.path.dirname(__file__))
import mac
OUT = sys.argv[1]
only = sys.argv[2:] 
jobs = []
os.makedirs('/tmp/html', exist_ok=True)
for lang, loc in [("nl", "nl-NL"), ("en", "en-US")]:
    d = f"{OUT}/screenshots/{loc}/mac"; os.makedirs(d, exist_ok=True)
    for key in mac.SCREENS:
        if only and key not in only: continue
        h = f"/tmp/html/mac_{key}_{lang}.html"; open(h, "w").write(mac.mac_shot(key, lang))
        jobs.append(dict(html=h, out=f"{d}/{key}_2880x1800.png", w=1440, h=900, scale=2))
json.dump(jobs, open('/tmp/jobs.json', 'w'))
os.system('node /home/user/gen/render.js /tmp/jobs.json')
for j in jobs:
    Image.open(j['out']).convert('RGB').save(j['out'], optimize=True)
print(len(jobs))
