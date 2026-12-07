/*
 * Netwerk: totale download/upload met een grafiekje van de laatste 2 minuten, en daaronder
 * elke interface die je in de instellingen aanzet (LAN, wifi, VPN zoals Tailscale/NetBird).
 */
class NetworkWidget extends LiveSaver.Widget {
  static id = "network";
  static source = "network";
  static title = "Netwerk";
  static HISTORY = 60;

  build(body) {
    const { h, svg } = LiveSaver.dom;
    this.history = [];
    this.down = h("span", "net__value", "–");
    this.up = h("span", "net__value", "–");
    this.meta = h("div", "net__meta", "");
    this.spark = h("div", "net__spark");
    this.list = h("div", "net__list");

    body.append(
      h("div", "net__rates", [
        h("div", "net__rate", [svg(LiveSaver.icons.down), this.down]),
        h("div", "net__rate", [svg(LiveSaver.icons.up), this.up]),
      ]),
      this.spark,
      this.list,
      this.meta
    );
  }

  update(n) {
    const f = LiveSaver.format;
    this.down.textContent = f.bitrate(n.downBytesPerSec);
    this.up.textContent = f.bitrate(n.upBytesPerSec);
    this.el.classList.toggle("is-offline", !n.online);
    this.renderInterfaces(n);

    this.history.push(n.downBytesPerSec || 0);
    if (this.history.length > NetworkWidget.HISTORY) this.history.shift();
    this.drawSpark();
  }

  /** Lijst van interfaces; oudere gegevens zonder lijst tonen enkel de hoofdverbinding. */
  renderInterfaces(n) {
    const interfaces = n.interfaces || [];
    this.list.replaceChildren(...interfaces.map((i) => LiveSaver.NetworkInterfaceRow.render(i)));

    const notes = [];
    if (!n.online) notes.push("Geen verbinding");
    else if (!interfaces.length) notes.push([n.adapter, n.ipv4].filter(Boolean).join(" · "));
    if (n.hiddenCount) notes.push(`${n.hiddenCount} verborgen`);
    this.meta.textContent = notes.join(" · ");
  }

  drawSpark() {
    const max = Math.max(...this.history, 1);
    const step = 100 / (NetworkWidget.HISTORY - 1);
    const offset = NetworkWidget.HISTORY - this.history.length;
    const points = this.history
      .map((v, i) => `${((i + offset) * step).toFixed(1)},${(28 - (v / max) * 26).toFixed(1)}`)
      .join(" ");
    this.spark.innerHTML =
      `<svg viewBox="0 0 100 30" preserveAspectRatio="none"><polyline points="${points}"/></svg>`;
  }
}
LiveSaver.registerWidget(NetworkWidget);
