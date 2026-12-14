/*
 * Live venster: elke webpagina als achtergrond of als blok (zie LiveSaver.LiveFrame in themes/_shared/core).
 * Alle instellingen komen uit het tabblad Plugins (this.settings).
 */
class LiveVensterWidget extends LiveSaver.Widget {
  static id = "live-venster";

  build() {
    const url = (this.settings.adres || "").trim();
    new LiveSaver.LiveFrame(url, LiveSaver.LiveFrame.optionsFrom(this.settings)).mount(this);
  }
}
LiveSaver.registerWidget(LiveVensterWidget);
