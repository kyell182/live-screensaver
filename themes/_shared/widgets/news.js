/* Nieuwskoppen uit een RSS/Atom-feed; de bovenste kop wisselt elke 10 seconden. */
class NewsWidget extends LiveSaver.Widget {
  static id = "news";
  static source = "news";
  static title = "Nieuws";
  static icon = LiveSaver.icons.news;
  static ROTATE_SECONDS = 10;

  build() {
    this.showPending("Nieuws laden…");
    this.items = [];
    this.index = 0;
  }

  update(feed) {
    this.items = (feed.items || []).filter((i) => i.title);
    this.source = feed.source;
    this.index = 0;
    this.render();
  }

  tick(now) {
    if (!this.items || this.items.length < 2) return;
    if (now.getSeconds() % NewsWidget.ROTATE_SECONDS !== 0) return;
    this.index = (this.index + 1) % this.items.length;
    this.render();
  }

  render() {
    const { h } = LiveSaver.dom;
    const ordered = this.items.slice(this.index).concat(this.items.slice(0, this.index));
    this.body.replaceChildren(
      h("div", "news__source", this.source || ""),
      ...ordered.slice(0, 4).map((item, i) => h("div", i === 0 ? "news__item news__item--top fit-item" : "news__item fit-item", item.title))
    );
    LiveSaver.requestFit?.();
  }
}
LiveSaver.registerWidget(NewsWidget);
