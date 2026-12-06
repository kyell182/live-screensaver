/* Eén globale naamruimte voor alles van LiveSaver. */
window.LiveSaver = window.LiveSaver || {
  widgetTypes: new Map(),

  /** Registreer een widgetklasse (zie widget.js). */
  registerWidget(type) {
    this.widgetTypes.set(type.id, type);
  },
};
