/* Toont de albumhoes van wat er speelt (of een leeg vlak met een noot als er geen hoes is). */
Dj.Artwork = class Artwork {
  constructor(cls = "") {
    this.el = Dj.el("div", `artwork ${cls}`.trim());
    this.current = undefined;
    DjMedia.onChange((m) => this.show(m.artwork));
  }

  show(dataUrl) {
    if (dataUrl === this.current) return;
    this.current = dataUrl;
    this.el.classList.toggle("is-empty", !dataUrl);
    if (!dataUrl) return this.el.replaceChildren(Dj.el("span", "artwork__note", ["♪"]));
    const img = new Image();
    img.src = dataUrl;
    img.alt = "";
    this.el.replaceChildren(img);
  }
};
