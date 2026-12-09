/* Draaiknop: 0 = helemaal links (-135°), 1 = helemaal rechts (+135°). */
Dj.Knob = class Knob {
  static RANGE = 135;

  constructor(label, cls = "") {
    this.cap = Dj.el("i", "knob__cap");
    this.el = Dj.el("div", `knob ${cls}`.trim(), [this.cap, Dj.el("span", "knob__label", [label])]);
  }

  set(value) {
    const turn = (Math.min(1, Math.max(0, value)) * 2 - 1) * Knob.RANGE;
    this.cap.style.setProperty("--turn", `${turn}deg`);
  }
};
