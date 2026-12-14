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

/**
 * Een vraag aan het programma met een antwoord, bv. Bridge.request("proxmox-console", { vm: "101" }).
 * Geeft een Promise met het resultaat, of een fout met een uitleg die je zo kunt tonen.
 */
LiveSaver.Bridge.nextRequestId = 0;
LiveSaver.Bridge.request = function request(type, data = {}) {
  if (!LiveSaver.Bridge.isHosted) return Promise.reject(new Error("Werkt alleen in LiveSaver zelf (niet in de browser-demo)."));
  const id = ++LiveSaver.Bridge.nextRequestId;
  const webview = window.chrome.webview;
  return new Promise((resolve, reject) => {
    const onReply = (event) => {
      const m = event.data;
      if (m?.type !== "reply" || m.id !== id) return;
      webview.removeEventListener("message", onReply);
      if (m.ok) resolve(m.result);
      else reject(new Error(m.error || "Onbekende fout"));
    };
    webview.addEventListener("message", onReply);
    webview.postMessage({ type, id, ...data });
  });
};
