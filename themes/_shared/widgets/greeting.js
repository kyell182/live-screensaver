/* "Goedenavond, Kyell" – past zich aan het uur aan. */
class GreetingWidget extends LiveSaver.Widget {
  static id = "greeting";

  build(body) {
    this.text = LiveSaver.dom.h("div", "greeting");
    body.append(this.text);
  }

  tick(now) {
    if (!this.text) return;
    const hour = now.getHours();
    const part =
      hour < 6 ? "Goedenacht" : hour < 12 ? "Goedemorgen" : hour < 18 ? "Goedemiddag" : "Goedenavond";
    const name = (this.config.userName || "").trim();
    this.text.textContent = name ? `${part}, ${name}` : part;
  }
}
LiveSaver.registerWidget(GreetingWidget);
