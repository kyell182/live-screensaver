/*
 * Koppelt het DJ-thema aan de mediawidget: speelt er iets? Welke titel en artiest?
 * Zet body.is-playing en roept luisteraars op (waveforms, mengpaneel).
 */
window.DjMedia = {
  playing: false,
  title: "",
  listeners: [],

  onChange(listener) {
    this.listeners.push(listener);
    listener(this);
  },

  sync() {
    const media = document.querySelector(".widget--media");
    const playing = !!media && !media.classList.contains("is-idle");
    const title = [media?.querySelector(".media__title")?.textContent, media?.querySelector(".media__artist")?.textContent]
      .filter(Boolean).join(" — ");
    if (playing === this.playing && title === this.title) return;

    this.playing = playing;
    this.title = title;
    document.body.classList.toggle("is-playing", playing);
    this.listeners.forEach((l) => l(this));
  },
};

new MutationObserver(() => DjMedia.sync()).observe(document.documentElement, {
  subtree: true, childList: true, characterData: true, attributes: true, attributeFilter: ["class"],
});
