/*
 * Proxmox-grafieken: per node CPU, geheugen en netwerk over het laatste uur, en de drukste VM's/containers
 * met hun CPU-verloop. Gegevens van de bron "proxmox-history" (RRD-gegevens van Proxmox zelf, elke minuut).
 */
class ProxmoxHistoryWidget extends LiveSaver.Widget {
  static id = "proxmox-history";
  static source = "proxmox-history";
  static title = "Proxmox · laatste uur";
  static icon = LiveSaver.icons.server;

  build() {
    this.showPending("Grafieken ophalen bij Proxmox…");
  }

  update(p) {
    this.body.replaceChildren(
      ...(p.nodes || []).map((node) => this.nodeBlock(node)),
      ...(p.guests?.length ? [this.guestList(p.guests)] : []),
    );
  }

  nodeBlock(node) {
    const { h } = LiveSaver.dom;
    const f = LiveSaver.format;
    const pick = (key) => node.points.map((pt) => pt[key]);
    const last = node.points[node.points.length - 1] || {};

    return h("div", "pve-history fit-item", [
      h("div", "row__head", [h("span", "row__name", node.name), h("span", "row__value", "node")]),
      h("div", "pve-history__charts", [
        ProxmoxHistoryWidget.chart("CPU", f.percent(last.cpu), [pick("cpu")], 100),
        ProxmoxHistoryWidget.chart("RAM", f.percent(last.memory), [pick("memory")], 100),
        ProxmoxHistoryWidget.chart("Netwerk", `↓ ${f.bitrate(last.netIn)} · ↑ ${f.bitrate(last.netOut)}`, [pick("netIn"), pick("netOut")]),
      ]),
    ]);
  }

  guestList(guests) {
    const { h } = LiveSaver.dom;
    const f = LiveSaver.format;
    return h("div", "pve-history__guests fit-item", guests.map((g) => {
      const chart = new LiveSaver.LineChart({ max: 100 });
      const cpu = g.points.map((pt) => pt.cpu);
      chart.set([cpu]);
      return h("div", "pve-history__guest", [
        h("span", "pve-history__guest-name", `${g.kind === "lxc" ? "CT" : "VM"} ${g.id} · ${g.name}`),
        chart.el,
        h("span", "row__value", f.percent(cpu[cpu.length - 1])),
      ]);
    }));
  }

  static chart(label, value, series, max = null) {
    const { h } = LiveSaver.dom;
    const chart = new LiveSaver.LineChart({ max });
    chart.set(series);
    return h("div", "pve-history__chart", [
      h("div", "pve-history__label", [h("span", null, label), h("span", "row__value", value)]),
      chart.el,
    ]);
  }
}
LiveSaver.registerWidget(ProxmoxHistoryWidget);
