/*
 * Gedeelde weergave voor lijsten met netwerkapparaten (Tailscale, NetBird, ...).
 * Een widget zet zijn eigen API-antwoord om naar
 *   { name, os, ip, online, lastSeen }
 * en laat de opmaak aan deze klasse over.
 */
LiveSaver.DeviceList = class DeviceList {
  /** options: { onlineFirst = true, hideOffline = false } */
  constructor(options = {}) {
    this.onlineFirst = options.onlineFirst !== false;
    this.hideOffline = Boolean(options.hideOffline);
  }

  /** Geeft de elementen terug om in de widget-body te zetten. */
  render(devices) {
    const { h } = LiveSaver.dom;
    const visible = this.sort(devices.filter((d) => !this.hideOffline || d.online));
    const online = devices.filter((d) => d.online).length;
    return [h("div", "devices__summary", `${online} van ${devices.length} online`), ...visible.map((d) => this.row(d))];
  }

  row(device) {
    const { h } = LiveSaver.dom;
    return h("div", `host fit-item ${device.online ? "host--up" : "host--down"}`, [
      h("span", "host__dot"),
      h("span", "host__name", [h("span", null, device.name), h("span", "devices__os", device.os || "")]),
      h("span", "host__ms", device.online ? device.ip || "" : DeviceList.since(device.lastSeen)),
    ]);
  }

  sort(devices) {
    const byName = (a, b) => a.name.localeCompare(b.name);
    return this.onlineFirst
      ? devices.sort((a, b) => Number(b.online) - Number(a.online) || byName(a, b))
      : devices.sort(byName);
  }

  /** "5m geleden", "3u geleden", "2d geleden" – alleen de grootste eenheid. */
  static since(iso) {
    if (!iso) return "offline";
    const minutes = Math.max(0, Math.floor((Date.now() - new Date(iso)) / 60000));
    if (minutes < 60) return `${minutes}m geleden`;
    if (minutes < 1440) return `${Math.floor(minutes / 60)}u geleden`;
    return `${Math.floor(minutes / 1440)}d geleden`;
  }
};
