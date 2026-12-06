/* Eigen bericht uit de instellingen, bv. "Terug om 14u". */
class MessageWidget extends LiveSaver.Widget {
  static id = "message";

  build(body) {
    const text = (this.config.message || "").trim();
    this.hide(!text);
    body.append(LiveSaver.dom.h("div", "message", text));
  }
}
LiveSaver.registerWidget(MessageWidget);
