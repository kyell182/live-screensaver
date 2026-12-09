/*
 * Basis voor de DJ-onderdelen: een element maken en één gedeelde beeldlus (stopt als het scherm verborgen is).
 * Elk onderdeel heeft een .el (om in de pagina te zetten) en een update-methode.
 */
window.Dj = {
  el(tag, cls, children = []) {
    const node = document.createElement(tag);
    if (cls) node.className = cls;
    node.append(...children);
    return node;
  },

  /** Knoppen eenmalig instellen (0 = links, 0.5 = 12 uur, 1 = rechts); ze bewegen niet mee met het geluid. */
  setKnobs(knobs, values) {
    knobs.forEach((knob, i) => knob.set(values[i]));
  },

  frames: [],

  /** callback(audio) elk beeld, met de vloeiende geluidsniveaus van DjAudio. */
  onFrame(callback) {
    this.frames.push(callback);
    if (this.frames.length > 1) return;
    const loop = () => {
      if (!document.hidden) {
        const audio = DjAudio.update();
        for (const frame of this.frames) frame(audio);
      }
      requestAnimationFrame(loop);
    };
    requestAnimationFrame(loop);
  },
};
