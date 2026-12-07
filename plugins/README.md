# Plugins voor LiveSaver

Losse, optionele widgets. Neem enkel wat je nodig hebt.

| Plugin | Wat | Nodig |
|---|---|---|
| **bambu** | Bambu Lab-printer (H2S, H2D, X1, P1, A1): status, voortgang, temperaturen, AMS | IP, serienummer, toegangscode van de printer |
| **tailscale** | Apparaten in je tailnet, online/offline | API access token (`tskey-api-…`) |
| **netbird** | Peers in je NetBird-netwerk | Token, eventueel eigen server |
| **luchtkwaliteit** | Fijnstof en luchtkwaliteit (Open-Meteo) | niets |
| **aftellen** | Aftellen naar een datum (voorbeeld zonder databron) | pas `options` aan in `widget.json` |

## Installeren

1. Download `plugin-<naam>.zip` bij de [nieuwste release](https://github.com/kyell182/live-screensaver/releases/latest)
   (of klik in LiveSaver → Plugins op **Plugins downloaden**).
2. Klik in LiveSaver → Plugins op **Pluginmap openen** en zet de zip daarin (niet uitpakken).
3. Open de instellingen opnieuw: LiveSaver pakt de zip uit. Zet de widget aan in **Widgets** en vul
   in **Plugins** in wat hij nodig heeft.

Een nieuwere versie installeren = de nieuwe zip er weer in zetten; de oude wordt vervangen, je
ingevulde sleutels blijven. Verwijderen = de map van de plugin uit de pluginmap halen.

## Zelf een plugin maken

Zie [Eigen widgets (plugins)](../README.md#eigen-widgets-plugins--zonder-c-en-zonder-opnieuw-te-bouwen)
in de hoofd-README. Testen zonder installeren: `themes/neon/index.html?plugins=<naam>`.
