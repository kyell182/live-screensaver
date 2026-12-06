/* Batterij; verbergt zichzelf op een pc zonder batterij. */
class BatteryWidget extends LiveSaver.Widget {
  static id = "battery";
  static source = "battery";
  static title = "Batterij";

  build(body) {
    const { h } = LiveSaver.dom;
    this.value = h("div", "stat", "–");
    this.bar = new LiveSaver.Bar();
    this.note = h("div", "stat__note", "");
    body.append(this.value, this.bar.el, this.note);
    this.hide(true); // pas tonen als we weten dat er een batterij is
  }

  update(b) {
    this.hide(!b.hasBattery);
    if (!b.hasBattery) return;

    this.value.textContent = `${b.percent}%`;
    this.bar.set(b.percent);
    this.el.classList.toggle("is-low", b.percent <= 15 && !b.pluggedIn);
    this.note.textContent = b.charging
      ? "Aan het opladen"
      : b.pluggedIn
        ? "Aangesloten"
        : b.remainingMinutes
          ? `Nog ${LiveSaver.format.duration(b.remainingMinutes * 60)}`
          : "Op batterij";
  }
}
LiveSaver.registerWidget(BatteryWidget);
