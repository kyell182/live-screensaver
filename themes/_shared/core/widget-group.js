/*
 * Een groep widgets die samen één plek delen en vanzelf wisselen, als tabs.
 * Klikken kan niet in een schermbeveiliging (elke beweging sluit hem af), dus de tabs draaien
 * automatisch rond. Een balkje onder de actieve tab toont wanneer de volgende komt.
 */
LiveSaver.WidgetGroup = class WidgetGroup {
  static ROTATE_SECONDS = 10;

  constructor(name) {
    const { h } = LiveSaver.dom;
    this.name = name;
    this.members = [];
    this.active = 0;
    this.secondsLeft = WidgetGroup.ROTATE_SECONDS;

    this.tabs = h("div", "widget-group__tabs");
    this.content = h("div", "widget-group__content");
    this.el = h("section", "widget widget-group", [this.tabs, this.content]);
    this.el.dataset.group = name;
  }

  /** Voegt een widget toe; zijn eigen kop verbergt de CSS, de tab neemt die rol over. */
  add(widget) {
    const tab = LiveSaver.dom.h("span", "widget-group__tab", widget.constructor.title || widget.constructor.id);
    tab.append(LiveSaver.dom.h("span", "widget-group__timer"));
    this.tabs.append(tab);
    this.members.push({ widget, tab });
    this.show(this.active);
  }

  get zoneElement() {
    return this.content;
  }

  /** Elke seconde vanuit de app. */
  tick() {
    if (this.members.length < 2) return;
    this.secondsLeft -= 1;
    if (this.secondsLeft <= 0) this.show((this.active + 1) % this.members.length);
    this.updateTimer();
  }

  show(index) {
    this.active = index;
    this.secondsLeft = WidgetGroup.ROTATE_SECONDS;
    this.members.forEach(({ widget, tab }, i) => {
      widget.el.classList.toggle("is-inactive", i !== index);
      tab.classList.toggle("is-active", i === index);
    });
    this.updateTimer();
    LiveSaver.requestFit?.();
  }

  updateTimer() {
    const current = this.members[this.active];
    if (!current) return;
    const done = 1 - this.secondsLeft / WidgetGroup.ROTATE_SECONDS;
    current.tab.querySelector(".widget-group__timer").style.transform = `scaleX(${done})`;
    this.members.forEach(({ tab }, i) => {
      if (i !== this.active) tab.querySelector(".widget-group__timer").style.transform = "scaleX(0)";
    });
  }
};
