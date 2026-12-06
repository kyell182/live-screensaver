/* Vrije ruimte per schijf. */
class DisksWidget extends LiveSaver.Widget {
  static id = "disks";
  static source = "disks";
  static title = "Schijven";

  build() {
    this.showPending();
  }

  update({ disks }) {
    const { h } = LiveSaver.dom;
    const f = LiveSaver.format;

    const rows = (disks || []).map((d) => {
      const bar = new LiveSaver.Bar();
      bar.set(d.percentUsed);
      return h("div", "row fit-item", [
        h("div", "row__head", [
          h("span", "row__name", d.label ? `${d.name} ${d.label}` : d.name),
          h("span", "row__value", `${f.bytes(d.freeBytes)} vrij`),
        ]),
        bar.el,
      ]);
    });
    this.body.replaceChildren(...rows);
  }
}
LiveSaver.registerWidget(DisksWidget);
