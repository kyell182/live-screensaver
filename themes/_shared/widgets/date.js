/* Datum voluit + weeknummer. */
class DateWidget extends LiveSaver.Widget {
  static id = "date";

  build(body) {
    const { h } = LiveSaver.dom;
    this.day = h("span", "date__long");
    this.week = h("span", "date__week");
    body.append(h("div", "date", [this.day, this.week]));
  }

  tick(now) {
    if (!this.day) return;
    const f = LiveSaver.format;
    this.day.textContent = f.longDate(now);
    this.week.textContent = `week ${f.isoWeek(now)}`;
  }
}
LiveSaver.registerWidget(DateWidget);
