/*
 * Tailscale: welke apparaten in je tailnet online zijn.
 * Gegevens: GET https://api.tailscale.com/api/v2/tailnet/-/devices (zie widget.json).
 *
 * options.onlineFirst  – online apparaten bovenaan (standaard aan)
 * options.hideOffline  – offline apparaten niet tonen
 */
class TailscaleWidget extends LiveSaver.Widget {
  static id = "tailscale";
  static title = "Tailscale";
  static icon = LiveSaver.icons.server;

  static demo() {
    const ago = (min) => new Date(Date.now() - min * 60000).toISOString();
    return {
      devices: [
        { name: "proxmox.tail1234.ts.net", os: "linux", addresses: ["100.101.1.10"], connectedToControl: true, lastSeen: ago(0) },
        { name: "predator-kyell.tail1234.ts.net", os: "windows", addresses: ["100.101.1.20"], connectedToControl: true, lastSeen: ago(0) },
        { name: "pixel.tail1234.ts.net", os: "android", addresses: ["100.101.1.30"], connectedToControl: false, lastSeen: ago(185) },
      ],
    };
  }

  build() {
    this.showPending("Tailnet ophalen…");
  }

  update(data) {
    const devices = this.sort((data.devices || []).filter((d) => !this.options.hideOffline || d.connectedToControl));
    const online = devices.filter((d) => d.connectedToControl).length;
    const { h } = LiveSaver.dom;

    this.body.replaceChildren(
      h("div", "ts__summary", `${online} van ${devices.length} online`),
      ...devices.map((d) => this.row(d))
    );
  }

  row(device) {
    const { h } = LiveSaver.dom;
    const online = device.connectedToControl;
    const ip = (device.addresses || []).find((a) => a.includes(".")) || "";
    return h("div", `host fit-item ${online ? "host--up" : "host--down"}`, [
      h("span", "host__dot"),
      h("span", "host__name", [h("span", null, this.shortName(device)), h("span", "ts__os", device.os || "")]),
      h("span", "host__ms", online ? ip : this.lastSeen(device.lastSeen)),
    ]);
  }

  sort(devices) {
    const byName = (a, b) => this.shortName(a).localeCompare(this.shortName(b));
    if (this.options.onlineFirst === false) return devices.sort(byName);
    return devices.sort((a, b) => Number(b.connectedToControl) - Number(a.connectedToControl) || byName(a, b));
  }

  shortName(device) {
    return (device.name || device.hostname || "?").split(".")[0];
  }

  lastSeen(iso) {
    if (!iso) return "offline";
    const seconds = (Date.now() - new Date(iso)) / 1000;
    return `${LiveSaver.format.duration(seconds)} geleden`;
  }
}
LiveSaver.registerWidget(TailscaleWidget);
