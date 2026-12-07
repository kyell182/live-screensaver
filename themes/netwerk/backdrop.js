/*
 * Netwerk: knooppunten die traag zweven, verbonden als ze dicht bij elkaar liggen,
 * met pakketjes die over de verbindingen reizen. Licht: ~30 beelden per seconde,
 * en stil als het venster niet zichtbaar is.
 */
(() => {
  const canvas = document.querySelector("[data-net]");
  if (!canvas) return;
  const ctx = canvas.getContext("2d");
  const accent = () => getComputedStyle(document.documentElement).getPropertyValue("--accent").trim() || "#00e5ff";

  let width = 0, height = 0, nodes = [], packets = [];
  const LINK = 0.18; // max. afstand voor een verbinding, als deel van de breedte

  const resize = () => {
    const dpr = window.devicePixelRatio || 1;
    width = canvas.clientWidth; height = canvas.clientHeight;
    canvas.width = width * dpr; canvas.height = height * dpr;
    ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
    const count = Math.round((width * height) / 26000);
    nodes = Array.from({ length: count }, () => ({
      x: Math.random() * width, y: Math.random() * height,
      vx: (Math.random() - 0.5) * 0.15, vy: (Math.random() - 0.5) * 0.15,
      hub: Math.random() < 0.12,
    }));
    packets = [];
  };

  const links = () => {
    const max = width * LINK, list = [];
    for (let i = 0; i < nodes.length; i++)
      for (let j = i + 1; j < nodes.length; j++) {
        const d = Math.hypot(nodes[i].x - nodes[j].x, nodes[i].y - nodes[j].y);
        if (d < max) list.push([nodes[i], nodes[j], 1 - d / max]);
      }
    return list;
  };

  const step = () => {
    for (const n of nodes) {
      n.x += n.vx; n.y += n.vy;
      if (n.x < 0 || n.x > width) n.vx *= -1;
      if (n.y < 0 || n.y > height) n.vy *= -1;
    }
    const all = links();
    if (all.length && packets.length < 40 && Math.random() < 0.25) {
      const [a, b] = all[Math.floor(Math.random() * all.length)];
      packets.push(Math.random() < 0.5 ? { a, b, t: 0 } : { a: b, b: a, t: 0 });
    }
    packets = packets.filter((p) => (p.t += 0.012) < 1);
    return all;
  };

  const draw = (all) => {
    const color = accent();
    ctx.clearRect(0, 0, width, height);
    ctx.lineWidth = 1;
    for (const [a, b, strength] of all) {
      ctx.strokeStyle = color;
      ctx.globalAlpha = strength * 0.28;
      ctx.beginPath(); ctx.moveTo(a.x, a.y); ctx.lineTo(b.x, b.y); ctx.stroke();
    }
    for (const n of nodes) {
      ctx.globalAlpha = n.hub ? 0.9 : 0.55;
      ctx.fillStyle = color;
      ctx.beginPath(); ctx.arc(n.x, n.y, n.hub ? 3.5 : 2, 0, Math.PI * 2); ctx.fill();
    }
    ctx.globalAlpha = 1;
    ctx.fillStyle = "#ffffff";
    ctx.shadowColor = color; ctx.shadowBlur = 8;
    for (const p of packets) {
      ctx.beginPath();
      ctx.arc(p.a.x + (p.b.x - p.a.x) * p.t, p.a.y + (p.b.y - p.a.y) * p.t, 2, 0, Math.PI * 2);
      ctx.fill();
    }
    ctx.shadowBlur = 0;
  };

  let last = 0;
  const loop = (time) => {
    if (!document.hidden && time - last > 33) {
      last = time;
      draw(step());
    }
    requestAnimationFrame(loop);
  };

  window.addEventListener("resize", resize);
  resize();
  requestAnimationFrame(loop);
})();
