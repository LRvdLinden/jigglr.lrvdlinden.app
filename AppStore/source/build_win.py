import json, os, sys
from PIL import Image
sys.path.insert(0, '/home/user/gen'); import win
OUT = sys.argv[1]; jobs = []
for lang, loc in [("nl", "nl-NL"), ("en", "en-US")]:
    d = f"{OUT}/screenshots/{loc}"; os.makedirs(d, exist_ok=True)
    for key in win.SCREENS:
        h = f"/tmp/html/win_{key}_{lang}.html"; open(h, "w").write(win.win_shot(key, lang))
        jobs.append(dict(html=h, out=f"{d}/{key}_3840x2160.png", w=1920, h=1080, scale=2))
    continue
    d = f"{OUT}/store-art/{loc}"; os.makedirs(d, exist_ok=True)
    for kind, W, H in [("poster", 720, 1080), ("poster", 1440, 2160)]:
        h = f"/tmp/html/art_{kind}_{W}_{lang}.html"; open(h, "w").write(win.logo_page(kind, W, H, lang))
        jobs.append(dict(html=h, out=f"{d}/poster-art-2x3_{W}x{H}.png", w=W, h=H, scale=1))
d = None
for kind, W, H, name in [] and [("box", 1080, 1080, "box-art-1x1_1080x1080"), ("box", 2160, 2160, "box-art-1x1_2160x2160"), ("box", 300, 300, "store-logo-1x1_300x300"),
                         ("hero", 1920, 1080, "super-hero-art-16x9_1920x1080"), ("hero", 3840, 2160, "super-hero-art-16x9_3840x2160")]:
    h = f"/tmp/html/art_{name}.html"; open(h, "w").write(win.logo_page(kind, W, H))
    jobs.append(dict(html=h, out=f"{d}/{name}.png", w=W, h=H, scale=1))
json.dump(jobs, open('/tmp/jobs_w.json', 'w')); os.system('node /home/user/gen/render.js /tmp/jobs_w.json')
for j in jobs: Image.open(j['out']).convert('RGB').save(j['out'], optimize=True)
print(len(jobs))
