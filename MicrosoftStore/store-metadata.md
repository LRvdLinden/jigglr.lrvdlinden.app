# Jigglr: Mouse Mover: Microsoft Store-metadata (alle velden)

Klaar om te plakken in Partner Center, veld voor veld, in het Nederlands en Engels. Store ID **9N398BQ3X4MV** · uitgever **Appster.nu** · pakket `Jigglr-1.0.0.0-store.msix` (MSIX, Windows Desktop, minimaal Windows 10 1903 / 10.0.18362.0).
Veldnamen staan zoals Partner Center ze in het Engels toont, met de Nederlandse naam erachter. Losse tekstbestanden per veld staan in `metadata/listings/<taal>/` en `metadata/certification/`.

---

## 1. Pricing and availability (Prijzen en beschikbaarheid)
| Veld | Waarde |
|---|---|
| Markets (Markten) | Alle markten, inclusief toekomstige markten |
| Visibility (Zichtbaarheid) | Public audience: "Make this product available and discoverable in the Store" |
| Schedule (Planning) | Release as soon as possible (direct na certificering) |
| Base price (Basisprijs) | **Free** (Gratis) |
| Free trial (Gratis proefversie) | No free trial |
| Sale pricing (Aanbiedingen) | Geen |
| Organizational licensing | Standaard laten (aan) |

## 2. Properties (Eigenschappen)
| Veld | Waarde |
|---|---|
| Category (Categorie) | **Productivity** (Productiviteit) |
| Subcategory (Subcategorie) | (geen) |
| Privacy policy URL | https://jigglr.lrvdlinden.app/privacy/ |
| Website | https://jigglr.lrvdlinden.app |
| Support contact info | hallo@pixelforges.nl |
| Game settings | n.v.t. (geen game) |

**Product declarations (Productverklaringen)**
| Verklaring | Aanvinken? |
|---|---|
| This product accesses, collects, or transmits personal information | **Nee** |
| This product has been tested to meet accessibility guidelines | Nee |
| Customers can install this product to alternate drives or removable storage | **Ja** |
| Windows can include this product's data in automatic backups to OneDrive | **Ja** |
| This product supports pen and ink input | Nee |
| This product depends on non-Microsoft drivers or NT services | Nee |
| This product allows users to make purchases, but does not use the Microsoft Store commerce system | **Nee** (geen aankopen; de donatielink is vrijwillig en ontgrendelt niets) |
| This product has been tested to run on Windows 10 in S mode | Nee |

**System requirements (Systeemvereisten)**
| Hardware | Minimum | Recommended |
|---|---|---|
| Touch screen, Camera, NFC, Bluetooth LE, Microphone | – | – |
| Keyboard | ✓ | ✓ |
| Mouse | ✓ | ✓ |
| Memory, DirectX, Video memory | (leeg) | (leeg) |

## 3. Age ratings (Leeftijdsclassificaties, IARC-vragenlijst)
| Vraag | Antwoord |
|---|---|
| Category / type app | **All Other App Types** (hulpprogramma), geen game, geen browser |
| Does the app allow users to interact or exchange content? | No |
| Does the app share the user's current physical location? | No |
| Does the app allow purchases of digital goods? | No |
| Does the app contain unrestricted internet access (browser/search)? | No |
| Violence, fear, sexuality, language, controlled substances, gambling | Alle vragen: **No** |
| E-mail voor het IARC-certificaat | hallo@pixelforges.nl |

Verwacht resultaat: **IARC 3+ / PEGI 3 / ESRB Everyone**.

## 4. Packages (Pakketten)
| Veld | Waarde |
|---|---|
| Package | `Jigglr-1.0.0.0-store.msix` |
| Device families | Alleen **Windows 10/11 Desktop** |
| Let Microsoft decide whether to make this app available to future device families | Uit |

## 5. Submission options (Inzendingsopties)
| Veld | Waarde |
|---|---|
| Publishing hold options | Publish this submission as soon as it passes certification |


**Notes for certification (Opmerkingen voor certificering, Engels)**
```
Jigglr is a system tray utility that keeps the PC awake. It has no main window: after launch, its icon appears in the notification area (bottom right, possibly behind the ^ arrow). On first launch a short welcome window is shown.
How to test: left-click the tray icon to switch Jigglr on or off. Right-click opens the menu with "Turn on for" (timers), "Move the mouse", "Keep display on", "Settings…", "Donate" and "Quit Jigglr". Settings has the tabs General, Movement, Schedule, Pause and About. Global shortcut: Ctrl+Alt+J.
"Move the mouse" moves the cursor a few pixels at the chosen interval (default 60 seconds); the invisible mode only prevents sleep via SetThreadExecutionState.
No account or sign-in is needed. No in-app purchases or ads. "Donate" opens the developer's website in the browser; it unlocks nothing. The app collects no data and makes no network calls of its own.
```

**Restricted capabilities: why do you need runFullTrust? (Engels)**
```
Jigglr is a Win32 desktop app (.NET Framework 4.8, WinForms) packaged with the Desktop Bridge. runFullTrust is required to run as a full-trust desktop process so it can call SetThreadExecutionState (prevent sleep), SendInput (optional, user-enabled small mouse movements, scrolls, clicks and an F15 key press) and RegisterHotKey (global shortcut). It does not collect data or access the network except opening links the user clicks.
```

## 6. Store listing: Nederlands (nl-NL)

**Product name (Productnaam)**
```
Jigglr: Mouse Mover
```
**Description (Beschrijving)** (max. 10.000 tekens)
```
Jigglr houdt je pc wakker en je status actief, gewoon vanuit het systeemvak.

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

Jigglr is gratis. Ook beschikbaar voor de Mac.
```
**What's new in this version (Wat is er nieuw)** (max. 1.500)
```
Eerste versie van Jigglr voor Windows.
```
**Product features (Productfuncties)** (max. 20, elk max. 200)
1. Voorkomt slaapstand en vergrendeling
2. Beweegt optioneel de muis
3. Houdt Teams en Slack op beschikbaar
4. Patronen: duwtje, cirkel, zigzag of dwalen
5. Optioneel scrollen, klikken en stille toetsaanslag
6. Timers van 15 minuten tot 8 uur
7. Planning per weekdag
8. Pauzeert bij vergrendeld scherm of batterij
9. Pauzeert als een gekozen app vooraan staat
10. Globale sneltoets Ctrl + Alt + J
11. Start automatisch bij inloggen
12. Geen beheerdersrechten nodig
13. Gratis, geen advertenties, geen tracking

**Screenshots (desktop) + captions (bijschriften)**
| # | Bestand | Bijschrift |
|---|---|---|
| 1 | `screenshots/nl-NL/01_systeemvak_3840x2160.png` | Klik op het icoon in het systeemvak om aan of uit te zetten. Rechtsklik voor timers en instellingen. |
| 2 | `screenshots/nl-NL/02_algemeen_3840x2160.png` | Onzichtbaar wakker houden of af en toe de muis bewegen. Geen beheerdersrechten nodig. |
| 3 | `screenshots/nl-NL/03_beweging_3840x2160.png` | Kies patroon, bereik en ritme, met optioneel scrollen, klikken en een stille toetsaanslag. |
| 4 | `screenshots/nl-NL/04_planning_3840x2160.png` | Automatisch aan op je werkdagen en -tijden, met een dagelijkse stoptijd. |
| 5 | `screenshots/nl-NL/05_pauzeren_3840x2160.png` | Pauzeert bij een vergrendeld scherm, op batterij of als een gekozen app vooraan staat. |

**Store logos**: 1:1 box art `store-art/box-art-1x1_2160x2160.png` · 2:3 poster art `store-art/nl-NL/poster-art-2x3_1440x2160.png` · 1:1 app tile icon `store-art/store-logo-1x1_300x300.png` · 16:9 super hero art `store-art/super-hero-art-16x9_3840x2160.png`
**Trailers**: geen

**Supplemental fields (Aanvullende velden)**
| Veld | Waarde |
|---|---|
| Short title (Korte titel) | Jigglr |
| Sort title (Sorteertitel) | Jigglr |
| Voice title (Spraaktitel) | Jigglr |
| Short description (Korte beschrijving) | Houd je pc wakker en je status op beschikbaar, vanuit het systeemvak. Onzichtbaar of met een kleine muisbeweging, met timers, planning en slimme pauzes. |
| Additional system requirements: Minimum hardware | Toetsenbord en muis of touchpad |
| Additional system requirements: Recommended hardware | Toetsenbord en muis of touchpad |

**Search terms (Zoektermen)** (max. 7)
1. mouse jiggler
2. muis bewegen
3. wakker houden
4. anti slaap
5. teams beschikbaar
6. caffeine
7. keep awake

**Additional information (Aanvullende informatie)**
| Veld | Waarde |
|---|---|
| Copyright and trademark info | © 2026 LRvdLinden |
| Additional license terms | (leeg laten: standaard Microsoft-licentievoorwaarden) |
| Developed by (Ontwikkeld door) | LRvdLinden |

## 7. Store listing: English (en-US)

**Product name (Productnaam)**
```
Jigglr: Mouse Mover
```
**Description (Beschrijving)** (max. 10.000 tekens)
```
Jigglr keeps your PC awake and your status active, right from the system tray.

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

Jigglr is free. Also available for Mac.
```
**What's new in this version (Wat is er nieuw)** (max. 1.500)
```
First release of Jigglr for Windows.
```
**Product features (Productfuncties)** (max. 20, elk max. 200)
1. Prevents sleep and screen lock
2. Optionally moves the mouse
3. Keeps Teams and Slack on available
4. Patterns: nudge, circle, zigzag or wander
5. Optional scrolling, clicks and silent key press
6. Timers from 15 minutes to 8 hours
7. Weekday schedule
8. Pauses when locked or on battery
9. Pauses while a chosen app is in front
10. Global shortcut Ctrl + Alt + J
11. Starts automatically at sign-in
12. No administrator rights needed
13. Free, no ads, no tracking

**Screenshots (desktop) + captions (bijschriften)**
| # | Bestand | Bijschrift |
|---|---|---|
| 1 | `screenshots/en-US/01_systeemvak_3840x2160.png` | Click the tray icon to switch on or off. Right-click for timers and settings. |
| 2 | `screenshots/en-US/02_algemeen_3840x2160.png` | Keep awake invisibly or move the mouse now and then. No administrator rights needed. |
| 3 | `screenshots/en-US/03_beweging_3840x2160.png` | Choose pattern, range and rhythm, with optional scrolling, clicks and a silent key press. |
| 4 | `screenshots/en-US/04_planning_3840x2160.png` | Turns on automatically during your work days and hours, with a daily stop time. |
| 5 | `screenshots/en-US/05_pauzeren_3840x2160.png` | Pauses when the screen is locked, on battery or while a chosen app is in front. |

**Store logos**: 1:1 box art `store-art/box-art-1x1_2160x2160.png` · 2:3 poster art `store-art/en-US/poster-art-2x3_1440x2160.png` · 1:1 app tile icon `store-art/store-logo-1x1_300x300.png` · 16:9 super hero art `store-art/super-hero-art-16x9_3840x2160.png`
**Trailers**: geen

**Supplemental fields (Aanvullende velden)**
| Veld | Waarde |
|---|---|
| Short title (Korte titel) | Jigglr |
| Sort title (Sorteertitel) | Jigglr |
| Voice title (Spraaktitel) | Jigglr |
| Short description (Korte beschrijving) | Keep your PC awake and your status available, from the system tray. Invisibly or with a tiny mouse movement, with timers, schedules and smart pauses. |
| Additional system requirements: Minimum hardware | Keyboard and mouse or touchpad |
| Additional system requirements: Recommended hardware | Keyboard and mouse or touchpad |

**Search terms (Zoektermen)** (max. 7)
1. mouse jiggler
2. mouse mover
3. keep awake
4. anti sleep
5. teams available
6. caffeine
7. no sleep

**Additional information (Aanvullende informatie)**
| Veld | Waarde |
|---|---|
| Copyright and trademark info | © 2026 LRvdLinden |
| Additional license terms | (leeg laten: standaard Microsoft-licentievoorwaarden) |
| Developed by (Ontwikkeld door) | LRvdLinden |
