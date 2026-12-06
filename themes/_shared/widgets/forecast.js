/* Verwachting voor de komende dagen. */
class ForecastWidget extends LiveSaver.Widget {
  static id = "forecast";
  static source = "weather";

  build() {
    this.showPending("Verwachting ophalen…");
  }

  update(w) {
    const { h, svg } = LiveSaver.dom;
    const f = LiveSaver.format;

    const days = (w.daily || []).slice(0, 5).map((d, i) => {
      const date = new Date(`${d.date}T12:00:00`);
      return h("div", "forecast__day", [
        h("span", "forecast__name", i === 0 ? "Vandaag" : f.weekdayShort(date)),
        h("span", "forecast__icon", [svg(LiveSaver.icons.weather(d.code, true))]),
        h("span", "forecast__temps", [
          h("b", null, `${f.number(d.max)}°`),
          h("span", null, ` ${f.number(d.min)}°`),
        ]),
        h("span", "forecast__rain", d.rainChance > 0 ? `${d.rainChance}%` : ""),
      ]);
    });

    this.body.replaceChildren(h("div", "forecast", days));
  }
}
LiveSaver.registerWidget(ForecastWidget);
