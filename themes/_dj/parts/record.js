/*
 * Plaat van bovenaf: groeven, de albumhoes als label in het midden, draait op 33⅓ toeren als er muziek speelt.
 * Met toonarm: die schuift van de buitenkant naar binnen naarmate het nummer vordert, en gaat van de plaat af
 * als er niets speelt.
 */
Dj.Record = class Record {
  static ARM_REST = -8;     // graden: naast de plaat
  static ARM_START = 14;    // buitenste groef
  static ARM_END = 34;      // binnenste groef

  constructor({ tonearm = true, cls = "" } = {}) {
    this.label = new Dj.Artwork("record__label");
    this.disc = Dj.el("div", "record__disc", [this.label.el, Dj.el("i", "record__spindle")]);
    this.arm = tonearm ? Dj.el("div", "tonearm", [Dj.el("i", "tonearm__base"), Dj.el("i", "tonearm__rod"), Dj.el("i", "tonearm__head")]) : null;
    this.el = Dj.el("div", `record ${cls}`.trim(), [this.disc, ...(this.arm ? [this.arm] : [])]);
    this.armAngle = Record.ARM_REST;
  }

  update() {
    this.el.classList.toggle("is-spinning", DjMedia.playing);
    if (!this.arm) return;
    const target = DjMedia.playing
      ? Record.ARM_START + (Record.ARM_END - Record.ARM_START) * DjMedia.progress()
      : Record.ARM_REST;
    this.armAngle += (target - this.armAngle) * 0.04; // rustig zwenken, zoals een echte arm
    this.arm.style.setProperty("--arm", `${this.armAngle.toFixed(2)}deg`);
  }
};
