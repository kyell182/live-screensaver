/*
 * DJ – Retro hifi: de voorkant van een oude versterker.
 *   twee grote verlichte VU-meters met naald (links en rechts)
 *   BASS, TREBLE en VOLUME vast ingesteld, zoals op een echte versterker
 *   een display met het nummer en een lampje dat brandt zolang er muziek speelt
 */
(() => {
  const rig = document.querySelector("[data-rig]");
  const left = new Dj.NeedleMeter("VU"), right = new Dj.NeedleMeter("VU");
  const bass = new Dj.Knob("BASS"), treble = new Dj.Knob("TREBLE"), volume = new Dj.Knob("VOLUME", "knob--big");
  const display = new Dj.TrackDisplay("vfd");
  const power = Dj.el("i", "amp__led");

  rig.append(Dj.el("div", "amp chassis", [
    Dj.el("div", "amp__meters", [
      Dj.el("div", "amp__meter", [left.el, Dj.el("span", "engraved", ["LEFT"])]),
      Dj.el("div", "amp__meter", [right.el, Dj.el("span", "engraved", ["RIGHT"])]),
    ]),
    Dj.el("div", "amp__controls", [
      Dj.el("div", "amp__power", [power, Dj.el("span", "engraved", ["PLAY"])]),
      bass.el, treble.el, display.el, volume.el,
    ]),
  ]));

  Dj.setKnobs([bass, treble, volume], [0.55, 0.5, 0.65]);

  Dj.onFrame((audio) => {
    left.set(audio.left);
    right.set(audio.right);
    power.classList.toggle("is-on", DjMedia.playing);
    display.update();
  });
})();
