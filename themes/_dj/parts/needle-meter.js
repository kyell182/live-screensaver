/*
 * Analoge VU-meter met naald, zoals op een versterker of bandrecorder. Schaal -20..+3 VU (rood boven 0),
 * verdeeld zoals een echte VU-meter (op spanning, dus 0 VU ver naar rechts). De naald heeft traagheid:
 * hij reageert in ongeveer 300 ms, zoals het echte ding.
 */
Dj.NeedleMeter = class NeedleMeter {
  static MIN_DB = -20;
  static MAX_DB = 3;
  static SWING = 48;            // graden links en rechts
  static ZERO_VU_DBFS = -4;     // welk niveau van de pc op 0 VU staat
  static MARKS = [-20, -10, -7, -5, -3, -2, -1, 0, 1, 2, 3];
  static NS = "http://www.w3.org/2000/svg";

  constructor(label = "VU") {
    this.angle = -NeedleMeter.SWING;
    this.svg = document.createElementNS(NeedleMeter.NS, "svg");
    this.svg.setAttribute("viewBox", "0 0 200 120");
    this.svg.classList.add("needle-meter__face");
    this.drawScale(label);
    this.needle = this.add("line", { x1: 100, y1: 128, x2: 100, y2: 22, class: "needle-meter__needle" });
    this.add("circle", { cx: 100, cy: 128, r: 14, class: "needle-meter__hub" });
    this.el = Dj.el("div", "needle-meter", [this.svg]);
  }

  /** level 0..1 zoals DjAudio het geeft (lineair in dB, -54..0 dBFS). */
  set(level) {
    const dbfs = Math.max(0, level) * 54 - 54;
    const target = NeedleMeter.angleFor(dbfs - NeedleMeter.ZERO_VU_DBFS);
    this.angle += (target - this.angle) * 0.16;
    this.needle.setAttribute("transform", `rotate(${this.angle.toFixed(2)} 100 128)`);
  }

  static fraction(db) {
    const v = (d) => Math.pow(10, d / 20);
    const clamped = Math.min(NeedleMeter.MAX_DB, Math.max(NeedleMeter.MIN_DB, db));
    return (v(clamped) - v(NeedleMeter.MIN_DB)) / (v(NeedleMeter.MAX_DB) - v(NeedleMeter.MIN_DB));
  }

  static angleFor(db) {
    return (NeedleMeter.fraction(db) * 2 - 1) * NeedleMeter.SWING;
  }

  drawScale(label) {
    const point = (db, r) => {
      const a = (NeedleMeter.angleFor(db) * Math.PI) / 180;
      return [100 + Math.sin(a) * r, 128 - Math.cos(a) * r];
    };
    const arc = (from, to, r) => {
      const [x1, y1] = point(from, r), [x2, y2] = point(to, r);
      return `M${x1.toFixed(1)} ${y1.toFixed(1)} A${r} ${r} 0 0 1 ${x2.toFixed(1)} ${y2.toFixed(1)}`;
    };
    this.add("path", { d: arc(NeedleMeter.MIN_DB, 0, 92), class: "needle-meter__arc" });
    this.add("path", { d: arc(0, NeedleMeter.MAX_DB, 92), class: "needle-meter__arc needle-meter__arc--red" });
    for (const db of NeedleMeter.MARKS) {
      const [x1, y1] = point(db, 92), [x2, y2] = point(db, db % 5 === 0 || db >= 0 ? 102 : 98);
      this.add("line", { x1, y1, x2, y2, class: `needle-meter__tick${db > 0 ? " is-red" : ""}` });
      const [tx, ty] = point(db, 109);
      const text = this.add("text", { x: tx, y: ty, class: `needle-meter__num${db > 0 ? " is-red" : ""}` });
      text.textContent = db > 0 ? `+${db}` : String(Math.abs(db));
    }
    this.add("text", { x: 100, y: 84, class: "needle-meter__label" }).textContent = label;
  }

  add(tag, attrs) {
    const node = document.createElementNS(NeedleMeter.NS, tag);
    for (const [key, value] of Object.entries(attrs)) node.setAttribute(key, value);
    this.svg.append(node);
    return node;
  }
};
