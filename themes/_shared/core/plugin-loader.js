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
    await Promise.all([...this.plugins.values()].map((p) => this.load(p)));
  }

  async load(plugin) {
    if (plugin.styleUrl) this.addStyle(plugin.styleUrl);
    try {
      await this.addScript(plugin.scriptUrl);
    } catch {
      console.error(`Plugin ${plugin.id} kon niet laden (${plugin.scriptUrl})`);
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
