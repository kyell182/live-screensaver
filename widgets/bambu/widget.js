/*
 * Bambu Lab-printer (H2S, H2D, X1, P1, A1): status, voortgang, temperaturen en AMS.
 * Live via MQTT op de printer zelf (zie widget.json). Vul IP, serienummer en toegangscode in
 * bij Instellingen → Plugins.
 */
class BambuWidget extends LiveSaver.Widget {
  static id = "bambu";
  static title = "3D-printer";

  static demo() {
    return {
      print: {
        gcode_state: "RUNNING", mc_percent: 62, mc_remaining_time: 83, layer_num: 214, total_layer_num: 348,
        subtask_name: "pi5-display-case_v3.3mf", nozzle_temper: 219.6, nozzle_target_temper: 220,
        bed_temper: 64.8, bed_target_temper: 65, chamber_temper: 34, print_error: 0,
        ams: {
          tray_now: "1",
          ams: [{ id: "0", tray: [
            { id: "0", tray_color: "161616FF", tray_type: "PLA", remain: 70 },
            { id: "1", tray_color: "00B4E6FF", tray_type: "PETG", remain: 45 },
            { id: "2", tray_color: "F2F2F2FF", tray_type: "PLA", remain: 90 },
            { id: "3", tray_color: "00000000", tray_type: "" },
          ] }],
        },
      },
    };
  }

  build() {
    this.showPending("Verbinden met de printer…");
  }

  update(report) {
    const s = LiveSaver.BambuState.read(report);
    const { h } = LiveSaver.dom;
    const busy = ["RUNNING", "PAUSE", "PREPARE"].includes(s.state);

    const parts = [
      h("div", "bambu__head", [
        h("span", `bambu__state bambu__state--${s.state.toLowerCase()}`, LiveSaver.BambuState.label(s.state)),
        h("span", "bambu__name", this.options.name || ""),
      ]),
      busy || s.state === "FINISH" ? this.progress(s) : null,
      s.error ? h("div", "bambu__error", `Foutcode ${s.error.toString(16).toUpperCase()}`) : null,
      this.temperatures(s),
      s.trays.length ? this.trays(s.trays) : null,
    ];
    this.body.replaceChildren(...parts.filter(Boolean));
  }

  progress(s) {
    const { h } = LiveSaver.dom;
    const bar = new LiveSaver.Bar();
    bar.set(s.percent);

    const details = [`${s.percent}%`];
    if (s.state !== "FINISH" && s.remainingMinutes > 0) {
      const eta = new Date(Date.now() + s.remainingMinutes * 60000);
      details.push(`nog ${LiveSaver.format.duration(s.remainingMinutes * 60)}`);
      details.push(`klaar om ${LiveSaver.format.time(eta, this.config.use24Hour)}`);
    }

    return h("div", "bambu__progress", [
      s.file ? h("div", "bambu__file", s.file) : null,
      bar.el,
      h("div", "bambu__details", [
        h("span", null, details.join(" · ")),
        s.totalLayers ? h("span", null, `laag ${s.layer}/${s.totalLayers}`) : null,
      ]),
    ]);
  }

  temperatures(s) {
    const { h } = LiveSaver.dom;
    const show = (label, t) =>
      t ? h("span", "bambu__temp", [
        h("span", "bambu__temp-label", label),
        h("b", null, `${Math.round(t.current)}°`),
        t.target ? h("span", "bambu__temp-target", `/${Math.round(t.target)}°`) : null,
      ]) : null;
    return h("div", "bambu__temps", [show("Nozzle", s.nozzle), show("Bed", s.bed), show("Kamer", s.chamber)]);
  }

  trays(trays) {
    const { h } = LiveSaver.dom;
    return h("div", "bambu__ams", trays.map((t) => {
      const spool = h("span", `bambu__spool${t.active ? " is-active" : ""}${t.color ? "" : " is-empty"}`);
      if (t.color) spool.style.background = t.color;
      spool.title = t.type;
      return h("span", "bambu__tray", [spool, h("span", "bambu__tray-type", t.type || "–")]);
    }));
  }
}
LiveSaver.registerWidget(BambuWidget);
