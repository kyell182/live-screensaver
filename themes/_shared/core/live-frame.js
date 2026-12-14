/*
 * Live venster: een webpagina (dashboard, monitor, camera, ...) als achtergrond achter de widgets of als blok
 * ertussen. Gebruikt door de plugins "Live venster" en "Proxmox Monitor".
 *
 *   new LiveSaver.LiveFrame(url, LiveSaver.LiveFrame.optionsFrom(this.settings)).mount(this);
 *
 * De pagina is enkel om naar te kijken: klikken kan niet (een muisbeweging stopt de schermbeveiliging toch).
 */
LiveSaver.LiveFrame = class LiveFrame {
  static SIZES = { klein: "30vh", middel: "45vh", groot: "62vh" };
  static LOAD_TIMEOUT_MS = 20000;

  /** Instellingen van een plugin (this.settings) omzetten naar opties. */
  static optionsFrom(settings = {}) {
    return {
      mode: settings.weergave === "blok" ? "blok" : "achtergrond",
      size: settings.grootte || "middel",
      brightness: Number(settings.helderheid || 100) / 100,
      zoom: Number(settings.zoom || 100) / 100,
      refreshMinutes: Number(settings.vernieuwen || 0),
      hideWhenLocked: settings.vergrendeld === "true",
      emptyText: "Vul eerst het adres in bij Instellingen → Plugins",
    };
  }

  constructor(url, options = {}) {
    this.url = url;
    this.options = { ...LiveFrame.optionsFrom({}), ...options };
  }

  /** Zet het venster op zijn plaats: als blok in de widget, of als achtergrond over het hele scherm. */
  mount(widget) {
    const box = LiveFrame.place(widget, this.options, Boolean(this.url));
    if (box && !this.url) box.append(LiveFrame.notice(this.options.emptyText));
    else if (box) this.fill(box);
    return this;
  }

  /**
   * Het vak voor een live weergave (ook bruikbaar voor iets anders dan een iframe, zoals een VM-console):
   * een blok in de widget, een laag achter de widgets, of null als niets getoond mag worden (vergrendeld).
   * Zonder inhoud (hasContent false) altijd een blok, zodat de melding zichtbaar is.
   */
  static place(widget, options, hasContent = true) {
    if (widget.config?.locked && options.hideWhenLocked) {
      widget.el.classList.add("widget--live-hidden"); // helemaal niets tonen, ook geen leeg vak
      return null;
    }
    if (options.mode === "achtergrond" && hasContent) {
      widget.el.classList.add("widget--live-hidden"); // de widget zelf neemt geen plaats in
      const layer = LiveSaver.dom.h("div", "live-frame live-frame--background");
      layer.setAttribute("aria-hidden", "true");
      const stage = document.querySelector("[data-stage]") || document.querySelector(".stage");
      if (stage) stage.before(layer);
      else document.body.prepend(layer);
      return layer;
    }
    const box = LiveSaver.dom.h("div", "live-frame");
    box.style.setProperty("--live-height", LiveFrame.SIZES[options.size] || LiveFrame.SIZES.middel);
    widget.body.append(box);
    return box;
  }

  /** Iframe met zoom, helderheid, laadmelding en (optioneel) periodiek vernieuwen. */
  fill(box) {
    const { zoom, brightness, refreshMinutes } = this.options;
    box.style.setProperty("--live-zoom", String(zoom));
    box.style.setProperty("--live-brightness", String(brightness));

    const frame = document.createElement("iframe");
    frame.className = "live-frame__page";
    frame.referrerPolicy = "no-referrer";
    frame.allow = "autoplay; fullscreen";
    frame.tabIndex = -1;
    const waiting = LiveFrame.notice("Laden…");
    box.append(frame, waiting);

    const slow = setTimeout(() => (waiting.textContent = "Nog aan het laden… is het adres bereikbaar vanaf deze pc?"), LiveFrame.LOAD_TIMEOUT_MS);
    frame.addEventListener("load", () => {
      clearTimeout(slow);
      waiting.remove();
    }, { once: true });
    frame.src = this.url;

    if (refreshMinutes > 0) setInterval(() => (frame.src = this.url), refreshMinutes * 60000);
  }

  static notice(text) {
    return LiveSaver.dom.h("div", "live-frame__notice", text);
  }
};
