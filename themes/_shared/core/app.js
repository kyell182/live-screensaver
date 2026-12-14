/*
 * De pagina-app: bouwt de widgets op volgens de configuratie en verdeelt binnenkomende gegevens.
 * Een thema levert enkel HTML met zones: <div class="zone" data-zone="topLeft"></div> enz.
 * Heeft een widget een "rect" (eigen indeling), dan komt hij in een vrij geplaatst vak.
 */
LiveSaver.App = class App {
  constructor(root) {
    this.root = root;
    this.widgets = [];
    this.groups = new Map(); // groepsnaam → LiveSaver.WidgetGroup
    this.bySource = new Map();
    this.lastData = new Map(); // bron → laatste gegevens (voor opnieuw opbouwen in de editor)
    this.pending = []; // gegevens die binnenkomen vóór de configuratie
  }

  start() {
    new LiveSaver.Bridge().connect((message) => this.onMessage(message));
    this.startClock();
  }

  onMessage(message) {
    if (message.type === "config") this.applyConfig(message.config);
    else if (message.type === "data") this.onData(message.source, message.payload);
  }

  async applyConfig(config) {
    document.documentElement.style.setProperty("--accent", config.accent);
    document.body.dataset.layout = config.monitor?.layout || "full";
    document.body.classList.toggle("is-demo", Boolean(config.demo));

    this.plugins = new LiveSaver.PluginLoader(config.plugins);
    await this.plugins.loadAll();

    this.config = config; // vanaf nu komen gegevens rechtstreeks binnen
    this.render(config.widgets);
    this.startFitter();

    this.startSpectrum(config);
    if (config.care) new LiveSaver.ScreenCare(this.root, config.care).start();
    this.pending.splice(0).forEach(({ source, payload }) => this.onData(source, payload));
    if (config.edit) new LiveSaver.LayoutEditor(this, config.edit).start();
  }

  /** (Her)bouwt alle widgets. De editor gebruikt dit na toevoegen, verwijderen of ongedaan maken. */
  render(placements) {
    this.clear();
    for (const placement of placements) this.addWidget(placement);
    this.markEmptyZones();
    for (const [source, payload] of this.lastData) this.dispatch(source, payload);
    LiveSaver.requestFit?.();
  }

  clear() {
    this.widgets = [];
    this.groups.clear();
    this.bySource.clear();
    this.root.querySelectorAll("[data-zone]").forEach((zone) => zone.replaceChildren());
    this.root.querySelectorAll(".free-slot").forEach((slot) => slot.remove());
  }

  addWidget({ id, zone, group, rect }) {
    const Type = LiveSaver.typeOf(id);
    const zoneEl = this.root.querySelector(`[data-zone="${zone}"]`) || this.root.querySelector('[data-zone="center"]');
    if (!Type || (!zoneEl && !rect)) return;

    const container = () => (rect ? LiveSaver.FreeSlot.create(this.root, rect) : zoneEl);
    const target = group ? this.groupFor(group, container) : null;

    const plugin = this.plugins.get(id);
    const widget = new Type({ config: this.config, options: plugin?.options || {}, settings: plugin?.settings || {}, instanceName: plugin?.name || "" });
    widget.el.dataset.instance = id;
    widget.mount(target ? target.zoneElement : container());
    target?.add(widget);
    this.widgets.push(widget);
    if (!target) widget.el.dataset.order = this.widgets.length; // prioriteit voor de ZoneFitter

    const source = Type.source || plugin?.source;
    if (source) {
      if (!this.bySource.has(source)) this.bySource.set(source, []);
      this.bySource.get(source).push(widget);
    }
  }

  /** Een groep staat op de plek van zijn eerste widget; volgende leden komen erbij. */
  groupFor(name, makeContainer) {
    const key = name.trim().toLowerCase();
    if (!this.groups.has(key)) {
      const group = new LiveSaver.WidgetGroup(name.trim());
      group.el.dataset.order = this.widgets.length + 1; // plek van zijn eerste lid
      makeContainer().append(group.el);
      this.groups.set(key, group);
    }
    return this.groups.get(key);
  }

  /**
   * Regenboog-spectrummeter: op elk <canvas data-spectrum> dat een thema zelf meebrengt, en als achtergrond
   * als "Geluidsmeter op de achtergrond" aan staat (en het thema er nog geen heeft).
   */
  startSpectrum(config) {
    if (config.audioBackground && !document.querySelector("[data-spectrum]")) {
      const canvas = document.createElement("canvas");
      canvas.className = "spectrum-bg";
      canvas.dataset.spectrum = "";
      canvas.setAttribute("aria-hidden", "true");
      document.body.prepend(canvas);
    }
    for (const canvas of document.querySelectorAll("[data-spectrum]")) {
      new LiveSaver.Spectrum(canvas, { simulate: Boolean(config.demo) }).start();
    }
  }

  onData(source, payload) {
    if (!this.config) {
      this.pending.push({ source, payload });
      return;
    }
    this.lastData.set(source, payload);
    this.dispatch(source, payload);
    // Ook voor scripts van het thema zelf (bv. VU-meters die "audio" gebruiken, zie theme.json "sources").
    window.dispatchEvent(new CustomEvent("livesaver:data", { detail: { source, payload } }));
    LiveSaver.requestFit?.();
  }

  dispatch(source, payload) {
    for (const widget of this.bySource.get(source) || []) {
      try {
        widget.update(payload);
      } catch (err) {
        console.error(`Widget ${widget.constructor.id} faalde`, err);
      }
    }
  }

  startFitter() {
    const fitter = new LiveSaver.ZoneFitter(this.root);
    fitter.start();
    // Widgets die van grootte veranderen, vragen een nieuwe pasbeurt (max. één per frame).
    let queued = false;
    LiveSaver.requestFit = () => {
      if (queued) return;
      queued = true;
      requestAnimationFrame(() => { queued = false; fitter.fitAll(); });
    };
  }

  /** Elke seconde, precies op de seconde. */
  startClock() {
    const tickWidgets = () => {
      const now = new Date();
      for (const widget of this.widgets) {
        try { widget.tick(now); } catch (err) { console.error(err); }
      }
    };
    const run = () => {
      tickWidgets();
      for (const group of this.groups.values()) group.tick();
      setTimeout(run, 1000 - (Date.now() % 1000) + 5);
    };
    run();
    // Klaargezet scherm (snel vergrendelen) wordt zichtbaar: meteen de juiste tijd, niet pas bij de volgende tik.
    document.addEventListener("visibilitychange", () => { if (!document.hidden) tickWidgets(); });
  }

  markEmptyZones() {
    this.root.querySelectorAll("[data-zone]").forEach((zone) => {
      zone.classList.toggle("is-empty", zone.children.length === 0);
    });
  }
};

const startLiveSaver = () => new LiveSaver.App(document.querySelector("[data-stage]") || document.body).start();
if (document.readyState === "loading") document.addEventListener("DOMContentLoaded", startLiveSaver);
else startLiveSaver();
