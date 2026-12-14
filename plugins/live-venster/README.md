# Live venster

Toont een **webpagina live** op je schermbeveiliging: als **achtergrond** over het hele scherm (je klok en widgets
erbovenop) of als **blok** tussen je widgets. Handig voor Grafana, Home Assistant, Uptime Kuma, een camerabeeld,
een statuspagina, ... Je kunt hem meerdere keren toevoegen, bv. een dashboard op het ene scherm en een camera op
het andere.

```mermaid
flowchart LR
    A["Adres invullen<br/>(Plugins)"] --> W["Widget aanzetten<br/>(Widgets, per scherm)"] --> S["Pagina live op je<br/>schermbeveiliging"]
```

## Instellen

1. Zet deze map in je pluginmap ([installeren](../README.md#installeren)).
2. **Plugins → Live venster**: vul het **adres** in en kies de weergave.
3. **Widgets**: zet *Live venster* aan. Per scherm een ander? Voeg in Plugins een tweede exemplaar toe en zet elk
   op de indeling van zijn scherm (**Schermen → Indeling bewerken**).

| Instelling | Wat het doet |
|---|---|
| **Adres** | De pagina. Moet zonder inloggen te bekijken zijn: gebruik een deel- of kiosklink (bv. Grafana *public dashboard*, Home Assistant met een eigen gebruiker of kioskmodus). |
| **Weergave** | *Achtergrond*: over het hele scherm, achter je widgets. *Blok*: tussen je widgets (16:9). |
| **Grootte van het blok** | Klein, middel of groot. In de layout-editor vult het blok gewoon je vak. |
| **Helderheid** | Iets donkerder houdt je klok leesbaar en spaart een OLED. |
| **Zoom** | Kleiner om meer van de pagina te zien. |
| **Opnieuw laden** | Voor pagina's die zichzelf niet bijwerken. |
| **Verbergen als de pc vergrendeld is** | Bij Ctrl+Alt+L niets tonen, zodat voorbijgangers niet meekijken. |
| **Zelfondertekend certificaat aanvaarden** | Voor een server in je eigen netwerk (bv. `https://192.168.0.10:3000`). Geldt alleen voor dit adres; andere sites blijven streng. |

## Goed om te weten

- De pagina is enkel om naar te kijken: een muisbeweging stopt de schermbeveiliging toch.
- Sommige sites weigeren om in een andere pagina getoond te worden (bv. Google, de webinterface van Proxmox).
  Je ziet dan een lege of foutpagina. Voor Proxmox: gebruik de plugin **proxmox-monitor**.
- De schermbescherming (verschuiven, dimmen, zwart na een tijd) geldt ook voor dit venster.
