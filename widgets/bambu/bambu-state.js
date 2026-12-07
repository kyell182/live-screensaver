/*
 * Leest het (samengevoegde) statusbericht van een Bambu Lab-printer uit.
 * Werkt met de klassieke velden (X1/P1/A1) én met het nieuwere "device"-blok (H2-reeks),
 * waar huidige en doeltemperatuur samen in één getal zitten.
 */
LiveSaver.BambuState = {
  STATES: {
    IDLE: "Inactief",
    PREPARE: "Voorbereiden",
    SLICING: "Slicen",
    RUNNING: "Printen",
    PAUSE: "Gepauzeerd",
    FINISH: "Klaar",
    FAILED: "Mislukt",
  },

  read(report) {
    const p = report?.print || {};
    const nozzle = LiveSaver.BambuState.temperature(p.nozzle_temper, p.nozzle_target_temper, p.device?.extruder?.info?.[0]?.temp);
    return {
      state: String(p.gcode_state || "IDLE").toUpperCase(),
      percent: Number(p.mc_percent ?? 0),
      remainingMinutes: Number(p.mc_remaining_time ?? 0),
      layer: Number(p.layer_num ?? 0),
      totalLayers: Number(p.total_layer_num ?? 0),
      file: LiveSaver.BambuState.fileName(p.subtask_name || p.gcode_file || ""),
      error: Number(p.print_error ?? 0),
      nozzle,
      bed: LiveSaver.BambuState.temperature(p.bed_temper, p.bed_target_temper, p.device?.bed?.info?.temp),
      chamber: LiveSaver.BambuState.temperature(p.chamber_temper, null, p.device?.ctc?.info?.temp),
      trays: LiveSaver.BambuState.trays(p),
    };
  },

  label(state) {
    return LiveSaver.BambuState.STATES[state] || state.charAt(0) + state.slice(1).toLowerCase();
  },

  /** { current, target } of null. Nieuwe printers: onderste 16 bits = huidig, bovenste = doel. */
  temperature(current, target, packed) {
    if (current !== undefined && current !== null) {
      return { current: Number(current), target: target === undefined || target === null ? null : Number(target) };
    }
    if (packed === undefined || packed === null) return null;
    const value = Number(packed);
    return value > 0xffff ? { current: value & 0xffff, target: value >>> 16 } : { current: value, target: null };
  },

  fileName(raw) {
    return String(raw).split(/[\\/]/).pop().replace(/\.(gcode|3mf)$/i, "");
  },

  /** AMS-spoelen + externe spoel, met kleur en of ze nu gebruikt worden. */
  trays(p) {
    const active = String(p.ams?.tray_now ?? "255");
    const list = [];
    for (const unit of p.ams?.ams || []) {
      for (const tray of unit.tray || []) {
        const index = String(Number(unit.id) * 4 + Number(tray.id));
        list.push(LiveSaver.BambuState.tray(tray, index === active));
      }
    }
    if (p.vt_tray?.tray_type) list.push(LiveSaver.BambuState.tray(p.vt_tray, active === "254"));
    return list;
  },

  tray(tray, isActive) {
    const color = String(tray.tray_color || "");
    const empty = !tray.tray_type || /^0{6,8}$/.test(color);
    return {
      color: empty ? null : `#${color.slice(0, 6)}`,
      type: tray.tray_type || "",
      remain: tray.remain >= 0 ? Number(tray.remain) : null,
      active: isActive,
    };
  },
};
