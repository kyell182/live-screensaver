/*
 * Laadt de scripts en stijlen van plugin-widgets (mappen met widget.json).
 * Een plugin registreert zich net als een ingebouwde widget: LiveSaver.registerWidget(Klasse).
 */
LiveSaver.PluginLoader = class PluginLoader {
  constructor(plugins) {
    this.plugins = new Map((plugins || []).map((p) => [p.id, p]));
  }

  get(id) {
    return this.plugins.get(id);
  }

  async loadAll() {
    // Exemplaren van dezelfde plugin delen hun scripts: elk bestand maar één keer laden.
    const unique = new Map();
    for (const p of this.plugins.values()) if (!unique.has(p.typeId || p.id)) unique.set(p.typeId || p.id, p);
    await Promise.all([...unique.values()].map((p) => this.load(p)));
  }

  async load(plugin) {
    if (plugin.styleUrl) this.addStyle(plugin.styleUrl);
    // Hulpscripts eerst, in volgorde: het laatste script registreert de widget.
    for (const url of plugin.scriptUrls || [plugin.scriptUrl]) {
      try {
        await this.addScript(url);
      } catch {
        console.error(`Plugin ${plugin.id} kon niet laden (${url})`);
        return;
      }
    }
  }

  addStyle(url) {
    const link = document.createElement("link");
    link.rel = "stylesheet";
    link.href = url;
    document.head.append(link);
  }

  addScript(url) {
    return new Promise((resolve, reject) => {
      const script = document.createElement("script");
      script.src = url;
      script.onload = resolve;
      script.onerror = reject;
      document.head.append(script);
    });
  }
};
