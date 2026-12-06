/* Hoe lang de pc al aanstaat; telt zelf door tussen updates. */
class UptimeWidget extends LiveSaver.Widget {
  static id = "uptime";
  static source = "system";
  static title = "Uptime";

  build(body) {
    this.value = LiveSaver.dom.h("div", "stat", "–");
    body.append(this.value);
  }

  update(s) {
    this.base = { seconds: s.uptimeSeconds, at: performance.now() };
    this.tick();
  }

  tick() {
    if (!this.base || !this.value) return;
    const seconds = this.base.seconds + (performance.now() - this.base.at) / 1000;
    this.value.textContent = LiveSaver.format.duration(seconds);
  }
}
LiveSaver.registerWidget(UptimeWidget);
