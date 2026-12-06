/*
 * Voorbeeldplugin zonder databron: telt af naar een datum uit widget.json ("options").
 * Pas "title" en "date" aan in widget.json – opnieuw bouwen is niet nodig.
 */
class AftellenWidget extends LiveSaver.Widget {
  static id = "aftellen";

  build(body) {
    this.text = LiveSaver.dom.h("div", "countdown");
    this.target = new Date(this.options.date || "2026-12-25T00:00:00");
    body.append(this.text);
  }

  tick(now) {
    if (!this.text) return;
    const ms = this.target - now;
    const title = this.options.title || "Doel";

    if (ms <= 0) {
      this.text.textContent = `${title} is begonnen!`;
      return;
    }
    const days = Math.floor(ms / 86400000);
    const hours = Math.floor((ms % 86400000) / 3600000);
    const minutes = Math.floor((ms % 3600000) / 60000);
    this.text.textContent = `Nog ${days}d ${hours}u ${minutes}m tot ${title}`;
  }
}
LiveSaver.registerWidget(AftellenWidget);
