/* Eén globale naamruimte voor alles van LiveSaver. */
window.LiveSaver = window.LiveSaver || {
  widgetTypes: new Map(),

  /** Registreer een widgetklasse (zie widget.js). */
  registerWidget(type) {
    this.widgetTypes.set(type.id, type);
  },

  /** Widgettype bij een widget-id; "bambu~2" (tweede exemplaar van een plugin) geeft het type "bambu". */
  typeOf(id) {
    return this.widgetTypes.get(id) || this.widgetTypes.get(String(id).split("~")[0]);
  },
};
