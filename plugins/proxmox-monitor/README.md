# Proxmox Monitor

Toont een **scherm van je [Proxmox Monitor](https://github.com/kyell182/proxmox-monitor)** op je
schermbeveiliging, net zoals op een tv: de kaart, grafieken, machines, ... live en met de pagina's die wisselen.
LiveSaver koppel je met een **code van 6 cijfers**, zonder links over te typen. Een gekoppeld scherm kan alleen
kijken: geen login en geen knoppen.

```mermaid
flowchart LR
    L["LiveSaver<br/>Koppelen"] -- "code 482 913" --> M["Monitor<br/>Tv koppelen"]
    M -- "schermsleutel" --> L
    L --> S["Scherm live op je<br/>schermbeveiliging"]
```

## Instellen

1. Zet deze map in je pluginmap ([installeren](../README.md#installeren)).
2. Maak in de monitor een scherm: **Instellingen → Schermen → Scherm toevoegen** (kies wat erop moet).
3. **LiveSaver → Plugins → Proxmox Monitor**: vul het **adres** van je monitor in (bv. `https://monitor.thuis`)
   en klik op **Koppelen**. Er verschijnt een code van 6 cijfers.
4. Typ die code in de monitor bij **Tv koppelen** en kies het scherm. LiveSaver ziet dat binnen enkele seconden,
   bewaart de schermsleutel versleuteld en toont *Gekoppeld*.
5. **Widgets**: zet *Proxmox Monitor* aan.

Meerdere schermen (bv. de kaart op je ene monitor, grafieken op de andere): voeg in Plugins een tweede exemplaar
toe, koppel het met een eigen code en zet elk op de indeling van zijn scherm.

**Zonder eigen achtergrond** (standaard aan): het scherm tekent geen achtergrond, zodat je LiveSaver-thema erdoor
schijnt en de kaarten en grafieken erop lijken te zweven. Daarvoor zet LiveSaver `?doorzichtig` in de link; je
monitor kent dat vanaf de versie van 14 december 2026. Zet het uit als je het scherm liever met zijn eigen
achtergrond ziet.

De instellingen voor weergave, helderheid, zoom, vergrendelen en het certificaat werken zoals bij
[Live venster](../live-venster/README.md#instellen).

## Werkt het niet?

- **"Vul eerst het adres in"**: het adres ontbreekt of begint niet met `http://` of `https://`.
- **Certificaat niet vertrouwd**: je monitor heeft een eigen certificaat; zet *Zelfondertekend certificaat
  aanvaarden* aan en klik opnieuw op Koppelen.
- **De code is vervallen**: je wachtte langer dan 10 minuten, of de monitor herstartte. Klik opnieuw op Koppelen.
- **"Deze schermlink is niet (meer) geldig"** op het scherm: in de monitor is een nieuwe link gemaakt voor dit
  scherm. Koppel opnieuw.

Hoe het werkt: `POST /api/pair` geeft de code en een geheim; LiveSaver vraagt elke 3 s `GET /api/pair` met dat
geheim tot de monitor de sleutel geeft, en toont daarna `https://monitor/#scherm=<sleutel>`.
