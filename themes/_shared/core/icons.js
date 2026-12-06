/* Lijn-iconen (24×24, kleur = currentColor). Zelf getekend, geen externe bestanden. */
LiveSaver.icons = (() => {
  const wrap = (paths) =>
    `<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.6" stroke-linecap="round" stroke-linejoin="round">${paths}</svg>`;

  const sun = `<circle cx="12" cy="12" r="4.2"/><path d="M12 2.5v2.2M12 19.3v2.2M2.5 12h2.2M19.3 12h2.2M5.3 5.3l1.6 1.6M17.1 17.1l1.6 1.6M5.3 18.7l1.6-1.6M17.1 6.9l1.6-1.6"/>`;
  const moon = `<path d="M19.5 14.6A7.8 7.8 0 0 1 9.4 4.5a7.8 7.8 0 1 0 10.1 10.1Z"/>`;
  const cloud = `<path d="M7 18.5h10.2a4.1 4.1 0 0 0 .5-8.2A5.6 5.6 0 0 0 6.9 9.5 4.5 4.5 0 0 0 7 18.5Z"/>`;
  const smallSun = `<circle cx="8" cy="8" r="3"/><path d="M8 2.2v1.3M2.2 8h1.3M3.9 3.9l.9.9M12.1 3.9l-.9.9"/>`;
  const cloudLow = `<path d="M8 19h9.5a3.6 3.6 0 0 0 .4-7.2 5 5 0 0 0-9.6-.7A4 4 0 0 0 8 19Z"/>`;
  const rainCloud = `<path d="M7 14.5h10.2a3.8 3.8 0 0 0 .5-7.6A5.4 5.4 0 0 0 7.2 6.2 4.2 4.2 0 0 0 7 14.5Z"/>`;

  const weather = {
    clear: (day) => wrap(day ? sun : moon),
    partly: (day) => wrap((day ? smallSun : `<path d="M11 7.6A4 4 0 0 1 5.6 2.2a4 4 0 1 0 5.4 5.4Z"/>`) + cloudLow),
    cloud: () => wrap(cloud),
    fog: () => wrap(`<path d="M4 9h16M3 13h18M5 17h14"/>`),
    drizzle: () => wrap(rainCloud + `<path d="M9 18v1M13 18v1M17 18v1"/>`),
    rain: () => wrap(rainCloud + `<path d="M8.5 17.5l-1 3M12.5 17.5l-1 3M16.5 17.5l-1 3"/>`),
    snow: () => wrap(rainCloud + `<path d="M8 19h.01M12 18h.01M16 19h.01M10 21.5h.01M14 21.5h.01" stroke-width="2.6"/>`),
    storm: () => wrap(rainCloud + `<path d="M12.5 15l-2 3.5h3L11.5 22"/>`),
  };

  return {
    weather: (code, isDay = true) => weather[LiveSaver.weatherCodes.group(code)](isDay),
    music: wrap(`<path d="M9 18.5V6l11-2v12.5"/><circle cx="6.5" cy="18.5" r="2.5"/><circle cx="17.5" cy="16.5" r="2.5"/>`),
    down: wrap(`<path d="M12 4v15M6 13l6 6 6-6"/>`),
    up: wrap(`<path d="M12 20V5M6 11l6-6 6 6"/>`),
    bolt: wrap(`<path d="M13 2 4 14h7l-1 8 9-12h-7l1-8Z"/>`),
    calendar: wrap(`<rect x="3.5" y="5" width="17" height="15" rx="2"/><path d="M3.5 10h17M8 3v4M16 3v4"/>`),
    server: wrap(`<rect x="3.5" y="4" width="17" height="7" rx="1.5"/><rect x="3.5" y="13" width="17" height="7" rx="1.5"/><path d="M7 7.5h.01M7 16.5h.01" stroke-width="2.6"/>`),
    news: wrap(`<rect x="3.5" y="4.5" width="17" height="15" rx="2"/><path d="M7 9h10M7 12.5h10M7 16h6"/>`),
  };
})();
