/*
 * Bewerkmodus van een thema: widgets vrij plaatsen, groter/kleiner maken, toevoegen en verwijderen.
 *
 * Model: een lijst "vakken" { ids, group, x, y, width, height } in procent van het scherm.
 * Een vak bevat één widget, of meerdere als ze een groep vormen (wisselende tabs).
 * Na elke wijziging gaat de indeling als { type: "layout", items } naar het programma.
 */
LiveSaver.LayoutEditor = class LayoutEditor {
  static NEW_BOX = { x: 38, y: 38, width: 24, height: 22 };
  static MEASURE_DELAY_MS = 1500;

  constructor(app, edit) {
    this.app = app;
    this.edit = edit;
    this.labels = new Map(edit.available.map((w) => [w.id, w.label]));
    this.groupOf = new Map(edit.available.map((w) => [w.id, w.group || null]));
    this.history = new LiveSaver.LayoutHistory();
    this.boxes = [];
    this.handles = [];
    this.selected = null;
  }

  start() {
    document.body.classList.add("is-editing");
    this.palette = new LiveSaver.WidgetPalette(this, this.edit.available);
    document.addEventListener("keydown", (e) => this.onKey(e));
    this.app.root.addEventListener("pointerdown", (e) => {
      if (e.target === this.app.root) this.select(null);
    });

    if (this.edit.startFromAutomatic) {
      // Eerst de huidige automatische indeling tonen, dan omzetten naar vrije vakken.
      setTimeout(() => this.load(this.measureAutomaticLayout()), LayoutEditor.MEASURE_DELAY_MS);
    } else {
      this.load(this.boxesFromPlacements(this.app.config.widgets));
    }
  }

  load(boxes) {
    this.boxes = boxes;
    this.commit();
  }

  /** Na elke wijziging: opnieuw tekenen, onthouden voor ongedaan maken en doorsturen. */
  commit({ record = true } = {}) {
    this.render();
    if (record) this.history.push(this.boxes);
    LiveSaver.Bridge.send({ type: "layout", items: this.items() });
  }

  render() {
    const selectedIds = this.selected?.ids.join(",");
    this.app.render(this.placements());
    this.handles = this.boxes
      .map((box) => [box, this.slotOf(box)])
      .filter(([, slot]) => slot) // bv. een plugin die niet meer bestaat
      .map(([box, slot]) => new LiveSaver.SlotHandle(slot, box, this));
    this.select(this.boxes.find((b) => b.ids.join(",") === selectedIds) || null);
  }

  // ---------- acties ----------

  addWidget(id) {
    const group = this.groupOf.get(id);
    const existing = group && this.boxes.find((b) => b.group === group);
    if (existing) existing.ids.push(id);
    else this.boxes.push({ ids: [id], group, ...this.freeSpot() });
    this.selected = existing || this.boxes[this.boxes.length - 1];
    this.commit();
  }

  removeBox(box) {
    this.boxes = this.boxes.filter((b) => b !== box);
    this.selected = null;
    this.commit();
  }

  undo() {
    const previous = this.history.undo();
    if (!previous) return;
    this.boxes = previous;
    this.selected = null;
    this.commit({ record: false });
  }

  select(box) {
    this.selected = box;
    this.handles.forEach((h) => h.slot.classList.toggle("is-selected", h.box === box));
  }

  onKey(event) {
    if ((event.ctrlKey || event.metaKey) && event.key.toLowerCase() === "z") {
      event.preventDefault();
      this.undo();
      return;
    }
    const handle = this.handles.find((h) => h.box === this.selected);
    if (!handle) return;

    const step = event.shiftKey ? 2 : LiveSaver.SlotHandle.GRID;
    const moves = { ArrowLeft: [-step, 0], ArrowRight: [step, 0], ArrowUp: [0, -step], ArrowDown: [0, step] };
    if (moves[event.key]) {
      event.preventDefault();
      handle.nudge(...moves[event.key]);
      clearTimeout(this.nudgeTimer);
      this.nudgeTimer = setTimeout(() => this.commit(), 400); // pas na het tikken vastleggen
    } else if (event.key === "Delete" || event.key === "Backspace") {
      event.preventDefault();
      this.removeBox(this.selected);
    }
  }

  // ---------- omzetten ----------

  placements() {
    return this.boxes.flatMap((box) =>
      box.ids.map((id) => ({
        id,
        zone: "center",
        group: box.ids.length > 1 ? box.group || "Groep" : null,
        rect: { x: box.x, y: box.y, width: box.width, height: box.height },
      }))
    );
  }

  /** Wat het programma bewaart: per widget zijn plaats (leden van een groep delen die). */
  items() {
    return this.boxes.flatMap((box) =>
      box.ids.map((id) => ({ id, x: box.x, y: box.y, width: box.width, height: box.height }))
    );
  }

  boxesFromPlacements(placements) {
    const boxes = [];
    for (const p of placements.filter((p) => p.rect)) {
      const existing = p.group && boxes.find((b) => b.group === p.group);
      if (existing) existing.ids.push(p.id);
      else boxes.push({ ids: [p.id], group: p.group || null, ...p.rect });
    }
    return boxes;
  }

  /** Meet de automatische indeling op het scherm op en maakt er vrije vakken van. */
  measureAutomaticLayout() {
    const stage = this.stageRect();
    const pct = (value, total) => Math.round((value / total) * 1000) / 10;
    const boxes = [];

    for (const el of this.app.root.querySelectorAll("[data-zone] > .widget")) {
      if (el.offsetParent === null) continue; // verborgen (paste niet)
      const r = el.getBoundingClientRect();
      const ids = el.classList.contains("widget-group")
        ? [...el.querySelectorAll("[data-widget]")].map((w) => w.dataset.widget)
        : [el.dataset.widget];
      boxes.push({
        ids,
        group: el.dataset.group || null,
        x: pct(r.left - stage.left, stage.width),
        y: pct(r.top - stage.top, stage.height),
        width: Math.max(LiveSaver.SlotHandle.MIN_SIZE, pct(r.width, stage.width)),
        height: Math.max(LiveSaver.SlotHandle.MIN_SIZE, pct(r.height, stage.height) + 1),
      });
    }
    return boxes;
  }

  // ---------- hulpjes ----------

  /** Nieuwe widgets komen in het midden, telkens wat verschoven zodat ze niet exact overlappen. */
  freeSpot() {
    const shift = (this.boxes.length % 6) * 3;
    const base = LayoutEditor.NEW_BOX;
    return { ...base, x: base.x + shift, y: base.y + shift };
  }

  slotOf(box) {
    const widget = this.app.root.querySelector(`.free-slot [data-widget="${CSS.escape(box.ids[0])}"]`);
    return widget?.closest(".free-slot") || null;
  }

  placedIds() {
    return new Set(this.boxes.flatMap((b) => b.ids));
  }

  labelFor(box) {
    const names = box.ids.map((id) => this.labels.get(id) || id);
    return box.ids.length > 1 ? `${box.group || "Groep"}: ${names.join(", ")}` : names[0];
  }

  stageRect() {
    return this.app.root.getBoundingClientRect();
  }
};
