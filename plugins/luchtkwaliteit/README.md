# Luchtkwaliteit (voorbeeldplugin)

Toont de Europese luchtkwaliteitsindex met fijnstof (PM2,5 en PM10) van Open-Meteo. Gratis, geen account
of sleutel nodig. Ook een eenvoudig voorbeeld van een plugin met een HTTP-bron.

## Instellen

Zet deze map in je pluginmap ([installeren](../README.md#installeren)) en zet de widget aan in **Widgets**.

Standaard is het Brugge. Een andere plaats: pas in `widget.json` de `latitude` en `longitude` in
`source.url` aan, en de naam bij `options.place`.

Bron: Open-Meteo Air Quality API, elke 15 minuten.
