/* Grote klok. */
class ClockWidget extends LiveSaver.Widget {
  static id = "clock";

  build(body) {
    const { h } = LiveSaver.dom;
    this.hm = h("span", "clock__hm");
    this.sec = h("span", "clock__sec");
    this.ampm = h("span", "clock__ampm");
    body.append(h("div", "clock", [this.hm, this.sec, this.ampm]));
  }

  tick(now) {
    if (!this.hm) return;
    const use24 = this.config.use24Hour;
    let hours = now.getHours();
    let suffix = "";
    if (!use24) {
      suffix = hours < 12 ? "AM" : "PM";
      hours = hours % 12 || 12;
    }
    const pad = (n) => String(n).padStart(2, "0");
    this.hm.textContent = `${use24 ? pad(hours) : hours}:${pad(now.getMinutes())}`;
    this.sec.textContent = this.config.showSeconds ? pad(now.getSeconds()) : "";
    this.ampm.textContent = suffix;
  }
}
LiveSaver.registerWidget(ClockWidget);
