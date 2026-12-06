/*
 * NetBird: welke peers in je netwerk verbonden zijn.
 * Gegevens: GET <beheer-URL>/api/peers (zie widget.json). Werkt met NetBird Cloud
 * (https://api.netbird.io) en met een eigen NetBird-server.
 * Opties: "onlineFirst" (standaard aan), "hideOffline".
 */
class NetbirdWidget extends LiveSaver.Widget {
  static id = "netbird";
  static title = "NetBird";
  static icon = LiveSaver.icons.server;

  static demo() {
    const ago = (min) => new Date(Date.now() - min * 60000).toISOString();
    return [
      { name: "proxmox", os: "Debian GNU/Linux 12", ip: "100.92.10.1", connected: true, last_seen: ago(0) },
      { name: "predator-kyell", os: "Windows 11", ip: "100.92.10.2", connected: true, last_seen: ago(0) },
      { name: "pi5", os: "Raspbian 12", ip: "100.92.10.3", connected: false, last_seen: ago(1440) },
    ];
  }

  build() {
    this.list = new LiveSaver.DeviceList(this.options);
    this.showPending("NetBird ophalen…");
  }

  /** De API geeft rechtstreeks een lijst peers terug. */
  update(peers) {
    const devices = (Array.isArray(peers) ? peers : []).map((p) => ({
      name: p.name || p.hostname || "?",
      os: p.os,
      ip: p.ip,
      online: Boolean(p.connected),
      lastSeen: p.last_seen,
    }));
    this.body.replaceChildren(...this.list.render(devices));
  }
}
LiveSaver.registerWidget(NetbirdWidget);
