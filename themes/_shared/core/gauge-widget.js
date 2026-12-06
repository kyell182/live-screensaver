/* Gemeenschappelijke basis voor widgets met één ringmeter (CPU, GPU, geheugen). */
LiveSaver.GaugeWidget = class GaugeWidget extends LiveSaver.Widget {
  static source = "system";

  build(body) {
    this.gauge = new LiveSaver.Gauge();
    this.caption = LiveSaver.dom.h("div", "gauge-widget__caption", "");
    body.append(LiveSaver.dom.h("div", "gauge-widget", [this.gauge.el, this.caption]));
  }

  update(payload) {
    const { value, caption } = this.read(payload);
    this.gauge.set(value);
    this.caption.textContent = caption || "";
  }

  /** Geeft { value: 0..100|null, caption } terug. */
  read(payload) {
    return { value: null, caption: "" };
  }
};
