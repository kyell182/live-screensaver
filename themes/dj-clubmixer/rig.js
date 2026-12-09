/*
 * DJ – Clubmixer: één groot mixerfront, zonder draaitafel.
 *   display    nummer, artiest en resterende tijd
 *   knoppen    GAIN, HI, MID en LOW vast ingesteld zoals een DJ ze zet
 *   meters     LOW, MID en HIGH (de klankbanden) en de master L en R
 *   fader      omhoog zolang er muziek speelt
 */
(() => {
  const rig = document.querySelector("[data-rig]");
  const display = new Dj.TrackDisplay();
  const knobs = ["GAIN", "HI", "MID", "LOW"].map((label) => new Dj.Knob(label));
  const bands = ["LOW", "MID", "HIGH"].map((label) => new Dj.LedMeter({ segments: 15, label }));
  const left = new Dj.LedMeter({ label: "L", cls: "led-meter--master" }), right = new Dj.LedMeter({ label: "R", cls: "led-meter--master" });
  const fader = new Dj.Fader();

  rig.append(Dj.el("div", "clubmixer chassis", [
    Dj.el("div", "clubmixer__head", [Dj.el("span", "engraved", ["CH 1"]), display.el]),
    Dj.el("div", "clubmixer__knobs", knobs.map((k) => k.el)),
    Dj.el("div", "clubmixer__meters", [
      fader.el,
      Dj.el("div", "clubmixer__bands", bands.map((b) => b.el)),
      Dj.el("div", "clubmixer__master", [left.el, right.el]),
    ]),
  ]));

  Dj.setKnobs(knobs, [0.6, 0.5, 0.5, 0.5]);

  Dj.onFrame((audio) => {
    bands[0].set(audio.low); bands[1].set(audio.mid); bands[2].set(audio.high);
    left.set(audio.left); right.set(audio.right);
    fader.set(DjMedia.playing ? 0.8 : 0.1);
    display.update();
  });
})();
