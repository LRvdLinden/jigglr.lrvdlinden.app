# Jigglr voor Windows

Systeemvak-versie van Jigglr voor Windows 10 (1903+) en Windows 11. Eén klein bestand (`Jigglr.exe`, ±180 KB), **zonder beheerdersrechten**.

## Downloaden

Via de website: <https://jigglr.lrvdlinden.app/download/Jigglr.exe>

Bij de eerste start vraagt Jigglr of hij voor jou geïnstalleerd mag worden:

- **Ja**: kopie naar `%LOCALAPPDATA%\Programs\Jigglr`, snelkoppeling in je eigen Startmenu en vermelding bij *Instellingen › Apps* (alleen voor jouw account, geen admin).
- **Nee**: Jigglr draait portable vanaf de plek waar het bestand staat.

Een nieuwere `Jigglr.exe` openen werkt de geïnstalleerde versie bij.

> Windows SmartScreen kan bij de eerste start "Onbekende uitgever" tonen, omdat de exe (nog) niet met een code-signing-certificaat is ondertekend. Kies **Meer informatie › Toch uitvoeren**.

## Functies (gelijk aan de Mac-app)

- Onzichtbaar wakker houden (`SetThreadExecutionState`) of af en toe de muis bewegen (`SendInput`, telt mee voor Teams/Slack)
- Patronen: klein duwtje, cirkel, zigzag, dwalen; bereik klein/gemiddeld/heel scherm; natuurlijke variatie; terug naar startpunt
- Scrollen, klikken op vaste plekken, stille toets (F15)
- Timers (15 min – 8 uur, tot einde van de dag, onbeperkt), dagelijkse stoptijd, planning per weekdag met natuurlijke afwijking
- Pauzeren bij vergrendeld scherm, op batterij of bij lage batterij; alleen met extern scherm of als bepaalde apps draaien; pauzeren als een app vooraan staat
- Globale sneltoets (standaard Ctrl + Alt + J), starten bij inloggen (HKCU\Run), Nederlands en Engels, welkomstscherm

Niet op Windows: Siri/Opdrachten en het kiezen van het menubalk-symbool.

## Bouwen

```
dotnet build windows/Jigglr/Jigglr.csproj -c Release      # → windows/Jigglr/bin/Release/net48/Jigglr.exe
dotnet run --project windows/Jigglr.Tests                  # unit-tests (ook op macOS/Linux)
```

Het doel is .NET Framework 4.8, dat standaard in Windows 10/11 zit; er hoeft dus geen runtime geïnstalleerd te worden. De workflow `.github/workflows/windows.yml` bouwt en test de exe op een echte Windows-machine (selftest, installeren/verwijderen zonder admin, opstarttest) en levert hem als artifact.

Startopties: `--portable`, `--settings`, `--uninstall`, `--selftest`.

## Microsoft Store (MSIX)

`windows/Package/` bevat het MSIX-manifest en de tegels. De workflow bouwt `Jigglr-store-unsigned.msix` (artifact *Jigglr-Store-MSIX*) en test het pakket door het met een testcertificaat te installeren, te starten en weer te verwijderen. Microsoft ondertekent het pakket zelf bij publicatie in de Store, waardoor SmartScreen geen waarschuwing meer toont.

Eenmalig in Partner Center (gratis voor individuele ontwikkelaars):

1. Maak een app aan en reserveer de naam **Jigglr**.
2. Neem bij *Productidentiteit* deze drie waarden over als repository-variabelen (Settings › Secrets and variables › Actions › Variables):
   - `MSIX_IDENTITY_NAME` = *Package/Identity/Name*
   - `MSIX_PUBLISHER` = *Package/Identity/Publisher* (begint met `CN=`)
   - `MSIX_PUBLISHER_DISPLAY` = *Package/Properties/PublisherDisplayName*
3. Draai de workflow opnieuw en upload de MSIX uit het artifact bij de inzending.

In de Store-versie regelt Windows installeren en bijwerken; starten bij inloggen zet je aan via Instellingen › Apps › Opstarten (de app heeft daar een knop voor).
