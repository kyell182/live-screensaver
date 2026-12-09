/* Schuifregelaar met schaal; set(0..1) zet de knop op die hoogte (of breedte bij horizontaal). */
Dj.Fader = class Fader {
  constructor({ horizontal = false } = {}) {
    this.el = Dj.el("div", `fader${horizontal ? " fader--h" : ""}`, [Dj.el("div", "fader__scale"), Dj.el("i", "fader__cap")]);
  }

  set(level) {
    this.el.style.setProperty("--level", Math.min(1, Math.max(0, level)).toFixed(3));
  }
};
