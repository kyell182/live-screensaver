/*
 * Demo-modus: speelt het programma na met voorbeeldgegevens.
 * Opties via de URL, bv. index.html?accent=ff2e88&layout=minimal&widgets=clock,date,weather
 * Plugins testen: index.html?plugins=luchtkwaliteit,aftellen (uit de map plugins/ van het project)
 * Groep testen:   index.html?plugins=tailscale,netbird&group=Homelab:hosts,proxmox,tailscale,netbird
 */
LiveSaver.Demo = class Demo {
  static DEFAULT_ZONES = {
    clock: "center", date: "center", greeting: "topLeft", message: "center",
    weather: "topRight", forecast: "topRight", media: "bottomLeft",
    cpu: "bottomRight", memory: "bottomRight", gpu: "bottomRight", uptime: "bottomRight",
    disks: "bottomRight", network: "bottomRight", battery: "topLeft",
    calendar: "topLeft", news: "bottomLeft", hosts: "topLeft", proxmox: "topLeft", "proxmox-history": "bottomRight",
  };

  static MINIMAL = ["clock", "date", "weather", "media", "message"];

  constructor(handler) {
    this.handler = handler;
    this.params = new URLSearchParams(location.search);
    this.startedAt = Date.now();
    this.pluginIds = (this.params.get("plugins") || "").split(",").filter(Boolean);
    // ?group=Homelab:hosts,proxmox,tailscale  → die widgets delen één wisselende plek
    const [groupName, groupIds] = (this.params.get("group") || "").split(":");
    this.group = { name: groupName, ids: (groupIds || "").split(",").filter(Boolean) };
  }

  async start() {
    this.manifests = await this.loadManifests();
    this.handler({ type: "config", config: this.buildConfig() });
    this.pushAll();
    setInterval(() => this.pushAll(), 2000);
  }

  /** Leest widget.json van elke plugin, zodat ook "scripts" en "options" kloppen. */
  async loadManifests() {
    const typeIds = [...new Set(this.pluginIds.map((id) => id.split("~")[0]))];
    const entries = await Promise.all(typeIds.map(async (id) => {
      try {
        const response = await fetch(`../../plugins/${id}/widget.json`);
        return [id, await response.json()];
      } catch {
        return [id, {}];
      }
    }));
    return new Map(entries);
  }

  /** "bambu~2" = tweede exemplaar van de plugin bambu (zoals in de app). */
  pluginAsset(id) {
    const [typeId, key] = id.split("~");
    const manifest = this.manifests.get(typeId) || {};
    const base = `../../plugins/${typeId}/`;
    const scripts = manifest.scripts?.length ? manifest.scripts : [manifest.script || "widget.js"];
    return {
      id,
      typeId,
      name: key ? `Printer ${key}` : "",
      scriptUrls: scripts.map((script) => base + script),
      styleUrl: base + (manifest.style || "widget.css"),
      source: `plugin:${id}`,
      options: manifest.options || {},
    };
  }

  buildConfig() {
    const layout = this.params.get("layout") || "full";
    const requested = this.params.get("widgets");
    let ids = requested ? requested.split(",") : Object.keys(Demo.DEFAULT_ZONES);
    if (layout === "minimal") ids = ids.filter((id) => Demo.MINIMAL.includes(id));

    const withGroup = (w) => (this.group.ids.includes(w.id) ? { ...w, group: this.group.name } : w);
    return {
      accent: `#${this.params.get("accent") || "00e5ff"}`,
      use24Hour: this.params.get("h12") === null,
      showSeconds: true,
      userName: this.params.get("name") ?? "Kyell",
      message: this.params.get("message") ?? "",
      care: this.care(),
      widgets: ids.map((id) => ({ id, zone: Demo.DEFAULT_ZONES[id] || "center" }))
        .concat(this.pluginIds.map((id) => ({ id, zone: "topLeft" })))
        .map(withGroup),
      plugins: this.pluginIds.map((id) => this.pluginAsset(id)),
      monitor: { index: 0, isPrimary: true, layout },
      demo: true,
      audioBackground: this.params.has("spectrum"),
      edit: this.params.has("edit") ? this.editConfig() : null,
    };
  }

  /**
   * ?panel=oled → schermbescherming van dat soort scherm uitproberen; ?care=snel → in seconden i.p.v. minuten.
   * Zonder ?panel geen bescherming (handig tijdens het ontwerpen).
   */
  care() {
    const panel = this.params.get("panel");
    if (!panel) return null;
    const profiles = {
      lcd: [120, 4, 1, 0, 1, 0], miniled: [120, 4, 0.9, 0, 0.9, 0],
      oled: [30, 12, 1, 10, 0.6, 30], plasma: [30, 12, 0.9, 10, 0.6, 30],
    };
    const [shiftSeconds, shiftPixels, brightness, dimAfterMinutes, dimTo, blackAfterMinutes] = profiles[panel] || profiles.lcd;
    const fast = this.params.get("care") === "snel" ? 1 / 60 : 1;
    return {
      shiftSeconds: fast === 1 ? shiftSeconds : 2,
      shiftPixels, brightness, dimTo,
      dimAfterMinutes: dimAfterMinutes * fast, blackAfterMinutes: blackAfterMinutes * fast,
    };
  }

  /** ?edit=1 → de editor uitproberen in de browser. */
  editConfig() {
    const ids = Object.keys(Demo.DEFAULT_ZONES).concat(this.pluginIds);
    return {
      profile: "primary",
      startFromAutomatic: true,
      available: ids.map((id) => ({
        id,
        label: LiveSaver.typeOf(id)?.title || id,
        category: this.pluginIds.includes(id) ? "Plugins" : "Widgets",
        group: this.group.ids.includes(id) ? this.group.name : null,
      })),
    };
  }

  pushAll() {
    const data = LiveSaver.demoData;
    const sources = {
      weather: data.weather(), media: data.media(this.startedAt), system: data.system(),
      disks: data.disks(), network: data.network(), battery: data.battery(), calendar: data.calendar(),
      news: data.news(), ping: data.ping(), proxmox: data.proxmox(), "proxmox-history": data["proxmox-history"](),
    };
    for (const [source, payload] of Object.entries(sources)) this.handler({ type: "data", source, payload });

    // Plugins mogen zelf voorbeeldgegevens leveren via "static demo() { ... }".
    for (const id of this.pluginIds) {
      const type = LiveSaver.typeOf(id);
      if (type?.demo) this.handler({ type: "data", source: `plugin:${id}`, payload: type.demo() });
    }
  }
};
