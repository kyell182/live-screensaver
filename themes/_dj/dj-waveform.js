/*
 * Waveform zoals in DJ-software: drie banden (laag blauw, midden oranje, hoog wit) langs een
 * vaste afspeellijn, op de echte positie in het nummer dat nu speelt.
 * De golf zelf is nagebootst (LiveSaver hoort het geluid niet), maar vast per nummer: zelfde titel = zelfde golf,
 * met een rustig begin en einde. ~30 beelden per seconde.
 */
(() => {
  const STEP = 3;           // px per balkje
  const PX_PER_SECOND = 9;  // hoe snel de golf voorbijschuift

  /** Getal 0..1 dat vastligt per (nummer, plaats). */
  const hash = (text) => [...text].reduce((h, c) => (h * 31 + c.charCodeAt(0)) >>> 0, 7);
  const noise = (seed, i) => {
    const x = Math.sin(i * 12.9898 + seed * 0.0001 * 78.233) * 43758.5453;
    return x - Math.floor(x);
  };

  class Waveform {
    constructor(canvas) {
      this.canvas = canvas;
      this.ctx = canvas.getContext("2d");
      this.track = null;
    }

    setTrack(title, total) {
      this.track = title ? { seed: hash(title), total } : null;
    }

    resize() {
      const dpr = window.devicePixelRatio || 1;
      this.width = this.canvas.clientWidth;
      this.height = this.canvas.clientHeight;
      this.canvas.width = this.width * dpr;
      this.canvas.height = this.height * dpr;
      this.ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
    }

    /** Sterkte van de drie banden op balkje i (seconde = i * STEP / PX_PER_SECOND). */
    sample(i) {
      const { seed, total } = this.track;
      const second = (i * STEP) / PX_PER_SECOND;
      const envelope = Math.min(1, second / 8, (total - second) / 10);      // intro en outro rustiger
      const beat = i % 12 < 2 ? 1 : i % 6 < 1 ? 0.7 : 0.45;                 // kick op elke tel
      const phrase = 0.6 + 0.4 * Math.sin(i / 70 + seed);                   // drukke en rustige stukken
      const level = Math.max(0.05, envelope) * phrase;
      return {
        low: Math.min(1, (0.3 + noise(seed, i) * 0.5) * beat * level * 1.5),
        mid: Math.min(1, (0.2 + noise(seed + 1, i) * 0.6) * level),
        high: Math.min(1, (0.1 + noise(seed + 2, i) * 0.4) * level),
      };
    }

    draw(position, styles, alpha = 1) {
      const { ctx, width, height } = this;
      const mid = height / 2;
      ctx.clearRect(0, 0, width, height);
      ctx.fillStyle = "rgba(255,255,255,0.08)";
      ctx.fillRect(0, mid, width, 1);

      if (this.track) {
        const playheadIndex = (position * PX_PER_SECOND) / STEP;
        const last = (this.track.total * PX_PER_SECOND) / STEP;
        const first = Math.floor(playheadIndex - width / 2 / STEP);
        const shift = (playheadIndex - Math.floor(playheadIndex)) * STEP;

        for (let n = 0, i = first; n * STEP - shift < width; n++, i++) {
          if (i < 0 || i > last) continue;
          const x = n * STEP - shift;
          const s = this.sample(i);
          ctx.globalAlpha = alpha * (x < width / 2 ? 0.4 : 1);
          ctx.fillStyle = styles.low;  this.bar(x, mid, s.low * mid);
          ctx.fillStyle = styles.mid;  this.bar(x, mid, s.mid * mid * 0.7);
          ctx.fillStyle = styles.high; this.bar(x, mid, s.high * mid * 0.4);
        }
      }
      ctx.globalAlpha = 1;
      ctx.fillStyle = styles.head;
      ctx.fillRect(width / 2 - 1, 0, 2, height);
    }

    bar(x, mid, h) {
      this.ctx.fillRect(x, mid - h, STEP - 1, h * 2);
    }
  }

  const canvas = document.querySelector("[data-wave]");
  if (!canvas) return;
  const deck = new Waveform(canvas);
  const label = (part) => document.querySelector(`[data-deck-${part}]`) || { set textContent(_) {} };

  const styles = () => {
    const css = getComputedStyle(document.documentElement);
    return { low: "#2f7dff", mid: "#ff9d2e", high: "#ffffff", head: css.getPropertyValue("--accent").trim() || "#00e5ff" };
  };

  const resize = () => deck.resize();
  window.addEventListener("resize", resize);
  resize();

  DjMedia.onChange((m) => {
    deck.setTrack(m.playing ? m.title : "", m.total);
    label("title").textContent = m.playing ? m.title : "–";
  });

  let last = 0, look = styles();
  setInterval(() => (look = styles()), 5000);
  const loop = (time) => {
    if (!document.hidden && time - last > 33) {
      last = time;
      const position = DjMedia.position();
      deck.draw(position, look);
      label("time").textContent = DjMedia.playing && DjMedia.total ? `-${DjMedia.clock(DjMedia.total - position)}` : "";
    }
    requestAnimationFrame(loop);
  };
  requestAnimationFrame(loop);
})();
