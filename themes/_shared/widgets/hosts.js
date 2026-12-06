/* Online/offline-status van je apparaten. */
class HostsWidget extends LiveSaver.Widget {
  static id = "hosts";
  static source = "ping";
  static title = "Apparaten";
  static icon = LiveSaver.icons.server;

  build() {
    this.showPending("Apparaten pingen…");
  }

  update({ hosts }) {
    const { h } = LiveSaver.dom;
    const rows = (hosts || []).map((host) =>
      h("div", `host fit-item ${host.online ? "host--up" : "host--down"}`, [
        h("span", "host__dot"),
        h("span", "host__name", host.name),
        h("span", "host__ms", host.online ? `${host.milliseconds} ms` : "offline"),
      ])
    );
    this.body.replaceChildren(...rows);
  }
}
LiveSaver.registerWidget(HostsWidget);
