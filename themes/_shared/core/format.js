/* Opmaak van getallen, tijden en datums in het Nederlands (België). */
LiveSaver.format = (() => {
  const locale = "nl-BE";
  const num = (value, digits = 0) =>
    Number(value).toLocaleString(locale, { minimumFractionDigits: digits, maximumFractionDigits: digits });

  return {
    number: num,

    percent: (value) => (value === null || value === undefined ? "–" : `${Math.round(value)}%`),

    bytes(value) {
      if (value === null || value === undefined) return "–";
      const units = ["B", "KB", "MB", "GB", "TB"];
      let i = 0;
      while (value >= 1024 && i < units.length - 1) { value /= 1024; i++; }
      return `${num(value, value < 10 && i > 0 ? 1 : 0)} ${units[i]}`;
    },

    /** Netwerksnelheid in bits per seconde. */
    bitrate(bytesPerSec) {
      const bits = (bytesPerSec || 0) * 8;
      if (bits >= 1e9) return `${num(bits / 1e9, 1)} Gbit/s`;
      if (bits >= 1e6) return `${num(bits / 1e6, 1)} Mbit/s`;
      if (bits >= 1e3) return `${num(bits / 1e3, 0)} kbit/s`;
      return `${num(bits, 0)} bit/s`;
    },

    duration(seconds) {
      seconds = Math.max(0, Math.floor(seconds || 0));
      const d = Math.floor(seconds / 86400);
      const h = Math.floor((seconds % 86400) / 3600);
      const m = Math.floor((seconds % 3600) / 60);
      if (d > 0) return `${d}d ${h}u ${m}m`;
      if (h > 0) return `${h}u ${m}m`;
      return `${m}m`;
    },

    /** 3:07 voor muziek */
    trackTime(seconds) {
      seconds = Math.max(0, Math.floor(seconds || 0));
      const m = Math.floor(seconds / 60);
      return `${m}:${String(seconds % 60).padStart(2, "0")}`;
    },

    time(date, use24 = true) {
      return date.toLocaleTimeString(locale, { hour: "2-digit", minute: "2-digit", hour12: !use24 });
    },

    weekdayShort: (date) => date.toLocaleDateString(locale, { weekday: "short" }).replace(".", ""),

    /** "Zondag 6 december 2026" – enkel de eerste letter als hoofdletter. */
    longDate(date) {
      const text = date.toLocaleDateString(locale, { weekday: "long", day: "numeric", month: "long", year: "numeric" });
      return text.charAt(0).toUpperCase() + text.slice(1);
    },

    /** ISO-weeknummer (zoals in België gebruikt). */
    isoWeek(date) {
      const d = new Date(Date.UTC(date.getFullYear(), date.getMonth(), date.getDate()));
      const day = d.getUTCDay() || 7;
      d.setUTCDate(d.getUTCDate() + 4 - day);
      const yearStart = new Date(Date.UTC(d.getUTCFullYear(), 0, 1));
      return Math.ceil(((d - yearStart) / 86400000 + 1) / 7);
    },

    /** "Vandaag", "Morgen" of "wo 9 dec" */
    relativeDay(date) {
      const today = new Date(); today.setHours(0, 0, 0, 0);
      const that = new Date(date); that.setHours(0, 0, 0, 0);
      const diff = Math.round((that - today) / 86400000);
      if (diff === 0) return "Vandaag";
      if (diff === 1) return "Morgen";
      const text = date.toLocaleDateString(locale, { weekday: "short", day: "numeric", month: "short" }).replace(/\./g, "");
      return text.charAt(0).toUpperCase() + text.slice(1);
    },
  };
})();
