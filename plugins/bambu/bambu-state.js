/*
 * Leest het (samengevoegde) statusbericht van een Bambu Lab-printer uit tot een eenvoudig object.
 * Werkt met de klassieke velden (X1/P1/A1) én met het nieuwere "device"-blok (H2-reeks),
 * waar huidige en doeltemperatuur samen in één getal zitten.
 */
LiveSaver.BambuState = {
  read(report) {
    const p = report?.print || {};
    const S = LiveSaver.BambuState;
    return {
      state: String(p.gcode_state || "IDLE").toUpperCase(),
      stage: Number(p.stg_cur ?? -1),
      percent: Number(p.mc_percent ?? 0),
      remainingMinutes: Number(p.mc_remaining_time ?? 0),
      layer: Number(p.layer_num ?? 0),
      totalLayers: Number(p.total_layer_num ?? 0),
      file: S.fileName(p.subtask_name || p.gcode_file || ""),
      error: Number(p.print_error ?? 0),
      alerts: (p.hms || []).map(S.hmsCode),
      nozzle: S.temperature(p.nozzle_temper, p.nozzle_target_temper, p.device?.extruder?.info?.[0]?.temp),
      bed: S.temperature(p.bed_temper, p.bed_target_temper, p.device?.bed?.info?.temp),
      chamber: S.temperature(p.chamber_temper, null, p.device?.ctc?.info?.temp),
      fans: {
        part: S.fanPercent(p.cooling_fan_speed),
        aux: S.fanPercent(p.big_fan1_speed),
        chamber: S.fanPercent(p.big_fan2_speed),
      },
      speed: { level: Number(p.spd_lvl ?? 0), percent: Number(p.spd_mag ?? 0) },
      wifi: p.wifi_signal ? String(p.wifi_signal) : "",
      light: (p.lights_report || []).find((l) => l.node === "chamber_light")?.mode ?? null,
      nozzleSize: p.nozzle_diameter ? `${p.nozzle_diameter} mm` : "",
      trays: S.trays(p),
      amsUnits: S.amsUnits(p),
    };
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

  /** Ventilatoren komen door als 0–15; null als de printer dat veld niet stuurt. */
  fanPercent(raw) {
    if (raw === undefined || raw === null || raw === "") return null;
    return Math.round((Number(raw) / 15) * 10) * 10;
  },

  fileName(raw) {
    return String(raw).split(/[\\/]/).pop().replace(/\.(gcode|3mf)$/i, "");
  },

  /** HMS-melding als de code die Bambu op zijn wiki gebruikt, bv. 0300_0100_0001_0007. */
  hmsCode({ attr = 0, code = 0 }) {
    const hex = (n) => (n >>> 0).toString(16).toUpperCase().padStart(4, "0");
    return [attr >>> 16, attr & 0xffff, code >>> 16, code & 0xffff].map(hex).join("_");
  },

  /** AMS-spoelen + externe spoel, met kleur, soort, rest en of ze nu gebruikt worden. */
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
      remain: Number(tray.remain) >= 0 ? Number(tray.remain) : null,
      active: isActive,
    };
  },

  /** Vochtigheid en temperatuur per AMS (nieuwere firmware stuurt een echt percentage). */
  amsUnits(p) {
    return (p.ams?.ams || []).map((unit) => ({
      humidity: unit.humidity_raw !== undefined ? Number(unit.humidity_raw) : null,
      temp: unit.temp !== undefined && Number(unit.temp) > 0 ? Number(unit.temp) : null,
    })).filter((u) => u.humidity !== null || u.temp !== null);
  },
};
