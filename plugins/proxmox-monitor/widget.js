/*
 * Proxmox Monitor: een scherm van je monitor (github.com/kyell182/proxmox-monitor), net zoals op een tv.
 * Koppelen gebeurt in het tabblad Plugins met een code; daarna staat de schermsleutel in this.settings.sleutel.
 * Het scherm kan alleen kijken: geen login, geen knoppen.
 */
class ProxmoxMonitorWidget extends LiveSaver.Widget {
  static id = "proxmox-monitor";

  build() {
    const options = {
      ...LiveSaver.LiveFrame.optionsFrom(this.settings),
      emptyText: "Nog niet gekoppeld: klik op Koppelen bij Instellingen → Plugins → Proxmox Monitor",
    };
    new LiveSaver.LiveFrame(this.screenUrl(), options).mount(this);
  }

  /**
   * De schermlink zoals de monitor hem maakt: https://monitor/#scherm=<sleutel>, met ?doorzichtig ervoor als het
   * scherm geen eigen achtergrond mag tekenen. Leeg zolang niet gekoppeld.
   */
  screenUrl() {
    const address = (this.settings.adres || "").trim().replace(/\/+$/, "");
    const key = (this.settings.sleutel || "").trim();
    const transparent = this.settings.doorzichtig !== "false" ? "?doorzichtig" : "";
    return address && key ? `${address}/${transparent}#scherm=${key}` : "";
  }
}
LiveSaver.registerWidget(ProxmoxMonitorWidget);
