/*
 * Eén netwerkinterface in de netwerkwidget: soort, naam (of wifi-netwerk met signaal), eigen
 * snelheid, en een regel met de gegevens die de gebruiker wil tonen (IP, gateway, DNS, ...).
 * Velden die verborgen zijn, komen als null binnen en verschijnen dus gewoon niet.
 */
LiveSaver.NetworkInterfaceRow = {
  KINDS: { ethernet: "LAN", wifi: "WIFI", vpn: "VPN", virtual: "VIRT" },

  render(i) {
    const { h } = LiveSaver.dom;
    const f = LiveSaver.format;
    const row = h("div", `net-if net-if--${i.kind}${i.isMain ? " is-main" : ""} fit-item`, [
      h("div", "net-if__head", [
        h("span", "net-if__kind", LiveSaver.NetworkInterfaceRow.KINDS[i.kind] || i.kind.toUpperCase()),
        h("span", "net-if__name", i.ssid || i.name),
        i.signalBars !== null && i.signalBars !== undefined ? LiveSaver.NetworkInterfaceRow.bars(i.signalBars) : null,
        h("span", "net-if__rate", `↓ ${f.bitrate(i.downBytesPerSec)}  ↑ ${f.bitrate(i.upBytesPerSec)}`),
      ]),
    ]);
    const details = LiveSaver.NetworkInterfaceRow.details(i);
    if (details) row.append(h("div", "net-if__details", details));
    return row;
  },

  details(i) {
    const f = LiveSaver.format;
    const parts = [
      i.ipv4,
      i.gateway ? `gw ${i.gateway}` : null,
      i.dns?.length ? `DNS ${i.dns.join(", ")}` : null,
      i.linkBitsPerSec ? `link ${f.bitrate(i.linkBitsPerSec / 8)}` : null,
      i.ipv6,
      i.mac,
    ].filter(Boolean);
    return parts.join(" · ");
  },

  /** Signaalsterkte (0–5 bij Windows) als 4 streepjes. */
  bars(level) {
    const { h } = LiveSaver.dom;
    const filled = Math.round((level / 5) * 4);
    return h("span", "net-if__bars", [1, 2, 3, 4].map((n) => h("i", n <= filled ? "is-on" : null)));
  },
};
