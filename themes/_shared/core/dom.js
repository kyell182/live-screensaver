/* Kleine DOM-hulpjes zodat widgets kort en leesbaar blijven. */
LiveSaver.dom = {
  /** h("div", "klasse", "tekst") of h("div", "klasse", [kinderen]) */
  h(tag, className, content) {
    const el = document.createElement(tag);
    if (className) el.className = className;
    if (Array.isArray(content)) content.filter(Boolean).forEach((c) => el.append(c));
    else if (content !== undefined && content !== null) el.textContent = content;
    return el;
  },

  /** Vervang alle kinderen van een element. */
  replace(el, children) {
    el.replaceChildren(...children.filter(Boolean));
  },

  svg(markup) {
    const wrap = document.createElement("span");
    wrap.className = "icon";
    wrap.innerHTML = markup; // alleen eigen, vaste SVG's – nooit gebruikersdata
    return wrap;
  },
};
