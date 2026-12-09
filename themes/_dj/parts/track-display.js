/* Klein scherm met het nummer, de artiest en de resterende tijd (of "– geen muziek –"). */
Dj.TrackDisplay = class TrackDisplay {
  constructor(cls = "") {
    this.title = Dj.el("span", "track-display__title");
    this.artist = Dj.el("span", "track-display__artist");
    this.time = Dj.el("span", "track-display__time");
    this.el = Dj.el("div", `track-display ${cls}`.trim(), [this.title, this.artist, this.time]);
    DjMedia.onChange((m) => {
      this.title.textContent = m.playing ? m.track || m.title : "– geen muziek –";
      this.artist.textContent = m.playing ? m.artist : "";
    });
  }

  update() {
    const m = DjMedia;
    this.time.textContent = m.playing && m.total ? `-${m.clock(m.total - m.position())}` : "";
  }
};
