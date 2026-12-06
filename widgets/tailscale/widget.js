/*
 * Tailscale: welke apparaten in je tailnet online zijn.
 * Gegevens: GET https://api.tailscale.com/api/v2/tailnet/-/devices (zie widget.json).
 * Opties: "onlineFirst" (standaard aan), "hideOffline".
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
    this.list = new LiveSaver.DeviceList(this.options);
    this.showPending("Tailnet ophalen…");
  }

  update(data) {
    const devices = (data.devices || []).map((d) => ({
      name: (d.name || d.hostname || "?").split(".")[0],
      os: d.os,
      ip: (d.addresses || []).find((a) => a.includes(".")),
      online: Boolean(d.connectedToControl),
      lastSeen: d.lastSeen,
    }));
    this.body.replaceChildren(...this.list.render(devices));
  }
}
LiveSaver.registerWidget(TailscaleWidget);
