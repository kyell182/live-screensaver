/* Komende afspraken. */
class CalendarWidget extends LiveSaver.Widget {
  static id = "calendar";
  static source = "calendar";
  static title = "Agenda";
  static icon = LiveSaver.icons.calendar;

  build() {
    this.showPending("Agenda laden…");
  }

  update({ events }) {
    const { h } = LiveSaver.dom;
    const f = LiveSaver.format;

    if (!events || events.length === 0) {
      this.body.replaceChildren(h("div", "widget__pending", "Geen afspraken"));
      return;
    }

    const rows = events.map((e) => {
      const start = new Date(e.start);
      const when = e.allDay ? "hele dag" : f.time(start, this.config.use24Hour);
      return h("div", "event fit-item", [
        h("div", "event__when", [h("span", "event__day", f.relativeDay(start)), h("span", "event__time", when)]),
        h("div", "event__what", [
          h("span", "event__title", e.title),
          e.location ? h("span", "event__location", e.location) : null,
        ]),
      ]);
    });
    this.body.replaceChildren(...rows);
  }
}
LiveSaver.registerWidget(CalendarWidget);
