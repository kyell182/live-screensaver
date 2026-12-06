/* Wat er nu speelt (Spotify, browser, VLC, ...), met hoes en voortgang. */
class MediaWidget extends LiveSaver.Widget {
  static id = "media";
  static source = "media";

  build(body) {
    const { h, svg } = LiveSaver.dom;
    this.art = h("div", "media__art", [svg(LiveSaver.icons.music)]);
    this.title = h("div", "media__title", "Niets aan het spelen");
    this.artist = h("div", "media__artist");
    this.app = h("div", "media__app");
    this.bar = new LiveSaver.Bar();
    this.elapsed = h("span", null, "");
    this.total = h("span", null, "");

    body.append(
      h("div", "media", [
        this.art,
        h("div", "media__info", [
          this.app, this.title, this.artist,
          this.bar.el,
          h("div", "media__times", [this.elapsed, this.total]),
        ]),
      ])
    );
    this.state = null;
    this.el.classList.add("is-idle");
  }

  update(m) {
    this.state = { ...m, receivedAt: performance.now() };
    this.el.classList.toggle("is-idle", !m.active);
    this.el.classList.toggle("is-paused", m.active && !m.playing);

    this.title.textContent = m.active ? m.title : "Niets aan het spelen";
    this.artist.textContent = m.active ? [m.artist, m.album].filter(Boolean).join(" — ") : "";
    this.app.textContent = m.active ? (m.playing ? m.app : `${m.app} · gepauzeerd`) : "";
    this.setArtwork(m.active ? m.artwork : null);
    this.tick();
  }

  setArtwork(dataUrl) {
    if (dataUrl === this.currentArt) return;
    this.currentArt = dataUrl;
    if (dataUrl) {
      const img = new Image();
      img.src = dataUrl;
      img.alt = "";
      this.art.replaceChildren(img);
    } else {
      this.art.replaceChildren(LiveSaver.dom.svg(LiveSaver.icons.music));
    }
  }

  /** Positie zelf doortellen tussen updates door, zodat het balkje vloeiend loopt. */
  tick() {
    const m = this.state;
    if (!m || !m.active || !m.durationSeconds) {
      this.bar?.set(0);
      if (this.elapsed) this.elapsed.textContent = this.total.textContent = "";
      return;
    }
    const extra = m.playing ? (performance.now() - m.receivedAt) / 1000 : 0;
    const position = Math.min(m.durationSeconds, m.positionSeconds + extra);
    const f = LiveSaver.format;
    this.bar.set((position / m.durationSeconds) * 100);
    this.elapsed.textContent = f.trackTime(position);
    this.total.textContent = f.trackTime(m.durationSeconds);
  }
}
LiveSaver.registerWidget(MediaWidget);
