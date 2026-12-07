/*
 * Bambu Lab-printer (H2S, H2D, X1, P1, A1): status, fase, voortgang, temperaturen, AMS en meer.
 * Live via MQTT op de printer zelf (zie widget.json). Meerdere printers? Voeg ze toe in
 * Instellingen → Plugins ("+ Nog een ... toevoegen"); elk exemplaar heeft eigen gegevens.
 */
class BambuWidget extends LiveSaver.Widget {
  static id = "bambu";
  static title = "3D-printer";

  static demo() {
    return {
      print: {
        gcode_state: "RUNNING", stg_cur: 0, mc_percent: 62, mc_remaining_time: 83, layer_num: 214, total_layer_num: 348,
        subtask_name: "pi5-display-case_v3.3mf", nozzle_temper: 219.6, nozzle_target_temper: 220,
        bed_temper: 64.8, bed_target_temper: 65, chamber_temper: 34, print_error: 0, hms: [],
        cooling_fan_speed: "15", big_fan1_speed: "10", big_fan2_speed: "5",
        spd_lvl: 2, spd_mag: 100, wifi_signal: "-52dBm", nozzle_diameter: "0.4",
        lights_report: [{ node: "chamber_light", mode: "on" }],
        ams: {
          tray_now: "1",
          ams: [{ id: "0", humidity_raw: "18", temp: "26.4", tray: [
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
    const v = LiveSaver.BambuView;
    const name = this.instanceName ? "" : this.options.name || ""; // de naam van een exemplaar staat al in de kop

    const blocks = [
      v.head(s, name),
      v.stage(s),
      v.progress(s, this.config.use24Hour),
      v.alerts(s),
      v.temperatures(s),
      v.trays(s),
      v.info(s),
      v.fans(s),
    ];
    this.body.replaceChildren(...blocks.filter(Boolean));
  }
}
LiveSaver.registerWidget(BambuWidget);
