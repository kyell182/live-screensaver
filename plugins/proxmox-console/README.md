# Proxmox VM-scherm

Toont het **echte beeld van een VM of container** live op je schermbeveiliging, zoals de console in Proxmox:
het inlogscherm van je server, een bureaublad, de uitvoer van je Minecraft-server, ... Alleen om naar te kijken:
toetsen en muis gaan nooit naar de VM.

```mermaid
flowchart LR
    P["Pagina<br/>(noVNC)"] -- "ws://127.0.0.1" --> L["LiveSaver<br/>lokale brug"]
    L -- "API-token + ticket" --> X["Proxmox<br/>VNC van de VM"]
```

Een browser kan je API-token niet meesturen naar de console van Proxmox. Daarom vraagt LiveSaver zelf een
VNC-ticket aan en geeft het beeld door via een kleine brug die alleen op je eigen pc bereikbaar is (127.0.0.1),
met een code die één keer werkt.

## Instellen

1. Vul Proxmox in bij **Bronnen** (adres en API-token), zoals voor de widget *Proxmox-server*.
2. Geef de token het recht **VM.Console** (Datacenter → Permissions → Add → API Token Permission, bv. op `/vms`
   met de rol `PVEVMUser`, of een eigen rol met alleen `VM.Console` en `VM.Audit`). Zonder dat recht krijg je
   *"De API-token mag dit niet"*.
3. Zet deze map in je pluginmap ([installeren](../README.md#installeren)).
4. **Plugins → Proxmox VM-scherm**: vul de VM in, met nummer (`101`) of naam (`minecraft`).
5. **Widgets**: zet *Proxmox VM-scherm* aan. Meerdere VM's? Voeg een tweede exemplaar toe in Plugins.

Weergave (achtergrond of blok), grootte, helderheid en verbergen als de pc vergrendeld is werken zoals bij
[Live venster](../live-venster/README.md#instellen).

## Goed om te weten

- Staat de VM uit of herstart hij, dan toont het vak dat en probeert LiveSaver het elke 15 seconden opnieuw.
- Een VNC-ticket is eenmalig: bij elke nieuwe verbinding vraagt LiveSaver een nieuw.
- Het beeld past zich aan het vak aan; een VM met een hoge resolutie ziet er in een klein blok dus klein uit.
- noVNC (map `novnc/`) valt onder de MPL-2.0-licentie, zie `novnc/LICENSE.txt`.
