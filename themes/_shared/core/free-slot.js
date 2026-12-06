/*
 * Een vrij geplaatst vak (eigen indeling). Plaats en grootte in procent van het scherm,
 * zodat dezelfde indeling werkt op 1080p, 4K of ultrawide.
 */
LiveSaver.FreeSlot = class FreeSlot {
  static create(stage, rect) {
    const slot = LiveSaver.dom.h("div", "free-slot");
    FreeSlot.place(slot, rect);
    stage.append(slot);
    return slot;
  }

  static place(slot, { x, y, width, height }) {
    Object.assign(slot.style, { left: `${x}%`, top: `${y}%`, width: `${width}%`, height: `${height}%` });
  }

  /** Leest de huidige plaats terug uit de stijl (in procent). */
  static read(slot) {
    const n = (v) => parseFloat(v) || 0;
    return { x: n(slot.style.left), y: n(slot.style.top), width: n(slot.style.width), height: n(slot.style.height) };
  }
};
