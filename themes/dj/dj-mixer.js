/*
 * Mengpaneel: twee jogwheels, per kanaal EQ-knoppen (HI/MID/LOW), een LED-VU-meter en een fader,
 * en een crossfader. De VU-meters en knoppen bewegen als er muziek speelt (gesimuleerd).
 */
(() => {
  const host = document.querySelector("[data-mixer]");
  if (!host) return;

  const el = (tag, cls, children = []) => {
    const node = document.createElement(tag);
    if (cls) node.className = cls;
    node.append(...children);
    return node;
  };

  const knob = (label) => el("div", "knob", [el("i", "knob__cap"), el("span", "knob__label", [label])]);
  const vu = () => el("div", "vu", Array.from({ length: 14 }, () => el("i")));
  const fader = (level) => {
    const f = el("div", "fader", [el("i", "fader__cap")]);
    f.style.setProperty("--level", level);
    return f;
  };
  const channel = (name) => el("div", "channel", [
    el("span", "channel__name", [name]),
    knob("HI"), knob("MID"), knob("LOW"),
    el("div", "channel__bottom", [vu(), fader(0.7)]),
  ]);
  const jog = (side) => el("div", `jog jog--${side}`, [el("i", "jog__marker"), el("i", "jog__center")]);

  host.append(
    jog("left"),
    el("div", "mixer__center", [
      el("div", "mixer__channels", [channel("CH 1"), channel("CH 2")]),
      el("div", "crossfader", [el("i", "crossfader__cap")]),
    ]),
    jog("right"),
  );

  const meters = [...host.querySelectorAll(".vu")];
  const knobs = [...host.querySelectorAll(".knob__cap")];
  knobs.forEach((k) => k.style.setProperty("--turn", `${-40 + Math.random() * 80}deg`));

  // Meters: kanaal 1 speelt (volgt de "muziek"), kanaal 2 staat in cue en is stil.
  let level = 0;
  setInterval(() => {
    if (document.hidden) return;
    const target = DjMedia.playing ? 0.45 + Math.random() * 0.55 : 0;
    level += (target - level) * 0.5;
    meters.forEach((m, i) => {
      const value = i === 0 ? level : 0;
      const lit = Math.round(value * m.children.length);
      [...m.children].forEach((led, n) => led.classList.toggle("is-on", n < lit));
    });
  }, 70);

  // Knoppen draaien af en toe een beetje bij, zoals een DJ die bijstuurt.
  setInterval(() => {
    if (document.hidden || !DjMedia.playing) return;
    const k = knobs[Math.floor(Math.random() * 3)];
    const now = parseFloat(k.style.getPropertyValue("--turn"));
    k.style.setProperty("--turn", `${Math.max(-120, Math.min(120, now + (Math.random() - 0.5) * 50))}deg`);
  }, 2500);
})();
