/*
 * Bouwstenen van de Bambu-widget. Elke functie maakt één blok, of null als er niets te tonen is.
 * Blokken met klasse "fit-item" mag de schermbeveiliging weglaten als er te weinig plaats is
 * (van onder naar boven: eerst ventilatoren, dan extra info, dan de AMS).
 */
LiveSaver.BambuView = {
  head(s, name) {
    const { h } = LiveSaver.dom;
    return h("div", "bambu__head", [
      h("span", `bambu__state bambu__state--${s.state.toLowerCase()}`, LiveSaver.BambuLabels.state(s.state)),
      h("span", "bambu__name", name),
    ]);
  },

  stage(s) {
    const label = LiveSaver.BambuLabels.STAGES[s.stage];
    return label && s.state !== "IDLE" && s.state !== "FINISH" ? LiveSaver.dom.h("div", "bambu__stage", label) : null;
  },

  progress(s, use24Hour) {
    const busy = ["RUNNING", "PAUSE", "PREPARE", "FINISH"].includes(s.state);
    if (!busy) return null;

    const { h } = LiveSaver.dom;
    const bar = new LiveSaver.Bar();
    bar.set(s.percent);

    const details = [`${s.percent}%`];
    if (s.state !== "FINISH" && s.remainingMinutes > 0) {
      const eta = new Date(Date.now() + s.remainingMinutes * 60000);
      details.push(`nog ${LiveSaver.format.duration(s.remainingMinutes * 60)}`);
      details.push(`klaar om ${LiveSaver.format.time(eta, use24Hour)}`);
    }
    return h("div", "bambu__progress", [
      s.file ? h("div", "bambu__file", s.file) : null,
      bar.el,
      h("div", "bambu__details", [
        h("span", null, details.join(" · ")),
        s.totalLayers ? h("span", null, `laag ${s.layer}/${s.totalLayers}`) : null,
      ]),
    ]);
  },

  alerts(s) {
    const { h } = LiveSaver.dom;
    const lines = [];
    if (s.error) lines.push(`Fout ${s.error.toString(16).toUpperCase().padStart(8, "0")}`);
    if (s.alerts.length) lines.push(`${s.alerts.length} melding${s.alerts.length > 1 ? "en" : ""}: ${s.alerts[0]}`);
    return lines.length ? h("div", "bambu__alert", lines.join(" · ")) : null;
  },

  temperatures(s) {
    const { h } = LiveSaver.dom;
    const show = (label, t) =>
      t ? h("span", "bambu__pair", [
        h("span", "bambu__label", label),
        h("b", null, `${Math.round(t.current)}°`),
        t.target ? h("span", "bambu__muted", `/${Math.round(t.target)}°`) : null,
      ]) : null;
    return LiveSaver.BambuView.row([show("Nozzle", s.nozzle), show("Bed", s.bed), show("Kamer", s.chamber)]);
  },

  trays(s) {
    if (!s.trays.length) return null;
    const { h } = LiveSaver.dom;
    const spools = s.trays.map((t) => {
      const spool = h("span", `bambu__spool${t.active ? " is-active" : ""}${t.color ? "" : " is-empty"}`);
      if (t.color) spool.style.background = t.color;
      const caption = t.remain !== null ? `${t.type} ${t.remain}%` : t.type || "–";
      return h("span", "bambu__tray", [spool, h("span", "bambu__tray-type", caption)]);
    });
    const climate = s.amsUnits.map((u) => [u.humidity !== null ? `${u.humidity}% RV` : null, u.temp !== null ? `${Math.round(u.temp)}°` : null]
      .filter(Boolean).join(" · ")).filter(Boolean);
    return h("div", "bambu__ams fit-item", [
      h("div", "bambu__spools", spools),
      climate.length ? h("div", "bambu__muted bambu__small", `AMS ${climate.join(" | ")}`) : null,
    ]);
  },

  info(s) {
    const { h } = LiveSaver.dom;
    const speed = LiveSaver.BambuLabels.SPEEDS[s.speed.level];
    const pair = (label, value) => (value ? h("span", "bambu__pair", [h("span", "bambu__label", label), value]) : null);
    return LiveSaver.BambuView.row([
      pair("Snelheid", speed ? `${speed}${s.speed.percent && s.speed.percent !== 100 ? ` ${s.speed.percent}%` : ""}` : ""),
      pair("Licht", s.light === null ? "" : s.light === "on" ? "aan" : "uit"),
      pair("Nozzle", s.nozzleSize),
      pair("Wifi", s.wifi),
    ], "fit-item");
  },

  fans(s) {
    const { h } = LiveSaver.dom;
    const pair = (label, value) => (value !== null ? h("span", "bambu__pair", [h("span", "bambu__label", label), `${value}%`]) : null);
    return LiveSaver.BambuView.row([pair("Koelfan", s.fans.part), pair("Hulpfan", s.fans.aux), pair("Kamerfan", s.fans.chamber)], "fit-item");
  },

  /** Rij met paren; null als er geen enkel paar is. */
  row(pairs, extraClass = "") {
    const filled = pairs.filter(Boolean);
    return filled.length ? LiveSaver.dom.h("div", `bambu__row ${extraClass}`.trim(), filled) : null;
  },
};
