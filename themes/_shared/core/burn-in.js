/* Inbrandbescherming: verschuift het beeld elke minuut een paar pixels (onzichtbaar, beschermt OLED). */
LiveSaver.BurnInShifter = class BurnInShifter {
  static RANGE = 8;
  static INTERVAL_MS = 60_000;

  constructor(target) {
    this.target = target;
  }

  start() {
    this.target.style.transition = "transform 4s ease-in-out";
    this.timer = setInterval(() => this.shift(), BurnInShifter.INTERVAL_MS);
  }

  shift() {
    const r = BurnInShifter.RANGE;
    const dx = Math.round(Math.random() * r * 2 - r);
    const dy = Math.round(Math.random() * r * 2 - r);
    this.target.style.transform = `translate(${dx}px, ${dy}px)`;
  }
};
