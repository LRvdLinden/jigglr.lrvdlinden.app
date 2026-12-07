from ui import *

ACC = "#5F50E6"

MAC_CSS = """
* { box-sizing: border-box; margin: 0; padding: 0; }
.mac { font-family: 'Inter', sans-serif; font-size: 13px; color: #1d1d1f; -webkit-font-smoothing: antialiased; letter-spacing: -0.05px; }
.screen { position: absolute; left: 0; top: 0; width: 1280px; height: 800px; overflow: hidden; transform-origin: 0 0;
  background:
    radial-gradient(900px 600px at 15% 20%, #C9C3FF 0%, transparent 60%),
    radial-gradient(800px 600px at 85% 85%, #FFC9B8 0%, transparent 60%),
    radial-gradient(700px 500px at 75% 15%, #B9E6FF 0%, transparent 60%),
    linear-gradient(135deg, #E7E3FF, #F7EDF2); }
.menubar { position: absolute; top: 0; left: 0; right: 0; height: 24px; background: rgba(255,255,255,.5); backdrop-filter: blur(20px);
  display: flex; align-items: center; padding: 0 10px; font-size: 13px; gap: 18px; color: #111; }
.menubar .left b { font-weight: 700; margin-right: 18px; }
.menubar .left span { margin-right: 17px; }
.menubar .right { margin-left: auto; display: flex; align-items: center; gap: 14px; }
.menubar .mbitem { display: flex; align-items: center; justify-content: center; height: 20px; padding: 0 6px; border-radius: 5px; }
.menubar .mbitem.on { background: rgba(0,0,0,.14); }
.win { position: absolute; background: #ECECEE; border-radius: 12px; overflow: hidden;
  box-shadow: 0 0 0 .5px rgba(0,0,0,.25), 0 22px 60px rgba(40,30,90,.35), 0 4px 14px rgba(0,0,0,.12); }
.tl { position: absolute; top: 13px; left: 13px; display: flex; gap: 8px; z-index: 3; }
.tl i { width: 12px; height: 12px; border-radius: 50%; display: block; box-shadow: inset 0 0 0 .5px rgba(0,0,0,.15); }
.toolbar { height: 82px; background: #F4F4F6; border-bottom: 1px solid rgba(0,0,0,.1); position: relative; }
.toolbar .title { text-align: center; font-weight: 700; font-size: 13px; padding-top: 9px; color: #333; }
.tabs { display: flex; justify-content: center; gap: 2px; margin-top: 8px; }
.tab { width: 82px; height: 46px; border-radius: 7px; display: flex; flex-direction: column; align-items: center; justify-content: center; gap: 3px; color: #6b6b70; font-size: 11px; }
.tab.sel { background: rgba(0,0,0,.075); color: #1d1d1f; }
.tab.sel svg { color: #5F50E6; }
.form { padding: 4px 20px 20px; height: 620px; overflow: hidden; }
.sh { font-weight: 600; font-size: 13px; color: #1d1d1f; margin: 18px 10px 7px; }
.card { background: #FAFAFB; border-radius: 9px; box-shadow: 0 0 0 .5px rgba(0,0,0,.1); margin-top: 14px; }
.sh + .card { margin-top: 0; }
.row { display: flex; align-items: center; justify-content: space-between; min-height: 38px; padding: 8px 12px; gap: 10px; }
.row + .row { border-top: 1px solid rgba(0,0,0,.07); margin: 0 12px; padding-left: 0; padding-right: 0; }
.ft { font-size: 11.5px; color: #86868b; margin: 7px 10px 0; line-height: 1.38; }
.tg { width: 32px; height: 18px; border-radius: 9px; background: #DEDEE2; position: relative; flex: none; box-shadow: inset 0 0 0 .5px rgba(0,0,0,.08); }
.tg::after { content: ''; position: absolute; left: 1px; top: 1px; width: 16px; height: 16px; border-radius: 50%; background: #fff; box-shadow: 0 1px 2px rgba(0,0,0,.3); }
.tg.on { background: #5F50E6; } .tg.on::after { left: 15px; }
.tg.dis { opacity: .45; }
.pop { display: flex; align-items: center; gap: 6px; color: #1d1d1f; }
.pop .ch { width: 16px; height: 18px; border-radius: 4px; background: #5F50E6; color: #fff; display: flex; align-items: center; justify-content: center; }
.btn { background: #fff; border-radius: 6px; padding: 3px 10px; box-shadow: 0 0 0 .5px rgba(0,0,0,.2), 0 1px 1.5px rgba(0,0,0,.12); font-size: 13px; display: inline-flex; align-items: center; gap: 5px; white-space: nowrap; }
.mono { font-family: 'Inter', 'DejaVu Sans', sans-serif; letter-spacing: 1px; font-size: 12px; }
.radio { display: flex; align-items: center; gap: 8px; padding: 3px 0; }
.rd { width: 15px; height: 15px; border-radius: 50%; background: #fff; box-shadow: inset 0 0 0 .5px rgba(0,0,0,.3), 0 1px 1px rgba(0,0,0,.1); flex: none; position: relative; }
.rd.on { background: #5F50E6; box-shadow: none; } .rd.on::after { content: ''; position: absolute; left: 5px; top: 5px; width: 5px; height: 5px; border-radius: 50%; background: #fff; }
.days { display: flex; gap: 4px; }
.day { width: 34px; height: 26px; border-radius: 7px; display: flex; align-items: center; justify-content: center; font-weight: 500; background: rgba(120,120,128,.12); }
.day.on { background: #5F50E6; color: #fff; }
.stepper { display: inline-flex; flex-direction: column; border-radius: 5px; box-shadow: 0 0 0 .5px rgba(0,0,0,.2); background: #fff; width: 14px; height: 20px; align-items: center; justify-content: center; }
.timefield { background: #fff; border-radius: 5px; box-shadow: 0 0 0 .5px rgba(0,0,0,.2); padding: 2px 6px; font-variant-numeric: tabular-nums; }
.seg { display: flex; background: rgba(120,120,128,.14); border-radius: 7px; padding: 2px; }
.seg > div { flex: 1; text-align: center; padding: 3px 0; border-radius: 5px; display: flex; justify-content: center; align-items: center; }
.seg > div.sel { background: #fff; box-shadow: 0 1px 2px rgba(0,0,0,.15), 0 0 0 .5px rgba(0,0,0,.05); }
.link { color: #5F50E6; display: flex; align-items: center; gap: 8px; }
.panel { position: absolute; width: 320px; padding: 16px; border-radius: 12px; background: rgba(246,245,250,.93); backdrop-filter: blur(30px);
  box-shadow: 0 0 0 .5px rgba(0,0,0,.2), 0 18px 50px rgba(40,30,90,.3); display: flex; flex-direction: column; gap: 14px; }
.chip { font-family: 'Inter', 'DejaVu Sans', sans-serif; letter-spacing: 1px; font-size: 11px; padding: 3px 6px; border-radius: 5px; background: rgba(120,120,128,.16); color: #6e6e73; }
.pbtn { border-radius: 8px; color: #fff; font-weight: 600; font-size: 14px; height: 38px; display: flex; align-items: center; justify-content: center; gap: 7px; }
.grid { display: grid; grid-template-columns: repeat(3, 1fr); gap: 6px; }
.grid div { background: rgba(120,120,128,.12); border-radius: 6px; text-align: center; padding: 4px 0; font-size: 12px; }
.grid div.hl { background: rgba(95,80,230,.16); color: #4536D1; font-weight: 600; }
.cap { font-size: 11px; font-weight: 600; color: #86868b; }
.sec { color: #6e6e73; }
.divider { height: 1px; background: rgba(0,0,0,.1); }
"""

def toggle(on=True, dis=False):
    return f'<div class="tg{" on" if on else ""}{" dis" if dis else ""}"></div>'

def popup(value):
    return f'<div class="pop">{value}<span class="ch">{ic_chevrons(10, "#fff")}</span></div>'

def row(label, ctrl=""):
    return f'<div class="row"><div>{label}</div>{ctrl}</div>'

def card(rows, header=None, footer=None):
    h = f'<div class="sh">{header}</div>' if header else ""
    f = f'<div class="ft">{footer}</div>' if footer else ""
    return f'{h}<div class="card">{"".join(rows)}</div>{f}'

TABS = [("awake", ic_rays, "Keep awake", "Wakker houden"), ("move", ic_motion, "Movement", "Beweging"),
        ("plan", ic_calendar, "Schedule", "Planning"), ("cond", ic_switch, "Conditions", "Voorwaarden"),
        ("gen", ic_gear, "General", "Algemeen")]

def traffic():
    return '<div class="tl"><i style="background:#FF5F57"></i><i style="background:#FEBC2E"></i><i style="background:#28C840"></i></div>'

def settings_window(lang, active, form_html, x, y):
    tabs = ""
    title = ""
    for key, fn, en, nl in TABS:
        sel = key == active
        if sel: title = t(lang, en, nl)
        tabs += f'<div class="tab{" sel" if sel else ""}">{fn(22)}<span>{t(lang, en, nl)}</span></div>'
    return (f'<div class="win" style="left:{x}px;top:{y}px;width:560px;height:{620+82}px">{traffic()}'
            f'<div class="toolbar"><div class="title">{title}</div><div class="tabs">{tabs}</div></div>'
            f'<div class="form">{form_html}</div></div>')

def menubar(lang, jig_on=True):
    left = t(lang, "File Edit View Go Window Help", "Archief Wijzig Weergave Ga Venster Help").split()
    clock = t(lang, "Mon 7 Dec 9:41", "ma 7 dec. 09:41")
    return (f'<div class="menubar"><div class="left"><b>Finder</b>{"".join(f"<span>{w}</span>" for w in left)}</div>'
            f'<div class="right"><div class="mbitem{" on" if jig_on else ""}" id="jig">{ic_rays(16, "#111")}</div>'
            f'{ic_battery(24, "#111")}{ic_wifi(16, "#111")}{ic_search(15, "#111")}<span>{clock}</span></div></div>')

# ---------- schermen ----------

def form_move(lang):
    return (
        card([row(t(lang, "Every", "Elke"), popup("1 min")),
              row(t(lang, "Start delay", "Startvertraging"), popup(t(lang, "None", "Geen"))),
              row(t(lang, "Only when I'm not using the Mac", "Alleen als ik de Mac niet gebruik"), toggle(True)),
              row(t(lang, "Natural variation", "Natuurlijke variatie"), toggle(True))], t(lang, "Rhythm", "Ritme"))
        + card([row(t(lang, "Pattern", "Patroon"), popup(t(lang, "Wander", "Zwerven"))),
                row(t(lang, "Range", "Bereik"), popup(t(lang, "Small, a few pixels", "Klein, een paar pixels"))),
                row(t(lang, "Return the pointer to where it was", "Cursor terugzetten waar hij stond"), toggle(True))],
               t(lang, "Movement", "Beweging"))
        + card([row(t(lang, "Scroll", "Scrollen"), popup(t(lang, "Vertical", "Verticaal"))),
                row(t(lang, "Silent key press", "Stille toetsaanslag"), toggle(True))],
               t(lang, "Extra activity", "Extra activiteit"),
               t(lang, "Scrolling moves one pixel and back. The silent key press taps Shift, which types nothing, for tools that also watch the keyboard.",
                 "Scrollen gaat één pixel heen en terug. De stille toetsaanslag tikt op Shift, wat niets typt, voor tools die ook het toetsenbord volgen."))
        + card([row(t(lang, "Click at chosen positions", "Klikken op gekozen posities"), toggle(False))], t(lang, "Clicks", "Klikken"),
               t(lang, "Pick an empty spot, like your desktop or a window title, so a click never changes anything.",
                 "Kies een lege plek, zoals je bureaublad of een venstertitel, zodat een klik nooit iets verandert."))
    )

def form_plan(lang):
    days = t(lang, "Mo Tu We Th Fr Sa Su", "Ma Di Wo Do Vr Za Zo").split()
    dh = "".join(f'<div class="day{" on" if i < 5 else ""}">{d}</div>' for i, d in enumerate(days))
    tf = lambda v: f'<div style="display:flex;gap:5px;align-items:center"><span class="timefield">{v}</span><span class="stepper">{ic_chevrons(9, "#555")}</span></div>'
    return (
        card([row(t(lang, "Turn on automatically", "Automatisch aanzetten"), toggle(True))], None,
             t(lang, "Jigglr turns itself on and off at these times. If you switch it off yourself, it waits for the next scheduled time.",
               "Jigglr gaat op deze tijden vanzelf aan en uit. Zet je hem zelf uit, dan wacht hij tot het volgende geplande moment."))
        + card([row(t(lang, "Days", "Dagen"), f'<div class="days">{dh}</div>'),
                row(t(lang, "From", "Van"), tf(t(lang, "8:30 AM", "08:30"))),
                row(t(lang, "Until", "Tot"), tf(t(lang, "5:30 PM", "17:30")))], t(lang, "Days and hours", "Dagen en tijden"))
        + card([row(t(lang, "Natural times", "Natuurlijke tijden"), toggle(True))], None,
               t(lang, "Shifts the start, end and daily stop time by a random 1 to 5 minutes each day.",
                 "Verschuift de start-, eind- en dagelijkse stoptijd elke dag willekeurig met 1 tot 5 minuten."))
    )

def form_cond(lang):
    addrow = (f'<div class="row"><div style="display:flex;gap:8px"><span class="btn">{ic_plus(11)} {t(lang, "Add running app", "Actieve app toevoegen")} {ic_chev_down(8)}</span>'
              f'<span class="btn">{t(lang, "Choose…", "Kies…")}</span></div></div>')
    return (
        card([row(t(lang, "Pause on battery power", "Pauzeren op batterij"), toggle(False)),
              row(t(lang, "Pause when the battery is low", "Pauzeren als de batterij bijna leeg is"), toggle(True)),
              row(t(lang, "Below 20%", "Onder 20%"), f'<span class="stepper">{ic_chevrons(9, "#555")}</span>')], t(lang, "Battery", "Batterij"))
        + card([row(t(lang, "Pause when the screen is locked", "Pauzeren als het scherm vergrendeld is"), toggle(True)),
                row(t(lang, "Only with an external display", "Alleen met een extern scherm"), toggle(False))], t(lang, "Screen", "Scherm"))
        + card([addrow], t(lang, "Only while one of these apps is open", "Alleen als een van deze apps open is"),
               t(lang, "Leave empty to work with every app.", "Laat leeg om met elke app te werken."))
        + card([addrow], t(lang, "Pause while one of these apps is in front", "Pauzeren als een van deze apps vooraan staat"),
               t(lang, "Useful for games, presentations or video calls.", "Handig voor games, presentaties of videogesprekken."))
    )

def form_gen(lang):
    syms = [ic_rays, ic_mouse, ic_motion, ic_cup, ic_eye, ic_bolt, ic_sun, ic_moon, ic_wave]
    seg = '<div class="seg" style="width:300px">' + "".join(
        f'<div class="{"sel" if i == 0 else ""}">{fn(14, "#1d1d1f")}</div>' for i, fn in enumerate(syms)) + "</div>"
    links = [(ic_hand, "Privacy policy", "Privacyverklaring"), (ic_question, "Support", "Support"),
             (ic_sparkles, "What's new", "Wat is nieuw"), (ic_heart, "Support the developer", "Steun de ontwikkelaar")]
    return (
        card([row(t(lang, "Open at login", "Open bij inloggen"), toggle(True)),
              row(t(lang, "Keyboard shortcut", "Sneltoets"), toggle(True)),
              row(t(lang, "Shortcut", "Toetscombinatie"), '<span class="btn mono" style="min-width:90px;justify-content:center">⌃⌥⌘J</span>')],
             t(lang, "General", "Algemeen"))
        + card([row(t(lang, "Icon", "Icoon"), seg),
                row(t(lang, "Show remaining time", "Resterende tijd tonen"), toggle(True))], t(lang, "Menu bar", "Menubalk"))
        + card([row(t(lang, "Appearance", "Weergave"), popup(t(lang, "Automatic", "Automatisch")))], t(lang, "Appearance", "Weergave"))
        + card([row(f'<span class="link">{fn(15, ACC)}{t(lang, en, nl)}</span>') for fn, en, nl in links])
    )

def menu_panel(lang, x, y):
    quick = t(lang, "15 min|30 min|1 hr|2 hr|4 hr|End of day", "15 min|30 min|1 u|2 u|4 u|Einde dag").split("|")
    grid = "".join(f'<div class="{"hl" if i == 3 else ""}">{q}</div>' for i, q in enumerate(quick))
    return f'''<div class="panel" style="left:{x}px;top:{y}px">
      <div style="display:flex;align-items:center;gap:12px">
        <div style="width:40px;height:40px;border-radius:50%;background:rgba(95,80,230,.18);display:flex;align-items:center;justify-content:center">{ic_rays(21, ACC)}</div>
        <div style="flex:1"><div style="font-size:17px;font-weight:600">Jigglr</div>
          <div class="sec" style="font-size:13px;font-variant-numeric:tabular-nums">{t(lang, "Awake for 1:59:58", "Wakker nog 1:59:58")}</div></div>
        <span class="chip">⌃⌥⌘J</span></div>
      <div class="pbtn" style="background:#8E8E93">{ic_stop(13, "#fff")}{t(lang, "Turn off", "Zet uit")}</div>
      <div style="display:flex;flex-direction:column;gap:6px"><div class="cap">{t(lang, "Keep awake for", "Wakker houden voor")}</div>
        <div class="grid">{grid}</div>
        <div style="font-size:12px;display:flex;align-items:center;gap:4px">{t(lang, "More durations", "Meer tijden")} {ic_chev_down(8, "#6e6e73")}</div></div>
      <div class="seg" style="font-size:12.5px"><div>{t(lang, "Invisible", "Onzichtbaar")}</div><div class="sel">{t(lang, "Move mouse", "Muis bewegen")}</div></div>
      <div class="divider"></div>
      <div class="sec" style="display:flex;justify-content:space-between;font-size:13px">
        <span style="display:flex;gap:5px;align-items:center">{ic_gear(14)}{t(lang, "Settings…", "Instellingen…")}</span>
        <span style="display:flex;gap:5px;align-items:center">{ic_power(14)}{t(lang, "Quit", "Jigglr afsluiten")}</span></div>
    </div>'''

def welcome_window(lang, x, y):
    def mode(sel, icon, title, text):
        bg = "#ECEAFE" if sel else "rgba(120,120,128,.07)"
        bd = f"box-shadow: inset 0 0 0 1.5px {ACC};" if sel else ""
        return f'''<div style="display:flex;align-items:center;gap:14px;padding:14px;border-radius:14px;background:{bg};{bd}">
          <div style="width:32px;display:flex;justify-content:center">{icon(24, ACC if sel else "#8e8e93")}</div>
          <div style="flex:1"><div style="font-weight:600;font-size:13.5px">{title}</div><div class="sec" style="font-size:12.5px;line-height:1.35;margin-top:2px">{text}</div></div>
          {ic_check_circle(20) if sel else ic_circle(20)}</div>'''
    return f'''<div class="win" style="left:{x}px;top:{y}px;width:520px;height:560px;background:linear-gradient(#ECEAFE, #ECECEE 50%)">{traffic()}
      <div style="height:476px;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:18px;padding:0 32px">
        <div style="filter:drop-shadow(0 0 10px rgba(95,80,230,.25))">{ic_rays(58, ACC)}</div>
        <div style="font-size:24px;font-weight:700;text-align:center">{t(lang, "How should Jigglr keep you awake?", "Hoe moet Jigglr je wakker houden?")}</div>
        <div style="width:420px;display:flex;flex-direction:column;gap:10px">
          {mode(False, ic_eye_slash, t(lang, "Invisible", "Onzichtbaar"), t(lang, "Prevents sleep without touching your pointer. No permission needed.", "Voorkomt slaap zonder je cursor aan te raken. Geen toestemming nodig."))}
          {mode(True, ic_motion, t(lang, "Move mouse", "Muis bewegen"), t(lang, "Also moves the pointer a tiny bit so apps keep you shown as active.", "Beweegt ook de cursor een klein beetje, zodat apps je als actief blijven tonen."))}
        </div></div>
      <div style="display:flex;align-items:center;padding:24px;gap:12px">
        <div style="display:flex;gap:6px"><i style="width:7px;height:7px;border-radius:50%;background:rgba(120,120,128,.3)"></i><i style="width:7px;height:7px;border-radius:50%;background:{ACC}"></i></div>
        <div style="flex:1"></div><span style="color:{ACC}">{t(lang, "Back", "Terug")}</span>
        <span class="pbtn" style="background:{ACC};font-size:13px;height:30px;padding:0 14px;font-weight:500">{t(lang, "Start using Jigglr", "Aan de slag")}</span></div></div>'''

def desktop(lang, content, jig_on=False):
    return f'<div class="screen mac">{menubar(lang, jig_on)}{content}</div>'

SCREENS = {
    "01_menubalk": dict(
        head=("Your Mac stays awake.", "One click in the menu bar."),
        head_nl=("Je Mac blijft wakker.", "Eén klik in de menubalk."),
        sub=("Jigglr lives in your menu bar. Start a timer or keep going until you stop.",
             "Jigglr woont in je menubalk. Start een timer of ga door tot je stopt."),
        build=lambda l: desktop(l, '<div style="position:absolute;right:150px;top:30px;transform:scale(1.45);transform-origin:top right">' + menu_panel(l, -320, 0).replace('position:absolute;', 'position:relative;',1) + '</div>', jig_on=True)),
    "02_modi": dict(
        head=("Invisible", "or move the mouse."), head_nl=("Onzichtbaar", "of met muisbeweging."),
        sub=("Prevent sleep without touching your pointer, or keep chat apps showing you as active.",
             "Voorkom slaap zonder je cursor aan te raken, of blijf actief in chat-apps."),
        build=lambda l: desktop(l, '<div style="position:absolute;left:300px;top:44px;transform:scale(1.3);transform-origin:0 0">' + welcome_window(l, 0, 0) + '</div>')),
    "03_beweging": dict(
        head=("Movement", "exactly your way."), head_nl=("Beweging", "precies zoals jij wilt."),
        sub=("Nudge, circle, zigzag or wander. Optional scrolling, clicks and a silent key press.",
             "Duwtje, cirkel, zigzag of zwerven. Optioneel scrollen, klikken en een stille toetsaanslag."),
        build=lambda l: desktop(l, settings_window(l, "move", form_move(l), 360, 62))),
    "04_planning": dict(
        head=("On automatically", "during work hours."), head_nl=("Vanzelf aan", "tijdens je werkuren."),
        sub=("Pick your days and hours. Natural times shift them by 1 to 5 minutes each day.",
             "Kies je dagen en tijden. Natuurlijke tijden verschuiven ze elke dag 1 tot 5 minuten."),
        build=lambda l: desktop(l, settings_window(l, "plan", form_plan(l), 360, 62))),
    "05_voorwaarden": dict(
        head=("Pauses", "when it should."), head_nl=("Pauzeert slim", "wanneer het moet."),
        sub=("On battery, when the screen is locked or while a chosen app is in front.",
             "Op batterij, bij een vergrendeld scherm of als een gekozen app vooraan staat."),
        build=lambda l: desktop(l, settings_window(l, "cond", form_cond(l), 360, 62))),
    "06_algemeen": dict(
        head=("Your shortcut.", "Your menu bar icon."), head_nl=("Jouw sneltoets.", "Jouw menubalk-icoon."),
        sub=("Toggle anywhere with ⌃⌥⌘J, open at login and pick from nine icons. No data collected.",
             "Overal aan/uit met ⌃⌥⌘J, open bij inloggen en kies uit negen iconen. Verzamelt geen gegevens."),
        build=lambda l: desktop(l, settings_window(l, "gen", form_gen(l), 360, 62))),
}

BRAND_BG = """
background:
  radial-gradient(1100px 700px at 12% 0%, rgba(124,108,255,.55), transparent 60%),
  radial-gradient(900px 700px at 100% 100%, rgba(46,211,166,.16), transparent 60%),
  radial-gradient(800px 600px at 95% 10%, rgba(255,122,92,.18), transparent 60%),
  linear-gradient(160deg, #262063 0%, #16142B 60%, #100F1F 100%);
"""
GRID = "background-image: linear-gradient(rgba(255,255,255,.045) 1px, transparent 1px), linear-gradient(90deg, rgba(255,255,255,.045) 1px, transparent 1px); background-size: 34px 34px;"
GRAD_TEXT = "background: linear-gradient(100deg, #A49BFF 10%, #C98BFF 55%, #FF9A80 95%); -webkit-background-clip: text; background-clip: text; color: transparent;"

def macbook(screen_html, x, y, w):
    s = w / 1280
    h = 800 * s
    return f'''<div style="position:absolute;left:{x-16}px;top:{y-16}px;width:{w+32}px;height:{h+30}px;background:#0E0E12;border-radius:26px 26px 6px 6px;box-shadow:0 0 0 2px #3a3a44, 0 40px 90px rgba(0,0,0,.55)"></div>
      <div style="position:absolute;left:{x + w/2 - 70}px;top:{y-16}px;width:140px;height:16px;background:#0E0E12;border-radius:0 0 9px 9px;z-index:2"></div>
      <div style="position:absolute;left:{x}px;top:{y}px;width:{w}px;height:{h}px;overflow:hidden;border-radius:6px 6px 0 0">
        <div style="transform:scale({s});transform-origin:0 0;position:relative;width:1280px;height:800px">{screen_html}</div></div>
      <div style="position:absolute;left:{x - 120}px;top:{y + h + 14}px;width:{w + 240}px;height:20px;border-radius:0 0 18px 18px;background:linear-gradient(#D5D6DC,#A9AAB2 70%,#7d7e86)"></div>
      <div style="position:absolute;left:{x + w/2 - 90}px;top:{y + h + 14}px;width:180px;height:8px;border-radius:0 0 10px 10px;background:#9c9da5"></div>'''

def page(body, w, h):
    return f'''<!DOCTYPE html><html><head><meta charset="utf-8"><style>{FONTS}{MAC_CSS}
      html,body{{width:{w}px;height:{h}px;overflow:hidden}}
      .bg{{position:absolute;inset:0;{BRAND_BG}}} .gridbg{{position:absolute;inset:0;{GRID}; mask-image: radial-gradient(circle at 50% 30%, black, transparent 75%)}}
      .h1{{font-family:'Bricolage';font-weight:800;letter-spacing:-1.5px;color:#fff;line-height:1.02}}
      .h1 em{{font-style:normal;{GRAD_TEXT}}}
      .subl{{font-family:'Figtree';color:#CFCBF5;}}
    </style></head><body><div class="bg"></div><div class="gridbg"></div>{body}</body></html>'''

def mac_shot(key, lang):
    s = SCREENS[key]
    h1, h2 = s["head_nl"] if lang == "nl" else s["head"]
    sub = t(lang, *s["sub"])
    body = f'''<div style="position:absolute;top:58px;left:0;right:0;text-align:center">
        <div class="h1" style="font-size:62px">{h1} <em>{h2}</em></div>
        <div class="subl" style="font-size:23px;margin-top:16px">{sub}</div></div>
      {macbook(s["build"](lang), 220, 232, 1000)}'''
    return page(body, 1440, 900)

def marketing(lang, w, h):
    # w,h in CSS-px; alles schaalt mee met de hoogte (u = 1% van de hoogte)
    u = h / 100
    ratio = w / h
    panel_scale = (h * 0.62) / 470
    text_w = w * (0.5 if ratio > 1.6 else 0.52)
    h1a, h1b = t(lang, "Your Mac stays awake.", "Je Mac blijft wakker."), t(lang, "You stay active.", "Jij blijft actief.")
    sub = t(lang, "Invisible or with mouse movement. With timers, schedules and smart pauses.",
            "Onzichtbaar of met muisbeweging. Met timers, planning en slimme pauzes.")
    pills = [t(lang, "Free", "Gratis"), t(lang, "No tracking", "Geen tracking"), t(lang, "Menu bar", "Menubalk")]
    pill = "".join(f'<span style="display:inline-block;padding:{0.9*u}px {2*u}px;border-radius:{3*u}px;background:rgba(255,255,255,.1);box-shadow:inset 0 0 0 1px rgba(255,255,255,.14);margin-right:{1.2*u}px">{p}</span>' for p in pills)
    body = f'''<div style="position:absolute;left:{w*0.06}px;top:0;bottom:0;width:{text_w}px;display:flex;flex-direction:column;justify-content:center">
        <div style="display:flex;align-items:center;gap:{2*u}px"><img src="{ICON}" style="width:{11*u}px;height:{11*u}px">
          <span style="font-family:Bricolage;font-weight:800;color:#fff;font-size:{7*u}px">Jigglr</span></div>
        <div class="h1" style="font-size:{(9.5 if ratio < 2 else 10.5)*u}px;margin-top:{4*u}px">{h1a}<br><em>{h1b}</em></div>
        <div class="subl" style="font-size:{3.6*u}px;margin-top:{3*u}px;max-width:{text_w*0.92}px;line-height:1.35">{sub}</div>
        <div class="subl" style="font-size:{2.8*u}px;margin-top:{4*u}px;color:#fff;font-weight:600">{pill}</div></div>
      <div style="position:absolute;right:{w*0.07}px;top:50%;transform:translateY(-50%) scale({panel_scale});transform-origin:right center">
        <div class="mac" style="position:relative;width:320px;height:470px">{menu_panel(lang, 0, 0)}</div></div>
      <div style="position:absolute;right:{w*0.07 + 320*panel_scale*0.75}px;bottom:{5*u}px;width:{22*u}px;height:{22*u}px;border-radius:50%;box-shadow:0 0 0 {0.3*u}px rgba(164,155,255,.5), 0 0 0 {4*u}px rgba(164,155,255,.08);display:flex;align-items:center;justify-content:center;opacity:.9">{ic_cursor(9*u, "#A49BFF")}</div>'''
    return page(body, w, h).replace('<style>', '<style>.panel{background:rgba(250,249,255,.97)}', 1)
