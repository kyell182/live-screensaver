/* Ongedaan maken voor de editor: bewaart kopieën van de indeling. */
LiveSaver.LayoutHistory = class LayoutHistory {
  static LIMIT = 60;

  constructor() {
    this.states = [];
  }

  push(boxes) {
    this.states.push(JSON.stringify(boxes));
    if (this.states.length > LayoutHistory.LIMIT) this.states.shift();
  }

  /** Geeft de vorige indeling terug, of null als er niets meer ongedaan te maken is. */
  undo() {
    if (this.states.length < 2) return null;
    this.states.pop();
    return JSON.parse(this.states[this.states.length - 1]);
  }
};
