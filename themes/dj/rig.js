/*
 * DJ – Controller: één toestel zoals een DJ-controller.
 *   boven   scherm met de hoes, de waveform van het nummer, titel en resterende tijd
 *   links   jogwiel met de albumhoes in het midden, draait als er muziek speelt
 *   rechts  mixer: knoppen vast ingesteld zoals een DJ ze zet, kanaalmeter en master L/R op het geluid,
 *           fader omhoog zolang er muziek speelt
 */
(() => {
  const rig = document.querySelector("[data-rig]");
  const jog = new Dj.Record({ tonearm: false, cls: "jog" });
  const knobs = ["GAIN", "HI", "MID", "LOW"].map((label) => new Dj.Knob(label));
  const channel = new Dj.LedMeter();
  const fader = new Dj.Fader();
  const left = new Dj.LedMeter({ label: "L" }), right = new Dj.LedMeter({ label: "R" });
  const display = new Dj.TrackDisplay();
  const cover = new Dj.Artwork("screen__cover");

  rig.append(Dj.el("div", "controller chassis", [
    Dj.el("div", "controller__screen", [cover.el, Dj.el("div", "screen__main", [Dj.el("canvas", null), display.el])]),
    jog.el,
    Dj.el("div", "controller__mixer", [
      Dj.el("div", "controller__knobs", knobs.map((k) => k.el)),
      Dj.el("div", "controller__channel", [channel.el, fader.el]),
      Dj.el("div", "controller__master", [left.el, right.el]),
    ]),
  ]));
  rig.querySelector(".controller__screen canvas").dataset.wave = "";
  Dj.setKnobs(knobs, [0.6, 0.5, 0.5, 0.5]); // GAIN iets open, EQ in het midden

  Dj.onFrame((audio) => {
    const level = Math.max(audio.left, audio.right);
    jog.update();
    channel.set(level);
    fader.set(DjMedia.playing ? 0.8 : 0.1);
    left.set(audio.left); right.set(audio.right);
    display.update();
  });
})();
