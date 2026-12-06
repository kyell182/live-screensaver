/*
 * Verbinding met het programma (WebView2). Buiten LiveSaver – bv. als je een thema
 * gewoon in Chrome/Edge opent om te ontwerpen – valt hij terug op demo-gegevens.
 */
LiveSaver.Bridge = class Bridge {
  static get isHosted() {
    return Boolean(window.chrome && window.chrome.webview);
  }

  /** Bericht naar het programma (bv. de editor die een nieuwe indeling meldt). */
  static send(message) {
    if (Bridge.isHosted) window.chrome.webview.postMessage(message);
    else window.__liveSaverSent = message; // demo-modus: bijhouden voor tests
  }

  /** handler(message) krijgt { type: "config", config } en { type: "data", source, payload }. */
  connect(handler) {
    if (Bridge.isHosted) {
      window.chrome.webview.addEventListener("message", (event) => handler(event.data));
      window.chrome.webview.postMessage({ type: "ready" });
    } else {
      new LiveSaver.Demo(handler).start();
    }
  }
};
