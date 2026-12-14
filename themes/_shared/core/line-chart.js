/*
 * Kleine lijngrafiek in SVG (vlak + lijn), schaalt mee met zijn vak. Tot twee reeksen, bv. netwerk in en uit.
 *
 *   const chart = new LiveSaver.LineChart({ max: 100 });   // vaste schaal 0..100 (procent)
 *   body.append(chart.el);
 *   chart.set([[12, 30, 25, ...], [5, 8, ...]]);         // tweede reeks optioneel
 */
LiveSaver.LineChart = class LineChart {
  static NS = "http://www.w3.org/2000/svg";
  static WIDTH = 200;
  static HEIGHT = 60;

  /** @param {{max?: number}} options  max weglaten = schaal volgt de hoogste waarde. */
  constructor({ max = null } = {}) {
    this.max = max;
    this.el = document.createElementNS(LineChart.NS, "svg");
    this.el.setAttribute("viewBox", `0 0 ${LineChart.WIDTH} ${LineChart.HEIGHT}`);
    this.el.setAttribute("preserveAspectRatio", "none");
    this.el.classList.add("line-chart");
  }

  set(series) {
    const lists = series.filter((s) => s && s.length > 1);
    const top = this.max ?? Math.max(1, ...lists.flat().filter((v) => v != null)) * 1.1;
    this.el.replaceChildren(...lists.flatMap((values, i) => this.draw(values, top, i)));
  }

  draw(values, top, index) {
    const { WIDTH: w, HEIGHT: h } = LineChart;
    const step = w / (values.length - 1);
    const points = values.map((v, i) => [i * step, h - (Math.min(v ?? 0, top) / top) * (h - 2) - 1]);
    const line = points.map(([x, y], i) => `${i ? "L" : "M"}${x.toFixed(1)} ${y.toFixed(1)}`).join(" ");
    const area = `${line} L${w} ${h} L0 ${h} Z`;
    return [
      this.path(area, `line-chart__area line-chart__area--${index}`),
      this.path(line, `line-chart__line line-chart__line--${index}`),
    ];
  }

  path(d, cls) {
    const p = document.createElementNS(LineChart.NS, "path");
    p.setAttribute("d", d);
    p.setAttribute("class", cls);
    p.setAttribute("vector-effect", "non-scaling-stroke");
    return p;
  }
};
