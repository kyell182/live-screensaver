/*
 * Basisklasse voor alle widgets.
 *
 *   class MijnWidget extends LiveSaver.Widget {
 *     static id = "mijnwidget";      // zelfde id als in WidgetCatalog.cs
 *     static source = "system";      // databron, of null
 *     static title = "Mijn widget";  // kop (leeg = geen kop)
 *     build(body) { ... }            // één keer: DOM opbouwen
 *     update(payload) { ... }        // bij nieuwe gegevens
 *     tick(now) { ... }              // elke seconde (optioneel)
 *   }
 *   LiveSaver.registerWidget(MijnWidget);
 */
LiveSaver.Widget = class Widget {
  static id = "";
  static source = null;
  static title = "";
  static icon = null;

  constructor(context) {
    this.context = context; // { config }
    const type = this.constructor;
    this.el = LiveSaver.dom.h("section", `widget widget--${type.id}`);
    this.el.dataset.widget = type.id;

    if (type.title) {
      const head = LiveSaver.dom.h("header", "widget__title", [
        type.icon ? LiveSaver.dom.svg(type.icon) : null,
        LiveSaver.dom.h("span", null, this.displayTitle),
      ]);
      this.el.append(head);
    }
    this.body = LiveSaver.dom.h("div", "widget__body");
    this.el.append(this.body);
  }

  /** Kop van de widget; bij een plugin die meerdere keren mag, met de naam van het exemplaar erbij. */
  get displayTitle() {
    const name = this.context.instanceName;
    const base = this.constructor.title || this.constructor.id;
    return name ? `${base} · ${name}` : base;
  }

  /** Naam van dit exemplaar (leeg bij een gewone widget). */
  get instanceName() {
    return this.context.instanceName || "";
  }

  get config() {
    return this.context.config;
  }

  /** Ingevulde instellingen uit het tabblad Plugins (velden met "page": true) – enkel voor plugin-widgets. */
  get settings() {
    return this.context.settings || {};
  }

  /** Vrije instellingen uit widget.json ("options") – enkel voor plugin-widgets. */
  get options() {
    return this.context.options || {};
  }

  mount(zone) {
    zone.append(this.el);
    this.build(this.body);
    this.tick(new Date());
  }

  /** Toon "wachten op gegevens" tot de eerste update binnenkomt. */
  showPending(text = "Gegevens laden…") {
    this.body.replaceChildren(LiveSaver.dom.h("div", "widget__pending", text));
  }

  hide(hidden) {
    this.el.hidden = hidden;
  }

  build(body) {}
  update(payload) {}
  tick(now) {}
};
