/* Knop "+ Widget" met een lijst van alles wat nog niet op het scherm staat. */
LiveSaver.WidgetPalette = class WidgetPalette {
  constructor(editor, available) {
    this.editor = editor;
    this.available = available;
    const { h } = LiveSaver.dom;

    this.button = h("button", "edit-palette__button", "+ Widget");
    this.panel = h("div", "edit-palette__panel");
    this.panel.hidden = true;
    this.el = h("div", "edit-palette", [this.button, this.panel]);

    this.button.addEventListener("click", () => this.toggle());
    document.body.append(this.el);
  }

  toggle(open = this.panel.hidden) {
    this.panel.hidden = !open;
    if (open) this.render();
  }

  render() {
    const { h } = LiveSaver.dom;
    const placed = this.editor.placedIds();
    const free = this.available.filter((w) => !placed.has(w.id) && LiveSaver.widgetTypes.has(w.id));

    if (free.length === 0) {
      this.panel.replaceChildren(h("div", "edit-palette__empty", "Alle widgets staan al op het scherm."));
      return;
    }

    const byCategory = new Map();
    for (const widget of free) {
      if (!byCategory.has(widget.category)) byCategory.set(widget.category, []);
      byCategory.get(widget.category).push(widget);
    }

    this.panel.replaceChildren(
      ...[...byCategory].map(([category, widgets]) =>
        h("div", "edit-palette__group", [
          h("div", "edit-palette__category", category),
          ...widgets.map((w) => this.item(w)),
        ])
      )
    );
  }

  item(widget) {
    const button = LiveSaver.dom.h("button", "edit-palette__item", widget.label);
    if (widget.group) button.append(LiveSaver.dom.h("span", "edit-palette__tag", widget.group));
    button.addEventListener("click", () => {
      this.editor.addWidget(widget.id);
      this.toggle(false);
    });
    return button;
  }
};
