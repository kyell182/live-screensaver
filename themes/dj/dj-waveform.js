/*
 * Twee waveforms zoals in DJ-software: drie banden (laag blauw, midden oranje, hoog wit),
 * schuivend langs een vaste afspeellijn. Golfvorm is gesimuleerd (LiveSaver hoort het geluid niet),
 * met een "beat" om de zoveel stappen. Schuift enkel als er muziek speelt. ~30 beelden/s.
 */
(() => {
  const STEP = 3;          // px per balkje
  const SPEED = 1.2;       // px per beeld

  class Waveform {
    constructor(canvas, seed) {
      this.canvas = canvas;
      this.ctx = canvas.getContext("2d");
      this.seed = seed;
      this.offset = 0;
      this.samples = [];
    }

    /** Pseudo-willekeurig maar herhaalbaar per positie, zodat de golf mooi doorschuift. */
    sample(i) {
      const n = (x) => (Math.sin(x * 12.9898 + this.seed * 78.233) * 43758.5453) % 1;
      const r = (x) => Math.abs(n(x));
      const beat = i % 16 < 2 ? 1 : i % 8 < 1 ? 0.75 : 0.4;   // kick op elke tel
      const phrase = 0.55 + 0.45 * Math.sin(i / 90);            // stille en drukke stukken
      return {
        low: Math.min(1, (0.25 + r(i) * 0.5) * beat * phrase * 1.6),
        mid: Math.min(1, (0.2 + r(i + 0.37) * 0.6) * phrase),
        high: Math.min(1, (0.1 + r(i + 0.71) * 0.45) * phrase),
      };
    }

    resize() {
      const dpr = window.devicePixelRatio || 1;
      this.width = this.canvas.clientWidth;
      this.height = this.canvas.clientHeight;
      this.canvas.width = this.width * dpr;
      this.canvas.height = this.height * dpr;
      this.ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
    }

    draw(styles) {
      const { ctx, width, height } = this;
      const mid = height / 2;
      const start = Math.floor(this.offset / STEP);
      const shift = this.offset % STEP;
      ctx.clearRect(0, 0, width, height);

      for (let x = -shift, i = start; x < width; x += STEP, i++) {
        const s = this.sample(i);
        const past = x < width / 2;
        ctx.globalAlpha = past ? 0.45 : 1;
        ctx.fillStyle = styles.low;  this.bar(x, mid, s.low * mid);
        ctx.fillStyle = styles.mid;  this.bar(x, mid, s.mid * mid * 0.7);
        ctx.fillStyle = styles.high; this.bar(x, mid, s.high * mid * 0.4);
      }
      ctx.globalAlpha = 1;
      ctx.fillStyle = styles.head;
      ctx.fillRect(width / 2 - 1, 0, 2, height);
    }

    bar(x, mid, h) {
      this.ctx.fillRect(x, mid - h, STEP - 1, h * 2);
    }
  }

  const waves = [...document.querySelectorAll("[data-wave]")].map((c, i) => new Waveform(c, i + 1));
  if (!waves.length) return;

  const styles = () => {
    const css = getComputedStyle(document.documentElement);
    return { low: "#2f7dff", mid: "#ff9d2e", high: "#ffffff", head: css.getPropertyValue("--accent").trim() || "#00e5ff" };
  };

  const resize = () => waves.forEach((w) => w.resize());
  window.addEventListener("resize", resize);
  resize();

  // Deck A volgt de muziek; deck B staat klaar ("cue") en schuift niet.
  DjMedia.onChange(({ title }) => {
    const label = document.querySelector('[data-deck-title="a"]');
    if (label) label.textContent = title || "–";
  });

  let last = 0, look = styles();
  setInterval(() => (look = styles()), 5000);
  const loop = (time) => {
    if (!document.hidden && time - last > 33) {
      last = time;
      if (DjMedia.playing) waves[0].offset += SPEED;
      waves.forEach((w) => w.draw(look));
    }
    requestAnimationFrame(loop);
  };
  requestAnimationFrame(loop);
})();
