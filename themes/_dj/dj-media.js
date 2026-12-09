/*
 * Wat Windows weet over je muziek (bron "media"): speelt er iets, welk nummer, waar zitten we, en wat
 * was het vorige nummer. Werkt ook zonder mediawidget op dit scherm (het thema vraagt de bron zelf aan).
 */
window.DjMedia = {
  playing: false,
  title: "",           // "nummer — artiest" (ook de sleutel voor de waveform)
  track: "",
  artist: "",
  artwork: null,       // data-URL van de albumhoes, of null
  elapsed: 0,
  total: 0,
  updatedAt: 0,
  listeners: [],

  onChange(listener) {
    this.listeners.push(listener);
    listener(this);
  },

  /** Positie in seconden, ook tussen twee updates door (vloeiend schuiven). */
  position() {
    const extra = this.playing ? (performance.now() - this.updatedAt) / 1000 : 0;
    return Math.min(this.total || Infinity, this.elapsed + Math.min(extra, 3));
  },

  /** Verwerkt een update van de bron "media". */
  apply(m) {
    const playing = Boolean(m?.active && m.playing);
    const title = m?.active ? [m.title, m.artist].filter(Boolean).join(" — ") : "";
    this.elapsed = m?.positionSeconds || 0;
    this.total = m?.durationSeconds || 0;
    this.updatedAt = performance.now();

    const artwork = m?.active ? m.artwork || null : null;
    if (playing === this.playing && (title === this.title || !title) && artwork === this.artwork) return;
    this.playing = playing;
    this.artwork = artwork;
    if (title) {
      this.title = title;
      this.track = m.title || "";
      this.artist = m.artist || "";
    }
    document.body.classList.toggle("is-playing", playing);
    this.listeners.forEach((l) => l(this));
  },

  /** Hoe ver in het nummer, 0..1. */
  progress() {
    return this.total > 0 ? Math.min(1, this.position() / this.total) : 0;
  },

  clock(seconds) {
    const s = Math.max(0, Math.round(seconds));
    return `${Math.floor(s / 60)}:${String(s % 60).padStart(2, "0")}`;
  },
};

window.addEventListener("livesaver:data", (e) => {
  if (e.detail.source === "media") DjMedia.apply(e.detail.payload);
});
