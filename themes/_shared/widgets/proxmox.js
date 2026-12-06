/* Proxmox: per node CPU en geheugen, plus aantal draaiende VM's/containers. */
class ProxmoxWidget extends LiveSaver.Widget {
  static id = "proxmox";
  static source = "proxmox";
  static title = "Proxmox";
  static icon = LiveSaver.icons.server;

  build() {
    this.showPending("Verbinden met Proxmox…");
  }

  update(p) {
    const { h } = LiveSaver.dom;
    const f = LiveSaver.format;

    const nodes = (p.nodes || []).map((n) => {
      const cpu = new LiveSaver.Bar();
      const mem = new LiveSaver.Bar();
      cpu.set(n.cpuPercent);
      mem.set(n.memoryPercent);
      return h("div", `pve-node fit-item ${n.online ? "" : "pve-node--down"}`, [
        h("div", "row__head", [
          h("span", "row__name", n.name),
          h("span", "row__value", n.online ? `up ${f.duration(n.uptimeSeconds)}` : "offline"),
        ]),
        h("div", "pve-node__bars", [
          h("span", "pve-node__label", `CPU ${f.percent(n.cpuPercent)}`), cpu.el,
          h("span", "pve-node__label", `RAM ${f.percent(n.memoryPercent)}`), mem.el,
        ]),
      ]);
    });

    this.body.replaceChildren(
      ...nodes,
      h("div", "pve-guests", `${p.guestsRunning} van ${p.guestsTotal} VM's/containers actief`)
    );
  }
}
LiveSaver.registerWidget(ProxmoxWidget);
