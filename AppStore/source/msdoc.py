import os
B='metadata'
def r(p): return open(os.path.join(B,p)).read().strip()
def lst(p): return "\n".join(f"{i+1}. {x}" for i,x in enumerate(r(p).splitlines()))
parts=[open('/home/user/gen/msdoc_head.md').read()]
parts.append("**Notes for certification (Opmerkingen voor certificering, Engels)**\n```\n"+r('certification/notes_for_certification.txt')+"\n```\n")
parts.append("**Restricted capabilities: why do you need runFullTrust? (Engels)**\n```\n"+r('certification/runfulltrust_justification.txt')+"\n```\n")
for loc,title in [('nl-NL','## 6. Store listing: Nederlands (nl-NL)'),('en-US','## 7. Store listing: English (en-US)')]:
    p=f'listings/{loc}/'
    caps=r(p+'screenshot_captions.txt').splitlines()
    shots="\n".join(f"| {i+1} | `screenshots/{loc}/{n}` | {c} |" for i,(n,c) in enumerate(zip(sorted(os.listdir(f'screenshots/{loc}')),caps)))
    parts.append(f"""{title}

**Product name (Productnaam)**
```
{r(p+'product_name.txt')}
```
**Description (Beschrijving)** (max. 10.000 tekens)
```
{r(p+'description.txt')}
```
**What's new in this version (Wat is er nieuw)** (max. 1.500)
```
{r(p+'whats_new.txt')}
```
**Product features (Productfuncties)** (max. 20, elk max. 200)
{lst(p+'features.txt')}

**Screenshots (desktop) + captions (bijschriften)**
| # | Bestand | Bijschrift |
|---|---|---|
{shots}

**Store logos**: 1:1 box art `store-art/box-art-1x1_2160x2160.png` · 2:3 poster art `store-art/{loc}/poster-art-2x3_1440x2160.png` · 1:1 app tile icon `store-art/store-logo-1x1_300x300.png` · 16:9 super hero art `store-art/super-hero-art-16x9_3840x2160.png`
**Trailers**: geen

**Supplemental fields (Aanvullende velden)**
| Veld | Waarde |
|---|---|
| Short title (Korte titel) | {r(p+'short_title.txt')} |
| Sort title (Sorteertitel) | {r(p+'sort_title.txt')} |
| Voice title (Spraaktitel) | {r(p+'voice_title.txt')} |
| Short description (Korte beschrijving) | {r(p+'short_description.txt')} |
| Additional system requirements: Minimum hardware | {r(p+'min_hardware.txt')} |
| Additional system requirements: Recommended hardware | {r(p+'rec_hardware.txt')} |

**Search terms (Zoektermen)** (max. 7)
{lst(p+'search_terms.txt')}

**Additional information (Aanvullende informatie)**
| Veld | Waarde |
|---|---|
| Copyright and trademark info | {r(p+'copyright.txt')} |
| Additional license terms | (leeg laten: standaard Microsoft-licentievoorwaarden) |
| Developed by (Ontwikkeld door) | {r(p+'developed_by.txt')} |
""")
open('store-metadata.md','w').write("\n".join(parts))
