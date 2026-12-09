/*
 * DJ – Platenspeler: een platenspeler van bovenaf met twee analoge naaldmeters ernaast.
 *   plaat      albumhoes als label, draait als er muziek speelt
 *   toonarm    schuift naar binnen naarmate het nummer vordert; gaat van de plaat als er niets speelt
 *   meters     links en rechts op het echte geluid van je pc
 */
(() => {
  const rig = document.querySelector("[data-rig]");
  const record = new Dj.Record();
  const display = new Dj.TrackDisplay("plinth__display");
  const left = new Dj.NeedleMeter("VU · L"), right = new Dj.NeedleMeter("VU · R");
  const led = Dj.el("i", "plinth__led");

  rig.append(
    Dj.el("div", "plinth chassis", [record.el, Dj.el("div", "plinth__front", [led, Dj.el("span", "engraved", ["33⅓"]), display.el])]),
    Dj.el("div", "meters", [left.el, right.el]),
  );

  Dj.onFrame((audio) => {
    record.update();
    led.classList.toggle("is-on", DjMedia.playing);
    left.set(audio.left);
    right.set(audio.right);
    display.update();
  });
})();
