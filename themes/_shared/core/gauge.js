/* Ringmeter (voor CPU, GPU, geheugen) en balkje. */
LiveSaver.Gauge = class Gauge {
  static RADIUS = 42;
  static CIRCUMFERENCE = 2 * Math.PI * Gauge.RADIUS;

  constructor() {
    this.el = LiveSaver.dom.h("div", "gauge");
    this.el.innerHTML = `
      <svg viewBox="0 0 100 100">
        <circle class="gauge__track" cx="50" cy="50" r="${Gauge.RADIUS}"/>
        <circle class="gauge__value" cx="50" cy="50" r="${Gauge.RADIUS}"
                stroke-dasharray="${Gauge.CIRCUMFERENCE}" stroke-dashoffset="${Gauge.CIRCUMFERENCE}"/>
      </svg>
      <span class="gauge__label">–</span>`;
    this.arc = this.el.querySelector(".gauge__value");
    this.label = this.el.querySelector(".gauge__label");
  }

  /** value = 0..100 of null (onbekend) */
  set(value) {
    const known = value !== null && value !== undefined;
    const clamped = known ? Math.max(0, Math.min(100, value)) : 0;
    this.arc.style.strokeDashoffset = Gauge.CIRCUMFERENCE * (1 - clamped / 100);
    this.el.classList.toggle("gauge--high", clamped >= 85);
    this.label.textContent = known ? `${Math.round(clamped)}%` : "n.v.t.";
  }
};

LiveSaver.Bar = class Bar {
  constructor() {
    this.el = LiveSaver.dom.h("div", "bar", [LiveSaver.dom.h("div", "bar__fill")]);
    this.fill = this.el.firstChild;
  }

  set(percent) {
    const clamped = Math.max(0, Math.min(100, percent || 0));
    this.fill.style.width = `${clamped}%`;
    this.el.classList.toggle("bar--high", clamped >= 90);
  }
};
