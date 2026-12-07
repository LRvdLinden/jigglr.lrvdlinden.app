import json, os, sys
from PIL import Image
sys.path.insert(0, '/home/user/gen'); import mac
OUT = sys.argv[1]; jobs = []
sizes = [("header", 5244, 2950), ("header", 3840, 1646), ("search", 5244, 2950), ("search", 3840, 2560), ("search", 1920, 1280)]
for lang, loc in [("nl", "nl-NL"), ("en", "en-US")]:
    d = f"{OUT}/marketing/{loc}"; os.makedirs(d, exist_ok=True)
    for kind, W, H in sizes:
        h = f"/tmp/html/mkt_{kind}_{W}_{lang}.html"; open(h, "w").write(mac.marketing(lang, W/2, H/2))
        jobs.append(dict(html=h, out=f"{d}/{kind}_{W}x{H}.png", w=W//2, h=H//2, scale=2))
json.dump(jobs, open('/tmp/jobs.json', 'w')); os.system('node /home/user/gen/render.js /tmp/jobs.json')
for j in jobs: Image.open(j['out']).convert('RGB').save(j['out'], optimize=True)
