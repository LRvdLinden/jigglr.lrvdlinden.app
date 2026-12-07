# Gedeelde HTML/CSS-bouwstenen voor de Jigglr-storeafbeeldingen (getrouwe namaak van de echte UI).
import os

ASSETS = os.path.join(os.path.dirname(os.path.abspath(__file__)), "assets")
ICON = "file://" + os.path.join(ASSETS, "icon.png")

FONTS = f"""
@font-face {{ font-family: 'Bricolage'; src: url('file://{ASSETS}/bricolage.woff2') format('woff2'); font-weight: 200 800; }}
@font-face {{ font-family: 'Figtree'; src: url('file://{ASSETS}/figtree.woff2') format('woff2'); font-weight: 300 900; }}
"""

# ---------- iconen (eenvoudige lijn-iconen, geen SF Symbols) ----------
def svg(body, size=16, color="currentColor", sw=1.8, fill="none", vb=24):
    return (f'<svg width="{size}" height="{size}" viewBox="0 0 {vb} {vb}" fill="{fill}" stroke="{color}" '
            f'stroke-width="{sw}" stroke-linecap="round" stroke-linejoin="round" style="flex:none">{body}</svg>')

PTR = '<path d="M5 2.5 L5 19 L9.3 15 L12.2 21.3 L14.8 20.2 L12 14 L17.8 13.6 Z" fill="{c}" stroke="none"/>'

def ic_cursor(size=16, color="currentColor"):
    return svg(PTR.format(c=color), size, color)

def ic_rays(size=16, color="currentColor"):
    return svg('<g transform="translate(6.5 4.5) scale(.8)">' + PTR.format(c=color) + '</g>'
               + '<path d="M2.6 8.2 A7.5 7.5 0 0 1 8.2 2.6"/><path d="M5.4 8.8 A4 4 0 0 1 8.8 5.4"/>', size, color, 1.7)

def ic_motion(size=16, color="currentColor"):
    return svg('<g transform="translate(8 3) scale(.85)">' + PTR.format(c=color) + '</g>'
               + '<path d="M2.5 8h4.5M2 12h5M3.5 16h4"/>', size, color)

def ic_calendar(size=16, color="currentColor"):
    return svg('<rect x="3" y="5" width="14" height="14" rx="2.5"/><path d="M3 9.5h14M7 3v4M13 3v4"/>'
               '<circle cx="17.5" cy="17.5" r="4.5" fill="white"/><path d="M17.5 15.4v2.3l1.5 1"/>', size, color)

def ic_switch(size=16, color="currentColor"):
    return svg('<rect x="3" y="4" width="18" height="7" rx="3.5"/><circle cx="17.5" cy="7.5" r="2" fill="' + color + '"/>'
               '<rect x="3" y="13" width="18" height="7" rx="3.5"/><circle cx="6.5" cy="16.5" r="2"/>', size, color)

def ic_gear(size=16, color="currentColor"):
    return svg('<circle cx="12" cy="12" r="3.2"/><path d="M12 2.8v2.4M12 18.8v2.4M2.8 12h2.4M18.8 12h2.4M5.5 5.5l1.7 1.7M16.8 16.8l1.7 1.7M5.5 18.5l1.7-1.7M16.8 7.2l1.7-1.7"/>'
               '<circle cx="12" cy="12" r="7"/>', size, color)

def ic_power(size=16, color="currentColor"):
    return svg('<path d="M12 3v8"/><path d="M6.4 6.6a8 8 0 1 0 11.2 0"/>', size, color)

def ic_stop(size=14, color="currentColor"):
    return svg('<rect x="6" y="6" width="12" height="12" rx="2" fill="' + color + '" stroke="none"/>', size, color)

def ic_check_circle(size=20, color="#5F50E6"):
    return svg(f'<circle cx="12" cy="12" r="10" fill="{color}" stroke="none"/><path d="M7.5 12.3l3 3 6-6.3" stroke="white" stroke-width="2.2"/>', size, color)

def ic_circle(size=20, color="#A1A1AA"):
    return svg('<circle cx="12" cy="12" r="9.5"/>', size, color, 1.5)

def ic_eye_slash(size=22, color="currentColor"):
    return svg('<path d="M2.5 12s3.5-6.5 9.5-6.5S21.5 12 21.5 12s-3.5 6.5-9.5 6.5S2.5 12 2.5 12z"/><circle cx="12" cy="12" r="3"/><path d="M4 4l16 16"/>', size, color)

def ic_plus(size=13, color="currentColor"):
    return svg('<path d="M12 5v14M5 12h14"/>', size, color, 2.2)

def ic_info(size=16, color="currentColor"):
    return svg('<circle cx="12" cy="12" r="9"/><path d="M12 11v6M12 7.5v.2"/>', size, color)

def ic_keyboard(size=16, color="currentColor"):
    return svg('<rect x="2.5" y="6" width="19" height="12" rx="2"/><path d="M6 10h.01M9.5 10h.01M13 10h.01M16.5 10h.01M7.5 14h9"/>', size, color)

def ic_timer(size=16, color="currentColor"):
    return svg('<circle cx="12" cy="13" r="8"/><path d="M12 9v4l2.5 2M9.5 2.5h5"/>', size, color)

def ic_menubar(size=16, color="currentColor"):
    return svg('<rect x="3" y="4" width="18" height="16" rx="2.5"/><path d="M3 8.5h18"/><path d="M12 18v-6M9.5 14.5 12 12l2.5 2.5"/>', size, color)

def ic_heart(size=16, color="currentColor"):
    return svg('<path d="M12 20s-7.5-4.6-7.5-10A4.3 4.3 0 0 1 12 7.4 4.3 4.3 0 0 1 19.5 10c0 5.4-7.5 10-7.5 10z"/>', size, color)

def ic_hand(size=16, color="currentColor"):
    return svg('<path d="M12 3l7 3v5.5c0 4.4-3 8-7 9.5-4-1.5-7-5.1-7-9.5V6z"/>', size, color)

def ic_question(size=16, color="currentColor"):
    return svg('<circle cx="12" cy="12" r="9"/><path d="M9.6 9.4a2.5 2.5 0 1 1 3.4 2.4c-.6.3-1 .8-1 1.5v.7M12 17v.2"/>', size, color)

def ic_sparkles(size=16, color="currentColor"):
    return svg('<path d="M10 3l1.8 5.2L17 10l-5.2 1.8L10 17l-1.8-5.2L3 10l5.2-1.8z"/><path d="M18 14l.8 2.2L21 17l-2.2.8L18 20l-.8-2.2L15 17l2.2-.8z"/>', size, color)

def ic_wave(size=16, color="currentColor"):
    return svg('<path d="M2 12h3l2.5-6 4 13 3.5-10 2 3h5"/>', size, color)

def ic_cup(size=16, color="currentColor"):
    return svg('<path d="M4 9h12v5a5 5 0 0 1-5 5H9a5 5 0 0 1-5-5z"/><path d="M16 10.5h1.5a2.5 2.5 0 0 1 0 5H16M3 21h15"/>', size, color)

def ic_sun(size=16, color="currentColor"):
    return svg('<circle cx="12" cy="12" r="4"/><path d="M12 2v2.5M12 19.5V22M2 12h2.5M19.5 12H22M4.9 4.9l1.8 1.8M17.3 17.3l1.8 1.8M4.9 19.1l1.8-1.8M17.3 6.7l1.8-1.8"/>', size, color)

def ic_moon(size=16, color="currentColor"):
    return svg('<path d="M20 14.5A8 8 0 0 1 9.5 4a8 8 0 1 0 10.5 10.5z"/>', size, color)

def ic_bolt(size=16, color="currentColor"):
    return svg('<path d="M13 2.5 4.5 13.5H12l-1 8 8.5-11H12z"/>', size, color)

def ic_eye(size=16, color="currentColor"):
    return svg('<path d="M2.5 12s3.5-6.5 9.5-6.5S21.5 12 21.5 12s-3.5 6.5-9.5 6.5S2.5 12 2.5 12z"/><circle cx="12" cy="12" r="3"/>', size, color)

def ic_mouse(size=16, color="currentColor"):
    return svg('<rect x="6" y="3" width="12" height="18" rx="6"/><path d="M12 7v3"/>', size, color)

def ic_wifi(size=16, color="currentColor"):
    return svg('<path d="M2.5 9a14 14 0 0 1 19 0M5.5 12.3a9.5 9.5 0 0 1 13 0M8.6 15.5a5 5 0 0 1 6.8 0"/><circle cx="12" cy="18.6" r="1" fill="' + color + '"/>', size, color)

def ic_battery(size=22, color="currentColor"):
    return svg('<rect x="2" y="7.5" width="17.5" height="9" rx="2.5"/><rect x="4" y="9.5" width="13.5" height="5" rx="1" fill="' + color + '" stroke="none"/><path d="M21.5 10.5v3"/>', size, color, 1.4)

def ic_search(size=16, color="currentColor"):
    return svg('<circle cx="11" cy="11" r="6.5"/><path d="M16 16l4.5 4.5"/>', size, color)

def ic_chevrons(size=10, color="currentColor"):
    return svg('<path d="M8 9.5 12 5.5l4 4M8 14.5l4 4 4-4"/>', size, color, 2.4)

def ic_chev_down(size=10, color="currentColor"):
    return svg('<path d="M6 9l6 6 6-6"/>', size, color, 2.4)

def ic_chev_right(size=10, color="currentColor"):
    return svg('<path d="M9 6l6 6-6 6"/>', size, color, 2)

def ic_speaker(size=16, color="currentColor"):
    return svg('<path d="M4 9.5h3.5L12 5.5v13l-4.5-4H4z"/><path d="M15.5 9a4 4 0 0 1 0 6M18 6.5a7.5 7.5 0 0 1 0 11"/>', size, color)


def t(lang, en, nl):
    return nl if lang == "nl" else en
