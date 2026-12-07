# Aftellen (voorbeeldplugin)

Telt af naar een datum: "Nog 12d 4u 30m tot Kerstmis". Een voorbeeld van een plugin zonder databron.

## Instellen

Zet deze map in je pluginmap ([installeren](../README.md#installeren)) en zet de widget aan in **Widgets**.
Pas in `widget.json` bij `options` aan:

```json
"options": {
  "title": "Kerstmis",
  "date": "2026-12-25T00:00:00"
}
```

Opnieuw bouwen is niet nodig; open de instellingen of start de schermbeveiliging opnieuw.
