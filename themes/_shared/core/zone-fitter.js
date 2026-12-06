/*
 * Zorgt dat een zone nooit half afgesneden widgets toont: past niet alles, dan verdwijnen
 * de widgets met de laagste prioriteit (= onderaan de lijst in de instellingen).
 * Zo werkt elke layout op elke resolutie, van laptop tot ultrawide.
 */
LiveSaver.ZoneFitter = class ZoneFitter {
  static INTERVAL_MS = 3000;
  static HIDDEN_CLASS = "is-fit-hidden";

  constructor(root) {
    this.root = root;
  }

  start() {
    this.fitAll();
    setInterval(() => this.fitAll(), ZoneFitter.INTERVAL_MS);
    window.addEventListener("resize", () => this.fitAll());
  }

  fitAll() {
    this.root.querySelectorAll("[data-zone]").forEach((zone) => this.fit(zone));
  }

  fit(zone) {
    const children = [...zone.children];
    children.forEach((c) => c.classList.remove(ZoneFitter.HIDDEN_CLASS));

    for (let i = children.length - 1; i >= 0 && this.overflows(zone); i--) {
      if (!children[i].hidden) children[i].classList.add(ZoneFitter.HIDDEN_CLASS);
    }
  }

  overflows(zone) {
    const box = zone.getBoundingClientRect();
    return [...zone.children].some((child) => {
      if (child.hidden || child.classList.contains(ZoneFitter.HIDDEN_CLASS)) return false;
      const r = child.getBoundingClientRect();
      return r.top < box.top - 1 || r.bottom > box.bottom + 1 || r.left < box.left - 1 || r.right > box.right + 1;
    });
  }
};
