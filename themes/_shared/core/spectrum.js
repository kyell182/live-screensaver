/*
 * Spectrummeter: regenboogbalken (paars → rood, laag → hoog) die meebewegen met het geluid van je pc.
 * Gegevens komen van de bron "audio" (payload.bands, elk 0..1). Snel omhoog, rustig terug, met een
 * piekstreepje dat even blijft hangen, zoals een echte meter. In de browser-demo wordt het nagebootst.
 */
LiveSaver.Spectrum = class Spectrum {
  static HUE_LOW = 270;     // paars
  static HUE_HIGH = 0;      // rood
  static RELEASE = 0.035;   // hoe snel een balk terugvalt per beeld
  static PEAK_HOLD_MS = 600;
  static PEAK_FALL = 0.012;

  constructor(canvas, { simulate = false } = {}) {
    this.canvas = canvas;
    this.ctx = canvas.getContext("2d");
    this.simulate = simulate;
    this.target = [];
    this.shown = [];
    this.peaks = [];
    this.lastReal = 0;
  }

  start() {
    window.addEventListener("livesaver:data", (e) => {
      if (e.detail.source !== "audio" || !Array.isArray(e.detail.payload?.bands)) return;
      this.target = e.detail.payload.bands;
      this.lastReal = performance.now();
    });
    const frame = () => {
      this.update();
      this.draw();
      requestAnimationFrame(frame);
    };
    requestAnimationFrame(frame);
    return this;
  }

  get bandCount() {
    return this.target.length || 16;
  }

  update() {
    if (performance.now() - this.lastReal > 1500) this.target = this.simulate ? this.fake() : [];
    const now = performance.now();
    for (let i = 0; i < this.bandCount; i++) {
      const t = this.target[i] || 0;
      const s = this.shown[i] || 0;
      this.shown[i] = t > s ? t : Math.max(t, s - Spectrum.RELEASE);

      const peak = this.peaks[i] || { value: 0, at: 0 };
      if (this.shown[i] >= peak.value) this.peaks[i] = { value: this.shown[i], at: now };
      else if (now - peak.at > Spectrum.PEAK_HOLD_MS) peak.value = Math.max(0, peak.value - Spectrum.PEAK_FALL);
    }
  }

  /** Nagebootst spectrum voor de demo: een "beat" in de lage tonen, wat beweging erboven. */
  fake() {
    const t = performance.now() / 1000;
    const beat = Math.pow(Math.max(0, Math.sin(t * Math.PI * 2)), 6);
    return Array.from({ length: 16 }, (_, i) => {
      const tilt = 1 - i / 22;
      const wobble = 0.5 + 0.5 * Math.sin(t * (1.3 + i * 0.37) + i);
      return Math.min(1, tilt * (0.25 + 0.45 * wobble) + (i < 4 ? beat * 0.4 : 0) + Math.random() * 0.06);
    });
  }

  resize() {
    const ratio = window.devicePixelRatio || 1;
    const w = Math.round(this.canvas.clientWidth * ratio);
    const h = Math.round(this.canvas.clientHeight * ratio);
    if (this.canvas.width !== w || this.canvas.height !== h) {
      this.canvas.width = w;
      this.canvas.height = h;
    }
  }

  draw() {
    this.resize();
    const { ctx, canvas } = this;
    const n = this.bandCount;
    const gap = canvas.width * 0.006;
    const barWidth = (canvas.width - gap * (n + 1)) / n;
    const capHeight = Math.max(2, canvas.height * 0.012);
    ctx.clearRect(0, 0, canvas.width, canvas.height);

    for (let i = 0; i < n; i++) {
      const x = gap + i * (barWidth + gap);
      const hue = Spectrum.HUE_LOW + (Spectrum.HUE_HIGH - Spectrum.HUE_LOW) * (i / Math.max(1, n - 1));
      const height = (this.shown[i] || 0) * canvas.height;
      ctx.fillStyle = `hsl(${hue} 95% 55%)`;
      if (height > 0.5) ctx.fillRect(x, canvas.height - height, barWidth, height);

      const peak = this.peaks[i]?.value || 0;
      if (peak > 0.01) {
        ctx.fillStyle = `hsl(${hue} 100% 75%)`;
        ctx.fillRect(x, canvas.height - peak * canvas.height - capHeight * 2, barWidth, capHeight);
      }
    }
  }
};
