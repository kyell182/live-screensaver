/*
 * DJ: maakt de equalizerbalken en koppelt de achtergrond aan de mediawidget.
 * Speelt er muziek (Spotify, YouTube, ...)? Dan draait de plaat, dansen de balken en
 * komt de albumhoes op het label van de plaat. Gepauzeerd: alles komt tot rust.
 * Geen flitsen of stroboscoop: alles beweegt vloeiend.
 */
(() => {
  const eq = document.querySelector("[data-eq]");
  const label = document.querySelector("[data-vinyl-label]");
  if (!eq || !label) return;

  for (let i = 0; i < 64; i++) {
    const bar = document.createElement("i");
    bar.style.animationDuration = `${(0.45 + Math.random() * 0.9).toFixed(2)}s`;
    bar.style.animationDelay = `-${(Math.random() * 1.5).toFixed(2)}s`;
    eq.append(bar);
  }

  /** Volgt de mediawidget: speelt er iets, en welke hoes hoort erbij? */
  const sync = () => {
    const media = document.querySelector(".widget--media");
    const playing = !!media && !media.classList.contains("is-idle");
    document.body.classList.toggle("is-playing", playing);

    const art = media?.querySelector(".media__art img")?.src;
    label.style.backgroundImage = playing && art ? `url("${art}")` : "";
    label.classList.toggle("has-art", playing && !!art);
  };

  new MutationObserver(sync).observe(document.body, {
    subtree: true, childList: true, attributes: true, attributeFilter: ["class", "src"],
  });
  sync();
})();
