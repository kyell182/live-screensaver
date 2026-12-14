/*
 * Proxmox VM-scherm: het echte beeld van een VM of container, live en alleen om naar te kijken.
 * LiveSaver vraagt de console aan met de API-token uit Bronnen en geeft het beeld door via een lokale brug
 * (de browser kan die token niet zelf meesturen); noVNC (map novnc/, MPL-2.0) tekent het beeld.
 * Valt de verbinding weg (VM herstart, ticket vervallen), dan probeert hij het na 15 s opnieuw.
 */
class ProxmoxConsoleWidget extends LiveSaver.Widget {
  static id = "proxmox-console";
  static folder = document.currentScript?.src.replace(/[^/]*$/, "") || "";
  static RETRY_MS = 15000;

  build() {
    this.vm = (this.settings.vm || "").trim();
    const options = {
      ...LiveSaver.LiveFrame.optionsFrom(this.settings),
      emptyText: "Vul in welke VM bij Instellingen → Plugins → Proxmox VM-scherm",
    };
    this.box = LiveSaver.LiveFrame.place(this, options, Boolean(this.vm));
    if (!this.box) return;
    if (!this.vm) return this.box.append(LiveSaver.LiveFrame.notice(options.emptyText));

    this.box.classList.add("console-frame");
    this.box.style.setProperty("--live-brightness", String(options.brightness));
    this.screen = LiveSaver.dom.h("div", "console-frame__screen");
    this.notice = LiveSaver.LiveFrame.notice("");
    this.box.append(this.screen, this.notice);
    this.connect();
  }

  async connect() {
    clearTimeout(this.retryTimer);
    this.show(`Verbinden met ${this.vm}…`);
    try {
      const { default: RFB } = await import(`${ProxmoxConsoleWidget.folder}novnc/core/rfb.js`);
      const access = await LiveSaver.Bridge.request("proxmox-console", { vm: this.vm });
      this.screen.replaceChildren();
      const rfb = new RFB(this.screen, access.url, { credentials: { password: access.password }, wsProtocols: ["binary"] });
      rfb.viewOnly = true;          // alleen kijken: geen toetsen of muis naar de VM
      rfb.scaleViewport = true;     // beeld past in het vak
      rfb.background = "transparent";
      rfb.addEventListener("connect", () => this.show(""));
      rfb.addEventListener("disconnect", () => this.retry("De verbinding viel weg"));
      rfb.addEventListener("securityfailure", () => this.retry("Aanmelden bij de console mislukte"));
    } catch (error) {
      this.retry(error.message);
    }
  }

  retry(reason) {
    if (this.retryTimer) clearTimeout(this.retryTimer);
    this.show(`${reason}. Opnieuw over ${ProxmoxConsoleWidget.RETRY_MS / 1000} s…`);
    this.retryTimer = setTimeout(() => this.connect(), ProxmoxConsoleWidget.RETRY_MS);
  }

  show(text) {
    this.notice.textContent = text;
    this.notice.hidden = !text;
  }
}
LiveSaver.registerWidget(ProxmoxConsoleWidget);
