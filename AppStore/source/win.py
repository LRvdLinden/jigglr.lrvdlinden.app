from ui import *
from mac import BRAND_BG, GRID, GRAD_TEXT

ACC = "#5F50E6"
WB = "#005FB8"  # Windows 11-accent voor standaardbediening

WIN_CSS = """
* { box-sizing: border-box; margin: 0; padding: 0; }
.w { font-family: 'Inter', sans-serif; font-size: 12px; color: #1b1b1b; -webkit-font-smoothing: antialiased; }
.wscreen { position: absolute; left: 0; top: 0; width: 1366px; height: 768px; overflow: hidden;
  background:
    radial-gradient(700px 500px at 30% 30%, #B7AEFF 0%, transparent 65%),
    radial-gradient(700px 500px at 80% 70%, #9FD4FF 0%, transparent 60%),
    linear-gradient(135deg, #DCD7FF, #EAF2FF); }
.taskbar { position: absolute; left: 0; right: 0; bottom: 0; height: 48px; background: rgba(243,243,243,.86); backdrop-filter: blur(30px);
  border-top: 1px solid rgba(0,0,0,.08); display: flex; align-items: center; }
.tb-center { position: absolute; left: 50%; transform: translateX(-50%); display: flex; gap: 6px; align-items: center; }
.tb-app { width: 40px; height: 40px; border-radius: 5px; display: flex; align-items: center; justify-content: center; }
.tb-sq { width: 24px; height: 24px; border-radius: 5px; }
.tb-right { margin-left: auto; display: flex; align-items: center; gap: 4px; padding-right: 10px; font-size: 12px; }
.tb-right .tray { width: 32px; height: 40px; display: flex; align-items: center; justify-content: center; border-radius: 4px; }
.tb-right .tray.hl { background: rgba(0,0,0,.06); }
.clock { text-align: right; line-height: 1.35; padding: 0 8px; font-size: 12px; }
.wwin { position: absolute; background: #fff; border-radius: 8px; overflow: hidden; box-shadow: 0 0 0 1px rgba(0,0,0,.18), 0 20px 50px rgba(30,20,80,.35); }
.titlebar { height: 32px; display: flex; align-items: center; padding-left: 10px; gap: 8px; background: #F3F3F3; font-size: 12px; }
.titlebar .caps { margin-left: auto; display: flex; }
.titlebar .caps span { width: 46px; height: 32px; display: flex; align-items: center; justify-content: center; color: #333; }
.hdr { height: 58px; background: #F1EFFE; display: flex; align-items: center; padding: 6px 14px 0; gap: 8px; }
.dot { width: 12px; height: 12px; border-radius: 50%; background: #2EB85C; }
.status { font-weight: 700; font-size: 14px; flex: 1; }
.accbtn { background: #5F50E6; color: #fff; padding: 6px 14px; font-size: 12px; }
.tabsrow { display: flex; padding: 6px 4px 0; gap: 0; border-bottom: 1px solid #D9D9D9; background: #fff; }
.wtab { padding: 5px 16px; border: 1px solid #D9D9D9; border-bottom: none; margin-right: -1px; background: #F0F0F0; color: #333; border-radius: 3px 3px 0 0; margin-top: 2px; }
.wtab.sel { background: #fff; margin-top: 0; padding-bottom: 8px; margin-bottom: -1px; position: relative; z-index: 2; }
.pagec { padding: 8px 14px 14px; height: 505px; overflow: hidden; }
.sect { color: #5F50E6; font-weight: 700; font-size: 13.3px; margin: 14px 0 5px; }
.cb, .rb { display: flex; align-items: center; gap: 8px; margin: 4px 0 3px; }
.box { width: 14px; height: 14px; border-radius: 3px; border: 1px solid #8A8A8A; background: #fff; flex: none; display: flex; align-items: center; justify-content: center; }
.box.on { background: #005FB8; border-color: #005FB8; }
.ring { width: 14px; height: 14px; border-radius: 50%; border: 1px solid #8A8A8A; flex: none; background: #fff; }
.ring.on { border: 4px solid #005FB8; }
.hint { color: #6B6B78; margin: 0 0 6px 22px; line-height: 1.4; max-width: 460px; }
.hint.noind { margin-left: 0; }
.wrow { display: flex; align-items: center; gap: 8px; margin: 3px 0; }
.wrow .lbl { width: 108px; }
.combo, .num, .tbx { border: 1px solid #C8C8C8; border-bottom-color: #8a8a8a; border-radius: 4px; background: #fff; height: 24px; display: flex; align-items: center; padding: 0 6px; gap: 8px; justify-content: space-between; }
.wbtn { border: 1px solid #D0D0D0; border-radius: 4px; background: #FDFDFD; height: 24px; display: inline-flex; align-items: center; padding: 0 10px; white-space: nowrap; }
.lst { border: 1px solid #C8C8C8; background: #fff; width: 200px; height: 64px; }
.menu { position: absolute; width: 250px; background: #F9F9F9; border: 1px solid #CCCCCC; box-shadow: 2px 4px 14px rgba(0,0,0,.25); padding: 2px; font-size: 12px; }
.mi { display: flex; align-items: center; height: 24px; }
.mi .chk { width: 26px; display: flex; justify-content: center; }
.mi .tx { flex: 1; padding-left: 6px; }
.mi .sc { color: #6d6d6d; padding-right: 14px; }
.mi.dis { color: #6d6d6d; }
.mi.hl { background: #CCE8FF; outline: 1px solid #99D1FF; }
.msep { height: 1px; background: #D7D7D7; margin: 3px 2px 3px 30px; }
"""

def check(text, on=True, extra=""):
    tick = svg('<path d="M5 12.5l4.5 4.5L19 7.5" stroke="white" stroke-width="3"/>', 10, "#fff") if on else ""
    return f'<div class="cb"><span class="box{" on" if on else ""}">{tick}</span><span>{text}</span>{extra}</div>'

def radio(text, on):
    return f'<div class="rb"><span class="ring{" on" if on else ""}"></span><span>{text}</span></div>'

def hint(text, indent=True):
    return f'<div class="hint{"" if indent else " noind"}">{text}</div>'

def sect(text):
    return f'<div class="sect">{text}</div>'

def combo(v, w=180):
    return f'<span class="combo" style="width:{w}px">{v}{ic_chev_down(9, "#444")}</span>'

def num(v, w=70):
    return f'<span class="num" style="width:{w}px">{v}<span style="display:flex;flex-direction:column;font-size:7px;line-height:8px;color:#555">▲<br>▼</span></span>'

def wrow(label, *ctrls):
    lab = f'<span class="lbl">{label}</span>' if label else ""
    return f'<div class="wrow">{lab}{"".join(ctrls)}</div>'

TABS = [("General", "Algemeen"), ("Movement", "Beweging"), ("Schedule", "Planning"), ("Pause", "Pauzeren"), ("About", "Over")]

def settings(lang, active, content, x, y):
    tabs = "".join(f'<div class="wtab{" sel" if i == active else ""}">{t(lang, *tb)}</div>' for i, tb in enumerate(TABS))
    return f'''<div class="wwin" style="left:{x}px;top:{y}px;width:540px;transform:scale(1.13);transform-origin:top center">
      <div class="titlebar"><img src="{ICON}" style="width:16px;height:16px"><span>{t(lang, "Jigglr settings", "Jigglr-instellingen")}</span>
        <div class="caps"><span>—</span><span style="color:#bbb">☐</span><span>✕</span></div></div>
      <div class="hdr"><span class="dot"></span><span class="status">{t(lang, "Jigglr is on", "Jigglr staat aan")}  ·  1:59:58</span><span class="accbtn">{t(lang, "Turn off", "Uitzetten")}</span></div>
      <div class="tabsrow">{tabs}</div><div class="pagec">{content}</div></div>'''

def page_general(l):
    return (sect(t(l, "Keep awake", "Wakker houden"))
        + radio(t(l, "Invisible: only prevent sleep", "Onzichtbaar: alleen slaapstand voorkomen"), False)
        + hint(t(l, "Your cursor stays still. Windows won't sleep or lock, but chat apps may still show you as away.", "Je cursor blijft stil. Windows gaat niet slapen of vergrendelen, maar chat-apps kunnen je nog als afwezig tonen."))
        + radio(t(l, "Move the mouse now and then", "Af en toe de muis bewegen"), True)
        + hint(t(l, "Also keeps Teams, Slack and similar apps on 'available'. Set the pattern under Movement.", "Houdt ook Teams, Slack en dergelijke op 'beschikbaar'. Kies het patroon onder Beweging."))
        + check(t(l, "Keep the display on", "Scherm aan houden"), True)
        + check(t(l, "Turn on when Jigglr starts", "Aanzetten zodra Jigglr start"), False)
        + sect(t(l, "Startup", "Opstarten"))
        + hint(t(l, "Turn 'Jigglr' on under Windows Settings > Apps > Startup to start it when you sign in.", "Zet 'Jigglr' aan bij Windows-instellingen > Apps > Opstarten om hem bij het inloggen te starten."), False)
        + f'<span class="wbtn">{t(l, "Open startup apps", "Opstart-apps openen")}</span>'
        + sect(t(l, "Keyboard shortcut", "Sneltoets"))
        + check(t(l, "Turn on/off with a shortcut", "Aan/uit zetten met een sneltoets"), True)
        + wrow(t(l, "Shortcut:", "Sneltoets:"), '<span class="tbx" style="width:190px">Ctrl+Alt+J</span>', f'<span class="wbtn">{t(l, "Reset", "Standaard")}</span>')
        + hint(t(l, "Click the field and press a new combination with Ctrl or Alt.", "Klik in het veld en druk een nieuwe combinatie met Ctrl of Alt."), False)
        + sect(t(l, "Appearance", "Weergave"))
        + check(t(l, "Show remaining time in the tray tooltip", "Resterende tijd tonen bij het icoon"), True)
        + wrow(t(l, "Language:", "Taal:"), combo(t(l, "System", "Systeem"), 150)))

def page_move(l):
    return (sect("Timing")
        + wrow(t(l, "Every:", "Elke:"), num("60"), t(l, "seconds", "seconden"))
        + wrow(t(l, "First time after:", "Eerste keer na:"), num("0"), t(l, "seconds (0 = same as interval)", "seconden (0 = zelfde als interval)"))
        + check(t(l, "Only when I'm not using the mouse or keyboard", "Alleen als ik muis en toetsenbord niet gebruik"), True)
        + check(t(l, "Natural variation (timing and path vary slightly)", "Natuurlijke variatie (tijd en pad wisselen een beetje)"), True)
        + sect(t(l, "Movement", "Beweging"))
        + wrow(t(l, "Pattern:", "Patroon:"), combo(t(l, "Wander (like a hand)", "Dwalen (als een hand)")))
        + wrow(t(l, "Range:", "Bereik:"), combo(t(l, "Tiny (a few pixels)", "Heel klein (paar pixels)")))
        + check(t(l, "Move back to where the cursor was", "Terug naar waar de cursor stond"), True)
        + wrow(t(l, "Scroll:", "Scrollen:"), combo(t(l, "Up and down", "Op en neer")))
        + check(t(l, "Silent key press (F15)", "Stille toetsaanslag (F15)"), True)
        + hint(t(l, "F15 does nothing in apps, but counts as keyboard activity.", "F15 doet niets in apps, maar telt wel als toetsenbordactiviteit."))
        + sect(t(l, "Clicks", "Klikken"))
        + check(t(l, "Click at fixed positions after each movement", "Na elke beweging op vaste plekken klikken"), False)
        + wrow(None, '<span class="lst" style="height:70px"></span>', f'<span style="display:flex;flex-direction:column;gap:4px"><span class="wbtn">{t(l, "Add position (3 s)", "Plek toevoegen (3 s)")}</span><span class="wbtn">{t(l, "Remove", "Verwijderen")}</span></span>'))

def page_plan(l):
    days = t(l, "Mon Tue Wed Thu Fri Sat Sun", "ma di wo do vr za zo").split()
    tick = svg('<path d="M5 12.5l4.5 4.5L19 7.5" stroke="white" stroke-width="3"/>', 10, "#fff")
    dh = '<div style="display:flex;gap:10px;margin:4px 0 4px 16px">' + "".join(
        f'<div class="cb" style="margin:0"><span class="box{' on' if i < 5 else ''}">{tick if i < 5 else ''}</span>{d}</div>' for i, d in enumerate(days)) + "</div>"
    tm = lambda v: f'<span class="tbx" style="width:70px">{v}<span style="font-size:7px;line-height:8px;color:#555">▲<br>▼</span></span>'
    return (sect(t(l, "Stop automatically", "Automatisch stoppen"))
        + wrow(None, check(t(l, "Turn off every day at", "Elke dag uitzetten om"), True), tm("18:00"))
        + sect(t(l, "Schedule", "Planning"))
        + check(t(l, "Turn on automatically on these days", "Automatisch aanzetten op deze dagen"), True)
        + dh
        + wrow(t(l, "From:", "Van:"), tm("08:30"), t(l, "to", "tot"), tm("17:30"))
        + check(t(l, "Natural schedule (start and stop vary 1–5 minutes per day)", "Natuurlijke planning (start en stop wisselen 1–5 minuten per dag)"), True)
        + hint(t(l, "If you turn Jigglr off during a scheduled period, it stays off until the next one.", "Zet je Jigglr uit tijdens een gepland blok, dan blijft hij uit tot het volgende blok."), False))

def page_pause(l):
    applist = lambda: (wrow(None, f'<span class="combo" style="width:200px"> {ic_chev_down(9, "#444")}</span>', f'<span class="wbtn">{t(l, "Add", "Toevoegen")}</span>')
                       + wrow(None, '<span class="lst"></span>', f'<span class="wbtn" style="align-self:flex-start">{t(l, "Remove", "Verwijderen")}</span>'))
    return (sect(t(l, "Pause when", "Pauzeren als"))
        + check(t(l, "The screen is locked (Win + L)", "Het scherm vergrendeld is (Win + L)"), True)
        + check(t(l, "The laptop runs on battery", "De laptop op de batterij werkt"), False)
        + wrow(None, check(t(l, "The battery is below", "De batterij lager is dan"), True), num("20", 55), "%")
        + sect(t(l, "Only work when", "Alleen werken als"))
        + check(t(l, "An external display is connected", "Er een extern scherm is aangesloten"), False)
        + hint(t(l, "One of these apps is running:", "Een van deze apps draait:"), False) + applist()
        + sect(t(l, "Pause while in front", "Pauzeren als vooraan staat"))
        + hint(t(l, "For example a game or a video call where you don't want any movement.", "Bijvoorbeeld een game of videogesprek waarin je geen beweging wilt."), False) + applist())

def tray_menu(l, x, y):
    def mi(text, chk=False, sc="", dis=False, bold=False, hl=False, arrow=False):
        c = "✓" if chk else ""
        return (f'<div class="mi{" dis" if dis else ""}{" hl" if hl else ""}"><span class="chk">{c}</span>'
                f'<span class="tx" style="{"font-weight:700;color:#1b1b1b" if bold else ""}">{text}</span>'
                f'<span class="sc">{sc}{"›" if arrow else ""}</span></div>')
    sep = '<div class="msep"></div>'
    return (f'<div class="menu" style="left:{x}px;top:{y}px">'
        + mi(t(l, "Jigglr is on", "Jigglr staat aan"), dis=True, bold=True)
        + mi(t(l, "Time left: 1:59:58", "Nog: 1:59:58"), dis=True)
        + mi(t(l, "Turn off", "Uitzetten"), sc="Ctrl+Alt+J")
        + mi(t(l, "Turn on for", "Aanzetten voor"), arrow=True, hl=True) + sep
        + mi(t(l, "Move the mouse", "Muis bewegen"), chk=True)
        + mi(t(l, "Keep display on", "Scherm aan houden"), chk=True) + sep
        + mi(t(l, "Settings…", "Instellingen…")) + mi(t(l, "Donate ♥", "Doneren ♥")) + sep
        + mi(t(l, "Quit Jigglr", "Jigglr afsluiten")) + "</div>")

def submenu(l, x, y):
    items = t(l, "15 minutes|30 minutes|1 hour|2 hours|4 hours|8 hours", "15 minuten|30 minuten|1 uur|2 uur|4 uur|8 uur").split("|")
    rows = "".join(f'<div class="mi{" hl" if i == 3 else ""}"><span class="chk"></span><span class="tx">{s}</span></div>' for i, s in enumerate(items))
    return (f'<div class="menu" style="left:{x}px;top:{y}px;width:200px">{rows}<div class="msep"></div>'
            f'<div class="mi"><span class="chk"></span><span class="tx">{t(l, "Until the end of the day", "Tot het einde van de dag")}</span></div>'
            f'<div class="mi"><span class="chk"></span><span class="tx">{t(l, "Indefinitely", "Onbeperkt")}</span></div></div>')

def desktop(l, content, tray_hl=False):
    colors = ["#4C8DF6", "#F2B33D", "#36B37E", "#E5534B", "#8E6CEF"]
    apps = "".join(f'<div class="tb-app"><div class="tb-sq" style="background:{c}"></div></div>' for c in colors)
    clock = t(l, "9:41 AM<br>12/7/2026", "09:41<br>7-12-2026")
    return f'''<div class="wscreen w">{content}
      <div class="taskbar"><div class="tb-center"><div class="tb-app">{ic_search(20, "#333")}</div>{apps}</div>
        <div class="tb-right"><span class="tray">{svg('<path d="M6 15l6-6 6 6"/>', 14, "#333")}</span>
          <span class="tray{" hl" if tray_hl else ""}"><img src="{ICON}" style="width:18px;height:18px"></span>
          <span class="tray">{ic_wifi(17, "#333")}</span><span class="tray">{ic_speaker(17, "#333")}</span><span class="tray">{ic_battery(22, "#333")}</span>
          <span class="clock">{clock}</span></div></div></div>'''

SCREENS = {
    "01_systeemvak": dict(head=(("Your PC stays awake.", "Right from the tray."), ("Je pc blijft wakker.", "Gewoon vanuit het systeemvak.")),
        sub=("Left-click the icon to switch on or off. Right-click for timers and settings.",
             "Klik op het icoon om aan of uit te zetten. Rechtsklik voor timers en instellingen."),
        build=lambda l: desktop(l, '<div style="position:absolute;right:120px;bottom:52px;width:653px;height:272px;transform:scale(1.4);transform-origin:bottom right">' + tray_menu(l, 400, 0) + submenu(l, 203, 72) + '</div>', True)),
    "02_algemeen": dict(head=(("Invisible", "or move the mouse."), ("Onzichtbaar", "of de muis bewegen.")),
        sub=("Keeps Teams, Slack and similar apps on available. No administrator rights needed.",
             "Houdt Teams, Slack en dergelijke op beschikbaar. Geen beheerdersrechten nodig."),
        build=lambda l: desktop(l, settings(l, 0, page_general(l), 413, 14))),
    "03_beweging": dict(head=(("Movement", "exactly your way."), ("Beweging", "precies zoals jij wilt.")),
        sub=("Small nudge, circle, zigzag or wander. Optional scrolling, clicks and a silent key press.",
             "Klein duwtje, cirkel, zigzag of dwalen. Optioneel scrollen, klikken en een stille toetsaanslag."),
        build=lambda l: desktop(l, settings(l, 1, page_move(l), 413, 14))),
    "04_planning": dict(head=(("On automatically", "during work hours."), ("Vanzelf aan", "tijdens je werkuren.")),
        sub=("Pick your days and hours, plus a daily stop time. Natural times vary 1 to 5 minutes.",
             "Kies je dagen en tijden en een dagelijkse stoptijd. Natuurlijke tijden wisselen 1 tot 5 minuten."),
        build=lambda l: desktop(l, settings(l, 2, page_plan(l), 413, 14))),
    "05_pauzeren": dict(head=(("Pauses", "when it should."), ("Pauzeert slim", "wanneer het moet.")),
        sub=("When the screen is locked, on battery or while a game or video call is in front.",
             "Bij een vergrendeld scherm, op batterij of als een game of videogesprek vooraan staat."),
        build=lambda l: desktop(l, settings(l, 3, page_pause(l), 413, 14))),
}

def page(body, w, h):
    return f'''<!DOCTYPE html><html><head><meta charset="utf-8"><style>{FONTS}{WIN_CSS}
      html,body{{width:{w}px;height:{h}px;overflow:hidden;position:relative}}
      .bg{{position:absolute;inset:0;{BRAND_BG}}} .gridbg{{position:absolute;inset:0;{GRID};mask-image:radial-gradient(circle at 50% 30%, black, transparent 75%)}}
      .h1{{font-family:'Bricolage';font-weight:800;letter-spacing:-1.5px;color:#fff;line-height:1.02}} .h1 em{{font-style:normal;{GRAD_TEXT}}}
      .subl{{font-family:'Figtree';color:#CFCBF5}}</style></head><body><div class="bg"></div><div class="gridbg"></div>{body}</body></html>'''

def monitor(screen, x, y, w):
    s = w / 1366; h = 768 * s
    return f'''<div style="position:absolute;left:{x + w/2 - 70}px;top:{y + h + 10}px;width:140px;height:70px;background:linear-gradient(#55566a,#2c2d3a)"></div>
      <div style="position:absolute;left:{x + w/2 - 170}px;top:{y + h + 76}px;width:340px;height:14px;border-radius:7px;background:#3a3b4a"></div>
      <div style="position:absolute;left:{x-12}px;top:{y-12}px;width:{w+24}px;height:{h+24}px;border-radius:14px;background:#111218;box-shadow:0 0 0 1.5px #3a3a44,0 40px 90px rgba(0,0,0,.55)"></div>
      <div style="position:absolute;left:{x}px;top:{y}px;width:{w}px;height:{h}px;overflow:hidden;border-radius:3px">
        <div style="transform:scale({s});transform-origin:0 0;position:relative;width:1366px;height:768px">{screen}</div></div>'''

def win_shot(key, lang):
    s = SCREENS[key]
    h1, h2 = s["head"][1] if lang == "nl" else s["head"][0]
    body = f'''<div style="position:absolute;top:48px;left:0;right:0;text-align:center">
        <div class="h1" style="font-size:66px">{h1} <em>{h2}</em></div>
        <div class="subl" style="font-size:24px;margin-top:16px">{t(lang, *s["sub"])}</div></div>
      {monitor(s["build"](lang), 380, 232, 1160)}'''
    return page(body, 1920, 1080)

# ---------- Store-logo's / art ----------
def logo_page(kind, w, h, lang="nl"):
    u = min(w, h) / 100
    if kind == "box":       # 1:1 productlogo: alleen het icoon
        body = f'<div style="position:absolute;inset:0;background:linear-gradient(160deg,#F1EFFE,#DCD7FF);display:flex;align-items:center;justify-content:center"><img src="{ICON}" style="width:{78*u}px"></div>'
        return page(body, w, h)
    if kind == "poster":    # 2:3 poster art met naam
        body = f'''<div style="position:absolute;inset:0;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:{6*u}px">
          <img src="{ICON}" style="width:{62*u}px;filter:drop-shadow(0 {3*u}px {8*u}px rgba(0,0,0,.4))">
          <div class="h1" style="font-size:{22*u}px">Jigglr</div>
          <div class="subl" style="font-size:{6.4*u}px;text-align:center;max-width:{86*u}px;line-height:1.3">{t(lang, "Keeps your PC awake", "Houdt je pc wakker")}</div></div>'''
        return page(body, w, h)
    # 16:9 super hero art: geen tekst, beeld links/midden
    body = f'''<div style="position:absolute;left:50%;top:44%;transform:translate(-50%,-50%);width:{60*u}px;height:{60*u}px;border-radius:50%;
          box-shadow:0 0 0 {0.5*u}px rgba(164,155,255,.45),0 0 0 {9*u}px rgba(164,155,255,.07),0 0 0 {18*u}px rgba(164,155,255,.04)"></div>
        <img src="{ICON}" style="position:absolute;left:50%;top:44%;transform:translate(-50%,-50%);width:{38*u}px;filter:drop-shadow(0 {3*u}px {8*u}px rgba(0,0,0,.45))">'''
    return page(body, w, h)
