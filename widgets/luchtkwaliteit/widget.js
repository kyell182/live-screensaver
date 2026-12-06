/*
 * Voorbeeldplugin: Europese luchtkwaliteitsindex via Open-Meteo.
 * LiveSaver haalt de URL uit widget.json op en geeft de JSON aan update().
 */
class LuchtkwaliteitWidget extends LiveSaver.Widget {
  static id = "luchtkwaliteit";
  static title = "Luchtkwaliteit";

  static LEVELS = [
    [20, "Goed", "aqi--good"],
    [40, "Redelijk", "aqi--fair"],
    [60, "Matig", "aqi--moderate"],
    [80, "Slecht", "aqi--poor"],
    [100, "Zeer slecht", "aqi--bad"],
    [Infinity, "Extreem slecht", "aqi--bad"],
  ];

  /** Voorbeeldgegevens voor de demo-modus (?plugins=luchtkwaliteit). */
  static demo() {
    return { current: { european_aqi: 27, pm2_5: 8.4, pm10: 14.1 } };
  }

  build() {
    this.showPending("Luchtkwaliteit ophalen…");
  }

  update(data) {
    const { h } = LiveSaver.dom;
    const c = data.current || {};
    const [, label, css] = LuchtkwaliteitWidget.LEVELS.find(([max]) => c.european_aqi <= max);

    this.body.replaceChildren(
      h("div", `aqi ${css}`, [
        h("span", "aqi__value", String(Math.round(c.european_aqi))),
        h("span", "aqi__label", label),
      ]),
      h("div", "aqi__details", `PM2,5 ${c.pm2_5} µg/m³ · PM10 ${c.pm10} µg/m³ · ${this.options.place || ""}`)
    );
  }
}
LiveSaver.registerWidget(LuchtkwaliteitWidget);
