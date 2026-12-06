/*
 * Maakt één vak in de editor versleepbaar en van grootte veranderbaar.
 * Werkt in procent van het scherm en klikt vast op een raster van 0,5%.
 */
LiveSaver.SlotHandle = class SlotHandle {
  static GRID = 0.5;
  static MIN_SIZE = 4;

  constructor(slot, box, editor) {
    this.slot = slot;
    this.box = box;
    this.editor = editor;
    this.addChrome();
    slot.addEventListener("pointerdown", (e) => this.onPointerDown(e));
  }

  addChrome() {
    const { h } = LiveSaver.dom;
    this.remove = h("button", "edit-chrome edit-remove", "✕");
    this.remove.title = "Verwijderen";
    this.remove.addEventListener("pointerdown", (e) => e.stopPropagation());
    this.remove.addEventListener("click", () => this.editor.removeBox(this.box));

    this.grip = h("span", "edit-chrome edit-grip");
    this.grip.title = "Sleep om de grootte te wijzigen";

    const label = h("span", "edit-chrome edit-label", this.editor.labelFor(this.box));
    this.slot.append(label, this.remove, this.grip);
  }

  onPointerDown(event) {
    if (event.button !== 0) return;
    event.preventDefault();
    this.editor.select(this.box);

    const mode = event.target === this.grip ? "resize" : "move";
    const start = { px: event.clientX, py: event.clientY, ...this.box };
    const stage = this.editor.stageRect();
    this.slot.setPointerCapture(event.pointerId);
    this.slot.classList.add("is-dragging");

    const onMove = (e) => {
      const dx = ((e.clientX - start.px) / stage.width) * 100;
      const dy = ((e.clientY - start.py) / stage.height) * 100;
      if (mode === "move") this.moveTo(start.x + dx, start.y + dy);
      else this.resizeTo(start.width + dx, start.height + dy);
    };
    const onUp = () => {
      this.slot.removeEventListener("pointermove", onMove);
      this.slot.removeEventListener("pointerup", onUp);
      this.slot.classList.remove("is-dragging");
      this.editor.commit();
    };
    this.slot.addEventListener("pointermove", onMove);
    this.slot.addEventListener("pointerup", onUp);
  }

  moveTo(x, y) {
    this.box.x = SlotHandle.clamp(SlotHandle.snap(x), 0, 100 - this.box.width);
    this.box.y = SlotHandle.clamp(SlotHandle.snap(y), 0, 100 - this.box.height);
    this.apply();
  }

  resizeTo(width, height) {
    this.box.width = SlotHandle.clamp(SlotHandle.snap(width), SlotHandle.MIN_SIZE, 100 - this.box.x);
    this.box.height = SlotHandle.clamp(SlotHandle.snap(height), SlotHandle.MIN_SIZE, 100 - this.box.y);
    this.apply();
  }

  nudge(dx, dy) {
    this.moveTo(this.box.x + dx, this.box.y + dy);
  }

  apply() {
    LiveSaver.FreeSlot.place(this.slot, this.box);
    LiveSaver.requestFit?.();
  }

  static snap(value) {
    return Math.round(value / SlotHandle.GRID) * SlotHandle.GRID;
  }

  static clamp(value, min, max) {
    return Math.min(Math.max(value, min), max);
  }
};
