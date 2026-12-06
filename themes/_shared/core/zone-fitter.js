/*
 * Zorgt dat widgets nooit afgesneden worden of over elkaar of over de klok vallen.
 *
 * Elke hoekzone krijgt een beschikbare hoogte:
 *   - tot aan de inhoud in het midden (klok), als die er horizontaal mee overlapt;
 *   - tot halverwege het scherm als de andere hoek aan dezelfde kant ook widgets heeft,
 *     anders mag hij doorlopen tot de onderkant/bovenkant.
 *
 * Past het niet, dan worden eerst lijsten korter (regels met klasse "fit-item", minstens één
 * per lijst) en pas daarna verdwijnen hele widgets, laagste prioriteit eerst.
 */
LiveSaver.ZoneFitter = class ZoneFitter {
  static INTERVAL_MS = 3000;
  static HIDDEN = "is-fit-hidden";
  static GAP = 16;

  constructor(root) {
    this.root = root;
  }

  start() {
    this.fitAll();
    setInterval(() => this.fitAll(), ZoneFitter.INTERVAL_MS);
    window.addEventListener("resize", () => this.fitAll());
  }

  fitAll() {
    this.root.querySelectorAll(`.${ZoneFitter.HIDDEN}`).forEach((el) => el.classList.remove(ZoneFitter.HIDDEN));
    for (const zone of this.root.querySelectorAll("[data-zone]")) {
      if (zone.dataset.zone !== "center") this.fit(zone);
    }
  }

  fit(zone) {
    const limits = this.limitsFor(zone.dataset.zone);
    while (this.overflows(zone, limits)) {
      const victim = this.lastTrimmableItem(zone) || this.visibleWidgets(zone).pop();
      if (!victim) return;
      victim.classList.add(ZoneFitter.HIDDEN);
    }
  }

  /** Bovenste en onderste grens (in px) voor de widgets van deze zone. */
  limitsFor(name) {
    const isTop = name.startsWith("top");
    const side = name.endsWith("Left") ? "Left" : "Right";
    const opposite = this.zone((isTop ? "bottom" : "top") + side);
    const stage = this.root.getBoundingClientRect();
    const own = this.zone(name).getBoundingClientRect();

    let top = isTop ? own.top : stage.top + ZoneFitter.GAP;
    let bottom = isTop ? stage.bottom - ZoneFitter.GAP : own.bottom;

    if (opposite && this.visibleWidgets(opposite).length > 0) {
      const middle = (stage.top + stage.bottom) / 2;
      if (isTop) bottom = Math.min(bottom, middle - ZoneFitter.GAP / 2);
      else top = Math.max(top, middle + ZoneFitter.GAP / 2);
    }

    const center = this.centerContent();
    if (center && center.left < own.right && center.right > own.left) {
      if (isTop) bottom = Math.min(bottom, center.top - ZoneFitter.GAP);
      else top = Math.max(top, center.bottom + ZoneFitter.GAP);
    }
    return { top, bottom, left: own.left, right: own.right };
  }

  /** Rechthoek rond de zichtbare widgets in het midden, of null. */
  centerContent() {
    const center = this.zone("center");
    const rects = center ? this.visibleWidgets(center).map((w) => w.getBoundingClientRect()) : [];
    if (rects.length === 0) return null;
    return {
      top: Math.min(...rects.map((r) => r.top)),
      bottom: Math.max(...rects.map((r) => r.bottom)),
      left: Math.min(...rects.map((r) => r.left)),
      right: Math.max(...rects.map((r) => r.right)),
    };
  }

  lastTrimmableItem(zone) {
    for (const widget of this.visibleWidgets(zone).reverse()) {
      const items = [...widget.querySelectorAll(".fit-item")].filter((i) => !i.classList.contains(ZoneFitter.HIDDEN));
      if (items.length > 1) return items[items.length - 1];
    }
    return null;
  }

  visibleWidgets(zone) {
    return [...zone.children].filter((w) => !w.hidden && !w.classList.contains(ZoneFitter.HIDDEN));
  }

  overflows(zone, limits) {
    return this.visibleWidgets(zone).some((child) => {
      const r = child.getBoundingClientRect();
      return r.top < limits.top - 1 || r.bottom > limits.bottom + 1 || r.left < limits.left - 1 || r.right > limits.right + 1;
    });
  }

  zone(name) {
    return this.root.querySelector(`[data-zone="${name}"]`);
  }
};
