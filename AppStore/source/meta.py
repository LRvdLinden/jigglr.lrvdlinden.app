import os
B = "/home/user/pkg/AppStore/metadata"
def w(path, text):
    p = os.path.join(B, path); os.makedirs(os.path.dirname(p), exist_ok=True)
    open(p, "w").write(text.strip() + "\n")

w("copyright.txt", "© 2026 LRvdLinden")
w("primary_category.txt", "UTILITIES")
w("secondary_category.txt", "PRODUCTIVITY")

nl = dict(
name="Jigglr: Mouse Mover",
subtitle="Houd je Mac wakker en actief",
promotional_text="Eén klik in de menubalk en je Mac blijft wakker. Onzichtbaar of met een kleine muisbeweging, met timers, planning en slimme pauzes. Gratis en zonder tracking.",
description="""
Jigglr houdt je Mac wakker en je status actief, gewoon vanuit de menubalk.

Klik op het icoon in de menubalk en je Mac gaat niet meer in slaap. Kies of Jigglr dat onzichtbaar doet, of af en toe de cursor een klein stukje beweegt, zodat chat- en videobel-apps je als actief blijven tonen.

WAKKER HOUDEN
• Onzichtbaar: voorkomt slaap zonder je cursor aan te raken, zonder toestemming
• Muis bewegen: de cursor beweegt een klein stukje, zodat je actief blijft
• Kies of ook het scherm aan blijft, of alleen je Mac wakker blijft
• Timers van 15 minuten tot 12 uur, tot het einde van de dag of tot je stopt
• Elke dag automatisch stoppen op een vast tijdstip

BEWEGING NAAR JE ZIN
• Patronen: duwtje, cirkel, zigzag of zwerven
• Kies het ritme, het bereik en een startvertraging
• Alleen bewegen als je de Mac zelf niet gebruikt
• Natuurlijke variatie, en de cursor terug naar waar hij stond
• Extra: scrollen, klikken op gekozen posities of een stille toetsaanslag

PLANNING EN SLIMME PAUZES
• Automatisch aan op je werkdagen en -tijden
• Natuurlijke tijden: elke dag 1 tot 5 minuten verschoven
• Pauzeren op batterij of als de batterij bijna leeg is
• Pauzeren als het scherm vergrendeld is of een andere gebruiker actief is
• Alleen werken met een extern scherm of als een gekozen app open is
• Pauzeren als een gekozen app vooraan staat, handig voor games en presentaties

HANDIG
• Sneltoets ⌃⌥⌘J, zelf in te stellen
• Acties voor de app Opdrachten: start, stop en aan/uit
• Open bij inloggen
• Kies je eigen menubalk-icoon en toon de resterende tijd
• Licht, donker of automatisch
• Nederlands en Engels

PRIVACY
Jigglr verzamelt geen gegevens. Geen account, geen analytics, geen advertenties en geen tracking. Je instellingen blijven op je Mac.

Jigglr is gratis. Meer apps van de ontwikkelaar vind je in de instellingen onder Ontdekken.
""",
keywords="jiggler,muis,bewegen,slaapstand,antislaap,beschikbaar,status,vergrendelen,timer,cursor,inactief",
release_notes="De eerste versie van Jigglr.",
support_url="https://jigglr.lrvdlinden.app/support/",
marketing_url="https://jigglr.lrvdlinden.app/",
privacy_url="https://jigglr.lrvdlinden.app/privacy/",
)
en = dict(
name="Jigglr: Mouse Mover",
subtitle="Keep your Mac awake & active",
promotional_text="One click in the menu bar and your Mac stays awake. Invisibly or with a tiny mouse movement, with timers, schedules and smart pauses. Free, no tracking.",
description="""
Jigglr keeps your Mac awake and your status active, right from the menu bar.

Click the icon in the menu bar and your Mac stops going to sleep. Choose whether Jigglr does this invisibly, or nudges the pointer a tiny bit now and then so chat and video call apps keep showing you as active.

KEEP AWAKE
• Invisible: prevents sleep without touching your pointer, no permission needed
• Move mouse: the pointer moves a tiny bit so you stay active
• Keep the display on, or only keep your Mac itself awake
• Timers from 15 minutes to 12 hours, until the end of the day or until you stop
• Stop automatically at a set time every day

MOVEMENT YOUR WAY
• Patterns: nudge, circle, zigzag or wander
• Choose the rhythm, range and a start delay
• Only move when you are not using the Mac yourself
• Natural variation, and the pointer returns to where it was
• Extra: scrolling, clicks at chosen positions or a silent key press

SCHEDULES AND SMART PAUSES
• Turns on automatically during your work days and hours
• Natural times: shifted by 1 to 5 minutes each day
• Pause on battery power or when the battery is low
• Pause when the screen is locked or another user is active
• Only work with an external display or while a chosen app is open
• Pause while a chosen app is in front, handy for games and presentations

HANDY
• Keyboard shortcut ⌃⌥⌘J, customisable
• Actions for the Shortcuts app: start, stop and toggle
• Open at login
• Pick your own menu bar icon and show the remaining time
• Light, dark or automatic
• English and Dutch

PRIVACY
Jigglr collects no data. No account, no analytics, no ads and no tracking. Your settings stay on your Mac.

Jigglr is free. Find more apps by the developer in the settings under Discover.
""",
keywords="jiggler,jiggle,sleep,insomnia,prevent,idle,status,online,available,lock,screen,timer,cursor,nosleep",
release_notes="The first version of Jigglr.",
support_url="https://jigglr.lrvdlinden.app/en/support/",
marketing_url="https://jigglr.lrvdlinden.app/en/",
privacy_url="https://jigglr.lrvdlinden.app/en/privacy/",
)
LIM = dict(name=30, subtitle=30, promotional_text=170, description=4000, release_notes=4000)
for loc, d in [("nl-NL", nl), ("en-US", en)]:
    for k, v in d.items():
        w(f"{loc}/{k}.txt", v)
        n = len(v.strip())
        if k in LIM: print(loc, k, n, "OK" if n <= LIM[k] else "TE LANG")
    kb = len(d["keywords"].encode()); print(loc, "keywords bytes", kb, "OK" if kb <= 100 else "TE LANG")
