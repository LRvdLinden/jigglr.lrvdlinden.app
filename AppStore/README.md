# Jigglr: App Store-pakket (macOS) 1.0.0 (1)

Gemaakt 2026-12-07. Mac App Store, menubalk-app `app.lrvdlinden.jigglr`.

## Inhoud
- `metadata/` (fastlane-deliver-indeling): naam, subtitel, promotietekst, beschrijving, trefwoorden, release notes en URL's in **nl-NL** en **en-US**; categorie; copyright; privacyverklaring nl/en (gelijk aan de website); review notes (Engels + Nederlandse kopie).
- `app-info.md`: algemene info, leeftijdsclassificatie, privacylabel, toegankelijkheid.
- `screenshots/<taal>/mac/`: 6 screenshots per taal, 2880×1800, RGB zonder alfa.
  1. Menubalk-paneel · 2. Modus kiezen · 3. Beweging · 4. Planning · 5. Voorwaarden · 6. Algemeen/sneltoets
- `marketing/<taal>/`: header (5244×2950, 3840×1646) en zoekresultaat (5244×2950, 3840×2560, 1920×1280).

## Talen van de afbeeldingen
nl-NL en en-US, omdat de app zelf Nederlands en Engels ondersteunt (`Localizable.xcstrings`).

## Let op
- De screenshots zijn **getrouwe namaak** van de SwiftUI-schermen (zelfde teksten, kleuren en indeling), gerenderd in HTML; geen simulator- of schermopnames. Vervang ze gerust door echte opnames van je Mac.
- Geen GitHub-links in de storeteksten.

## Uploadchecklist
1. App Store Connect > Jigglr > macOS-app > 1.0: screenshots per taal uploaden (nl-NL en en-US).
2. Teksten uit `metadata/<taal>/` invullen; trefwoorden ≤ 100 bytes (gecontroleerd).
3. App-informatie: categorie, leeftijd, Content Rights en copyright volgens `app-info.md`.
4. App Privacy: "Data Not Collected".
5. App Review Information: notes plakken, contact invullen (telefoon), Sign-in required uit.
6. Openstaande TODO's: Apple ID en telefoonnummer.
