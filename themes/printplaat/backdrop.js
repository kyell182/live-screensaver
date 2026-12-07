/*
 * Printplaat: tekent één keer willekeurige koperbanen op een raster (enkel rechte en 45°-stukken,
 * zoals echte banen), met soldeerpunten en via's. Een deel van de banen krijgt een lopend signaal.
 */
(() => {
  const svg = document.querySelector("[data-board]");
  if (!svg) return;

  const W = 1600, H = 900, STEP = 25;
  const NS = "http://www.w3.org/2000/svg";
  svg.setAttribute("viewBox", `0 0 ${W} ${H}`);
  svg.setAttribute("preserveAspectRatio", "xMidYMid slice");

  const rnd = (n) => Math.floor(Math.random() * n);
  const el = (name, attrs) => {
    const node = document.createElementNS(NS, name);
    for (const [k, v] of Object.entries(attrs)) node.setAttribute(k, v);
    return node;
  };

  /** Eén baan: start op het raster, een paar rechte stukken met af en toe een knik van 45°. */
  const trace = () => {
    let x = rnd(W / STEP) * STEP, y = rnd(H / STEP) * STEP;
    const points = [[x, y]];
    let dir = rnd(4);
    const dirs = [[1, 0], [0, 1], [-1, 0], [0, -1]];
    for (let i = 0, parts = 2 + rnd(4); i < parts; i++) {
      const [dx, dy] = dirs[dir];
      const len = (2 + rnd(8)) * STEP;
      x += dx * len; y += dy * len;
      points.push([x, y]);
      // knik van 45° naar de volgende richting
      const next = (dir + (Math.random() < 0.5 ? 1 : 3)) % 4;
      const [nx, ny] = dirs[next];
      x += (dx + nx) * STEP; y += (dy + ny) * STEP;
      points.push([x, y]);
      dir = next;
    }
    return points;
  };

  const traces = el("g", { class: "board__traces" });
  const signals = el("g", { class: "board__signals" });
  const pads = el("g", { class: "board__pads" });

  for (let i = 0; i < 70; i++) {
    const pts = trace();
    const d = "M" + pts.map((p) => p.join(",")).join(" L");
    traces.append(el("path", { d }));
    const [sx, sy] = pts[0], [ex, ey] = pts[pts.length - 1];
    pads.append(el("circle", { cx: sx, cy: sy, r: 5 }), el("circle", { cx: ex, cy: ey, r: 5 }));

    if (i % 3 === 0) {
      const pulse = el("path", { d, pathLength: 100, class: "board__pulse" });
      pulse.style.animationDuration = `${6 + rnd(10)}s`;
      pulse.style.animationDelay = `-${rnd(16)}s`;
      signals.append(pulse);
    }
  }
  // Losse via's
  for (let i = 0; i < 60; i++) pads.append(el("circle", { cx: rnd(W / STEP) * STEP, cy: rnd(H / STEP) * STEP, r: 3, class: "board__via" }));

  svg.append(traces, pads, signals);
})();
