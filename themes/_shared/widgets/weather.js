/* Het weer van nu. */
class WeatherWidget extends LiveSaver.Widget {
  static id = "weather";
  static source = "weather";

  build() {
    this.showPending("Weer ophalen…");
  }

  update(w) {
    const { h, svg } = LiveSaver.dom;
    const f = LiveSaver.format;
    const codes = LiveSaver.weatherCodes;

    this.body.replaceChildren(
      h("div", "weather", [
        h("div", "weather__icon", [svg(LiveSaver.icons.weather(w.code, w.isDay))]),
        h("div", "weather__main", [
          h("div", "weather__temp", `${f.number(w.temperature)}°`),
          h("div", "weather__desc", codes.describe(w.code)),
          h("div", "weather__city", w.city),
        ]),
      ]),
      h("div", "weather__details", [
        h("span", null, `Voelt als ${f.number(w.feelsLike)}°`),
        h("span", null, `Vocht ${w.humidity}%`),
        h("span", null, `Wind ${f.number(w.windSpeed)} km/u`),
      ])
    );
  }
}
LiveSaver.registerWidget(WeatherWidget);
