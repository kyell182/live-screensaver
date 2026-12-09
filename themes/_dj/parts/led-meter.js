/* LED-meter zoals op een mixer: groen, geel, oranje, rood, met een piekhouder die even blijft branden. */
Dj.LedMeter = class LedMeter {
  constructor({ segments = 15, label = "", cls = "" } = {}) {
    this.segments = segments;
    this.leds = Array.from({ length: segments }, () => Dj.el("i"));
    this.el = Dj.el("div", `led-meter ${cls}`.trim(), [
      Dj.el("div", "led-meter__leds", this.leds),
      ...(label ? [Dj.el("span", "led-meter__label", [label])] : []),
    ]);
    this.peak = { index: 0, at: 0 };
  }

  set(value) {
    const lit = Math.round(Math.min(1, Math.max(0, value)) * this.segments);
    const now = performance.now();
    if (lit >= this.peak.index || now - this.peak.at > 1200) this.peak = { index: lit, at: now };
    this.leds.forEach((led, i) => {
      led.classList.toggle("is-on", i < lit);
      led.classList.toggle("is-peak", i === this.peak.index - 1 && this.peak.index > lit);
    });
  }
};
