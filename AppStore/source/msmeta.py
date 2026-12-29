import os, shutil
B = "/home/user/pkg/MicrosoftStore/metadata"
shutil.rmtree(B, ignore_errors=True)
def w(path, text):
    p = os.path.join(B, path); os.makedirs(os.path.dirname(p), exist_ok=True)
    open(p, "w").write(text.strip() + "\n")

L = {}
L["nl-NL"] = dict(
product_name="Jigglr: Mouse Mover",
description="""Jigglr houdt je pc wakker en je status actief, gewoon vanuit het systeemvak.

Klik op het icoon en je pc gaat niet meer slapen of vergrendelen. Kies of Jigglr dat onzichtbaar doet, of af en toe de muis een klein stukje beweegt, zodat ook Teams, Slack en andere apps je op "beschikbaar" houden.

WAKKER HOUDEN
• Onzichtbaar: voorkomt slaapstand en vergrendeling, je cursor blijft stil
• Muis bewegen: de cursor beweegt af en toe een klein stukje
• Scherm aan houden, of alleen de pc wakker houden
• Timers van 15 minuten tot 8 uur, tot het einde van de dag of onbeperkt
• Elke dag automatisch uitzetten op een vast tijdstip

BEWEGING NAAR JE ZIN
• Patronen: klein duwtje, cirkel, zigzag of dwalen (als een hand)
• Kies het interval, het bereik en wanneer de eerste beweging komt
• Alleen bewegen als je muis en toetsenbord zelf niet gebruikt
• Natuurlijke variatie in tijd en pad, en terug naar waar de cursor stond
• Extra: scrollen, klikken op vaste plekken of een stille toetsaanslag (F15)

PLANNING EN SLIMME PAUZES
• Automatisch aan op gekozen dagen en tijden
• Natuurlijke planning: start en stop wisselen 1 tot 5 minuten per dag
• Pauzeren bij een vergrendeld scherm, op batterij of onder een batterijpercentage
• Alleen werken met een extern scherm of als een gekozen app draait
• Pauzeren als een gekozen app vooraan staat, zoals een game of videogesprek

HANDIG
• Klik op het icoon om aan of uit te zetten, rechtsklik voor het menu
• Sneltoets Ctrl + Alt + J, zelf in te stellen
• Start desgewenst automatisch als je inlogt
• Resterende tijd zichtbaar bij het icoon
• Nederlands en Engels
• Geen beheerdersrechten nodig

PRIVACY
Jigglr verzamelt geen gegevens. Geen account, geen analytics, geen advertenties en geen tracking. Je instellingen blijven op je pc.

Jigglr is gratis. Ook beschikbaar voor de Mac.""",
whats_new="Eerste versie van Jigglr voor Windows.",
features=["Voorkomt slaapstand en vergrendeling", "Beweegt optioneel de muis", "Houdt Teams en Slack op beschikbaar",
          "Patronen: duwtje, cirkel, zigzag of dwalen", "Optioneel scrollen, klikken en stille toetsaanslag",
          "Timers van 15 minuten tot 8 uur", "Planning per weekdag", "Pauzeert bij vergrendeld scherm of batterij",
          "Pauzeert als een gekozen app vooraan staat", "Globale sneltoets Ctrl + Alt + J", "Start automatisch bij inloggen",
          "Geen beheerdersrechten nodig", "Gratis, geen advertenties, geen tracking"],
short_description="Houd je pc wakker en je status op beschikbaar, vanuit het systeemvak. Onzichtbaar of met een kleine muisbeweging, met timers, planning en slimme pauzes.",
short_title="Jigglr", sort_title="Jigglr", voice_title="Jigglr",
search_terms=["muis bewegen", "wakker houden", "anti slaap", "slaapstand voorkomen", "beschikbaar blijven", "mouse mover", "keep awake"],
copyright="© 2026 LRvdLinden",
developed_by="LRvdLinden",
min_hardware="Toetsenbord en muis of touchpad",
rec_hardware="Toetsenbord en muis of touchpad",
additional_license_terms="",
screenshot_captions=["Klik op het icoon in het systeemvak om aan of uit te zetten. Rechtsklik voor timers en instellingen.",
    "Onzichtbaar wakker houden of af en toe de muis bewegen. Geen beheerdersrechten nodig.",
    "Kies patroon, bereik en ritme, met optioneel scrollen, klikken en een stille toetsaanslag.",
    "Automatisch aan op je werkdagen en -tijden, met een dagelijkse stoptijd.",
    "Pauzeert bij een vergrendeld scherm, op batterij of als een gekozen app vooraan staat."],
)
L["en-US"] = dict(
product_name="Jigglr: Mouse Mover",
description="""Jigglr keeps your PC awake and your status active, right from the system tray.

Click the icon and your PC stops going to sleep or locking. Choose whether Jigglr does this invisibly, or nudges the mouse a tiny bit now and then so Teams, Slack and other apps keep you "available".

KEEP AWAKE
• Invisible: prevents sleep and screen lock, your cursor stays still
• Move the mouse: the cursor moves a tiny bit now and then
• Keep the display on, or only keep the PC itself awake
• Timers from 15 minutes to 8 hours, until the end of the day or indefinitely
• Turn off automatically at a set time every day

MOVEMENT YOUR WAY
• Patterns: small nudge, circle, zigzag or wander (like a hand)
• Choose the interval, the range and when the first movement happens
• Only move when you are not using the mouse or keyboard yourself
• Natural variation in timing and path, and back to where the cursor was
• Extra: scrolling, clicks at fixed spots or a silent key press (F15)

SCHEDULES AND SMART PAUSES
• Turns on automatically on chosen days and hours
• Natural schedule: start and stop vary by 1 to 5 minutes per day
• Pauses when the screen is locked, on battery or below a battery level
• Only works with an external display or while a chosen app is running
• Pauses while a chosen app is in front, such as a game or video call

HANDY
• Click the icon to switch on or off, right-click for the menu
• Shortcut Ctrl + Alt + J, customisable
• Optionally starts when you sign in
• Remaining time shown at the icon
• English and Dutch
• No administrator rights needed

PRIVACY
Jigglr collects no data. No account, no analytics, no ads and no tracking. Your settings stay on your PC.

Jigglr is free. Also available for Mac.""",
whats_new="First release of Jigglr for Windows.",
features=["Prevents sleep and screen lock", "Optionally moves the mouse", "Keeps Teams and Slack on available",
          "Patterns: nudge, circle, zigzag or wander", "Optional scrolling, clicks and silent key press",
          "Timers from 15 minutes to 8 hours", "Weekday schedule", "Pauses when locked or on battery",
          "Pauses while a chosen app is in front", "Global shortcut Ctrl + Alt + J", "Starts automatically at sign-in",
          "No administrator rights needed", "Free, no ads, no tracking"],
short_description="Keep your PC awake and your status available, from the system tray. Invisibly or with a tiny mouse movement, with timers, schedules and smart pauses.",
short_title="Jigglr", sort_title="Jigglr", voice_title="Jigglr",
search_terms=["mouse mover", "move mouse", "keep awake", "anti sleep", "prevent sleep", "stay available", "no sleep"],
copyright="© 2026 LRvdLinden",
developed_by="LRvdLinden",
min_hardware="Keyboard and mouse or touchpad",
rec_hardware="Keyboard and mouse or touchpad",
additional_license_terms="",
screenshot_captions=["Click the tray icon to switch on or off. Right-click for timers and settings.",
    "Keep awake invisibly or move the mouse now and then. No administrator rights needed.",
    "Choose pattern, range and rhythm, with optional scrolling, clicks and a silent key press.",
    "Turns on automatically during your work days and hours, with a daily stop time.",
    "Pauses when the screen is locked, on battery or while a chosen app is in front."],
)
LIM = dict(product_name=256, description=10000, whats_new=1500, short_description=1000, short_title=50, sort_title=255,
           voice_title=255, copyright=200, developed_by=255, min_hardware=200, rec_hardware=200)
problems = []
for loc, d in L.items():
    for k, v in d.items():
        if isinstance(v, list):
            w(f"listings/{loc}/{k}.txt", "\n".join(v))
            if k == "features":
                assert len(v) <= 20; problems += [f"{loc} feature >200: {x}" for x in v if len(x) > 200]
            if k == "search_terms":
                assert len(v) <= 7; words = sum(len(x.split()) for x in v)
                problems += [f"{loc} term >30: {x}" for x in v if len(x) > 30]
                if words > 21: problems.append(f"{loc} search words {words}")
            if k == "screenshot_captions": problems += [f"{loc} caption >200" for x in v if len(x) > 200]
        else:
            w(f"listings/{loc}/{k}.txt", v if v else "(leeg laten / leave empty)")
            if k in LIM and len(v) > LIM[k]: problems.append(f"{loc} {k} {len(v)}>{LIM[k]}")
print("PROBLEMEN:", problems or "geen")
for loc in L: print(loc, "description", len(L[loc]["description"]))
