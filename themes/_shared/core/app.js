/*
 * De pagina-app: bouwt de widgets op volgens de configuratie en verdeelt binnenkomende gegevens.
 * Een thema levert enkel HTML met zones: <div class="zone" data-zone="topLeft"></div> enz.
 */
LiveSaver.App = class App {
  constructor(root) {
    this.root = root;
    this.widgets = [];
    this.bySource = new Map();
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
    for (const placement of config.widgets) this.addWidget(placement);
    this.markEmptyZones();
    const fitter = new LiveSaver.ZoneFitter(this.root);
    fitter.start();
    // Widgets die van grootte veranderen, vragen een nieuwe pasbeurt (max. één per frame).
    let queued = false;
    LiveSaver.requestFit = () => {
      if (queued) return;
      queued = true;
      requestAnimationFrame(() => { queued = false; fitter.fitAll(); });
    };

    if (config.burnInProtection) new LiveSaver.BurnInShifter(this.root).start();
    this.pending.splice(0).forEach(({ source, payload }) => this.onData(source, payload));
  }

  addWidget({ id, zone }) {
    const Type = LiveSaver.widgetTypes.get(id);
    const zoneEl = this.root.querySelector(`[data-zone="${zone}"]`) || this.root.querySelector('[data-zone="center"]');
    if (!Type || !zoneEl) return;

    const plugin = this.plugins.get(id);
    const widget = new Type({ config: this.config, options: plugin?.options || {} });
    widget.mount(zoneEl);
    this.widgets.push(widget);

    const source = Type.source || plugin?.source;
    if (source) {
      if (!this.bySource.has(source)) this.bySource.set(source, []);
      this.bySource.get(source).push(widget);
    }
  }

  onData(source, payload) {
    if (!this.config) {
      this.pending.push({ source, payload });
      return;
    }
    for (const widget of this.bySource.get(source) || []) {
      try {
        widget.update(payload);
      } catch (err) {
        console.error(`Widget ${widget.constructor.id} faalde`, err);
      }
    }
    LiveSaver.requestFit?.();
  }

  /** Elke seconde, precies op de seconde. */
  startClock() {
    const run = () => {
      const now = new Date();
      for (const widget of this.widgets) {
        try { widget.tick(now); } catch (err) { console.error(err); }
      }
      setTimeout(run, 1000 - (Date.now() % 1000) + 5);
    };
    run();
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
