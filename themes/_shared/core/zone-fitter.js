/*
 * Zorgt dat widgets nooit afgesneden worden of over elkaar of over de klok vallen.
 *
 * Links en rechts worden elk als één kolom bekeken (bovenste + onderste hoek samen):
 *   - de hoeken mogen groeien tot ze elkaar raken, zodat vrije ruimte niet verloren gaat;
 *   - ze blijven weg van de klok in het midden als die er horizontaal mee overlapt;
 *   - past het niet, dan wordt eerst de langste lijst ingekort (regels met klasse "fit-item",
 *     minstens één per lijst), over beide hoeken heen;
 *   - pas als er niets meer in te korten valt, verdwijnt een hele widget, laagste prioriteit eerst.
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
    this.fitColumn(this.zone("topLeft"), this.zone("bottomLeft"));
    this.fitColumn(this.zone("topRight"), this.zone("bottomRight"));
    this.root.querySelectorAll(".free-slot").forEach((slot) => this.fitSlot(slot));
  }

  /** Vrij vak (eigen indeling): lijsten inkorten tot de inhoud in het vak past. */
  fitSlot(slot) {
    const overflowing = () => this.visibleWidgets(slot).some((w) => w.scrollHeight > w.clientHeight + 1);
    for (let guard = 0; guard < 200 && overflowing(); guard++) {
      const victim = this.longestListItem([slot]);
      if (!victim) return; // niets meer in te korten: de rest valt weg onder de rand
      victim.classList.add(ZoneFitter.HIDDEN);
    }
  }

  fitColumn(top, bottom) {
    const zones = [top, bottom].filter(Boolean);
    for (let guard = 0; guard < 500 && this.columnOverflows(top, bottom); guard++) {
      const victim = this.longestListItem(zones) || this.lowestPriorityWidget(zones);
      if (!victim) return;
      victim.classList.add(ZoneFitter.HIDDEN);
    }
  }

  columnOverflows(top, bottom) {
    const stage = this.root.getBoundingClientRect();
    const center = this.centerContent();
    const topBox = top && this.contentBox(top);
    const bottomBox = bottom && this.contentBox(bottom);
    const gap = ZoneFitter.GAP;

    if (topBox) {
      if (topBox.bottom > stage.bottom - gap) return true;
      if (center && this.overlapsX(center, topBox) && topBox.bottom > center.top - gap) return true;
      if (this.outsideSides(top)) return true;
    }
    if (bottomBox) {
      if (bottomBox.top < stage.top + gap) return true;
      if (center && this.overlapsX(center, bottomBox) && bottomBox.top < center.bottom + gap) return true;
      if (this.outsideSides(bottom)) return true;
    }
    return Boolean(topBox && bottomBox && topBox.bottom + gap > bottomBox.top);
  }

  /** Onderste regel van de langste lijst; bij gelijke lengte die met de laagste prioriteit. */
  longestListItem(zones) {
    let best = null;
    let bestCount = 1;
    for (const widget of this.widgetsByPriority(zones).reverse()) {
      const items = [...widget.querySelectorAll(".fit-item")]
        .filter((i) => i.offsetParent !== null && !i.classList.contains(ZoneFitter.HIDDEN));
      if (items.length > bestCount) {
        best = items[items.length - 1];
        bestCount = items.length;
      }
    }
    return best;
  }

  lowestPriorityWidget(zones) {
    return this.widgetsByPriority(zones).pop() || null;
  }

  /** Zichtbare widgets in volgorde van de instellingenlijst (data-order, gezet door de app). */
  widgetsByPriority(zones) {
    return zones
      .flatMap((zone) => this.visibleWidgets(zone))
      .sort((a, b) => Number(a.dataset.order || 0) - Number(b.dataset.order || 0));
  }

  visibleWidgets(zone) {
    return [...zone.children].filter(
      (w) => w.classList.contains("widget") && !w.hidden && !w.classList.contains(ZoneFitter.HIDDEN)
    );
  }

  /** Rechthoek rond de zichtbare widgets van een zone, of null als hij leeg is. */
  contentBox(zone) {
    const rects = this.visibleWidgets(zone).map((w) => w.getBoundingClientRect());
    if (rects.length === 0) return null;
    return {
      top: Math.min(...rects.map((r) => r.top)),
      bottom: Math.max(...rects.map((r) => r.bottom)),
      left: Math.min(...rects.map((r) => r.left)),
      right: Math.max(...rects.map((r) => r.right)),
    };
  }

  centerContent() {
    const center = this.zone("center");
    return center ? this.contentBox(center) : null;
  }

  outsideSides(zone) {
    const box = zone.getBoundingClientRect();
    return this.visibleWidgets(zone).some((w) => {
      const r = w.getBoundingClientRect();
      return r.left < box.left - 1 || r.right > box.right + 1;
    });
  }

  overlapsX(a, b) {
    return a.left < b.right && a.right > b.left;
  }

  zone(name) {
    return this.root.querySelector(`[data-zone="${name}"]`);
  }
};
