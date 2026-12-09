/*
 * Geluidsniveaus voor het DJ-thema. In LiveSaver komen ze van het echte geluid van je pc (bron "audio",
 * links/rechts en laag/midden/hoog, elk 0..1). Snel omhoog, rustig terug zoals een echte VU-meter.
 * Komt er niets binnen (in de browser-demo, of LiveSaver zonder geluid), dan bootst hij het na zolang
 * er muziek speelt.
 */
window.DjAudio = (() => {
  const RELEASE = 0.12;          // hoe snel een meter terugvalt per beeld
  const target = { left: 0, right: 0, low: 0, mid: 0, high: 0 };
  const shown = { left: 0, right: 0, low: 0, mid: 0, high: 0 };
  let lastReal = 0;

  window.addEventListener("livesaver:data", (e) => {
    if (e.detail.source !== "audio") return;
    Object.assign(target, e.detail.payload);
    lastReal = performance.now();
  });

  const simulate = () => {
    if (!window.DjMedia?.playing) return Object.keys(target).forEach((k) => (target[k] = 0));
    const base = 0.55 + Math.random() * 0.35;
    Object.assign(target, {
      left: base + Math.random() * 0.08, right: base + Math.random() * 0.08,
      low: 0.4 + Math.random() * 0.5, mid: 0.4 + Math.random() * 0.4, high: 0.3 + Math.random() * 0.4,
    });
  };

  return {
    get isReal() { return performance.now() - lastReal < 1500; },

    /** Eén keer per beeld oproepen: geeft de vloeiende niveaus terug. */
    update() {
      if (!this.isReal) simulate();
      for (const key of Object.keys(shown)) {
        const t = target[key] || 0;
        shown[key] = t > shown[key] ? t : Math.max(t, shown[key] - RELEASE);
      }
      return shown;
    },
  };
})();
