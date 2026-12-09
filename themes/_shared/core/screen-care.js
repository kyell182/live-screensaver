/*
 * Schermbescherming, afgestemd op het soort scherm (config.care, zie PanelCare.cs):
 *   - verschuift de inhoud af en toe een paar pixels (tegen inbranden en nabeeld)
 *   - dimt na een tijd (OLED, plasma) of meteen een beetje (Mini-LED: minder halo's)
 *   - maakt het scherm na een tijd helemaal zwart
 * De tijd telt vanaf het moment dat het scherm echt zichtbaar wordt (ook bij het snelle vergrendelen,
 * waar de pagina al klaarstaat voor je Ctrl+Alt+L drukt).
 */
LiveSaver.ScreenCare = class ScreenCare {
  constructor(target, care) {
    this.target = target;
    this.care = care;
    this.shade = document.createElement("div");
    this.shade.className = "care-shade";
    this.shade.setAttribute("aria-hidden", "true");
  }

  start() {
    document.body.append(this.shade);
    this.target.style.transition = "transform 4s ease-in-out";
    if (this.care.shiftSeconds > 0) setInterval(() => this.shift(), this.care.shiftSeconds * 1000);

    this.reset();
    document.addEventListener("visibilitychange", () => !document.hidden && this.reset());
    setInterval(() => this.tick(), 5000);
    return this;
  }

  /** Terug naar het begin: volle helderheid (of de basishelderheid), niet zwart. */
  reset() {
    this.shownAt = performance.now();
    this.setShade(1 - this.care.brightness, 0);
  }

  tick() {
    const minutes = (performance.now() - this.shownAt) / 60000;
    const { blackAfterMinutes, dimAfterMinutes, dimTo, brightness } = this.care;
    if (blackAfterMinutes > 0 && minutes >= blackAfterMinutes) this.setShade(1, 3);
    else if (dimAfterMinutes > 0 && minutes >= dimAfterMinutes) this.setShade(1 - Math.min(dimTo, brightness), 60);
  }

  /** Zwarte laag over alles: 0 = onzichtbaar, 1 = helemaal zwart; overgang in seconden. */
  setShade(opacity, seconds) {
    this.shade.style.transition = `opacity ${seconds}s ease-in-out`;
    this.shade.style.opacity = String(Math.max(0, Math.min(1, opacity)));
    document.body.classList.toggle("is-asleep", opacity >= 1);
  }

  shift() {
    const r = this.care.shiftPixels;
    const dx = Math.round(Math.random() * r * 2 - r);
    const dy = Math.round(Math.random() * r * 2 - r);
    this.target.style.transform = `translate(${dx}px, ${dy}px)`;
  }
};
