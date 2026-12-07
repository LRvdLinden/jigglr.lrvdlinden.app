# Jigglr: App Store Connect-informatie (macOS)

## Algemene informatie
| Veld | Waarde |
|---|---|
| Naam | Jigglr: Mouse Mover (nl-NL en en-US) |
| Bundle ID | app.lrvdlinden.jigglr |
| SKU | app.lrvdlinden.jigglr |
| Apple ID | TODO: Léon (nummer uit App Store Connect) |
| Versie / build | 1.0.0 (1) |
| Platform | macOS 14.0 of nieuwer (menubalk-app, sandboxed) |
| Primaire taal | Dutch (nl-NL) |
| App-talen | Nederlands, Engels |
| Categorie | Primair **Utilities** (hulpprogramma dat de Mac wakker houdt; ook `LSApplicationCategoryType` = utilities). Secundair **Productivity** (thuiswerken, beschikbaar blijven). |
| Content Rights | Does not contain, show, or access third-party content |
| License Agreement | Apple Standard EULA |
| Prijs | Gratis (Tier 0), alle landen |
| Copyright | © 2026 LRvdLinden |
| Support-URL | https://jigglr.lrvdlinden.app/support/ (en: /en/support/) |
| Marketing-URL | https://jigglr.lrvdlinden.app/ (en: /en/) |
| Privacy-URL | https://jigglr.lrvdlinden.app/privacy/ (en: /en/privacy/) |

## Leeftijdsclassificatie (vragenlijst)
Alle inhoudsvragen **None / No**: geen geweld, seksuele inhoud, grof taalgebruik, drugs, gokken, horror, medische informatie. Geen onbeperkte webtoegang, geen gebruikerscontent, geen chat, geen loot boxes. Resultaat: **4+**.

## App Privacy (nutrition label)
**Data Not Collected.** Bron: code en `PrivacyInfo.xcprivacy` (NSPrivacyTracking false, geen CollectedDataTypes). Geen SDK's van derden, geen netwerkverkeer behalve links die de gebruiker zelf opent. Required-reason API: UserDefaults (CA92.1), al gedeclareerd.

## App Accessibility (Accessibility Nutrition Labels, Mac)
| Kenmerk | Status |
|---|---|
| Dark Interface | **Ja**: volgt systeem, plus keuze Licht/Donker/Automatisch; eigen kleuren hebben een donkere variant |
| VoiceOver | Niet geclaimd (standaard SwiftUI-bediening met labels, maar niet volledig getest) |
| Voice Control | Niet geclaimd |
| Larger Text | Niet geclaimd (macOS kent geen Dynamic Type) |
| Differentiate Without Color Alone | Niet geclaimd |
| Sufficient Contrast | Niet geclaimd |
| Reduced Motion | Niet geclaimd |
| Captions / Audio Descriptions | Niet van toepassing |

## App Review Information
Notes: `metadata/review_information/notes.txt` (Engels). Contact: Léon van der Linden, hallo@pixelforges.nl, telefoon TODO. Sign-in required: **No**.
Aanbevolen bijlage: geen nodig; eventueel een korte schermopname van het menubalk-icoon als de reviewer de app niet vindt.
