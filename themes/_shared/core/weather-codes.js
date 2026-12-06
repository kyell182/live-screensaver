/* WMO-weercodes (Open-Meteo) → Nederlandse omschrijving en icoongroep. */
LiveSaver.weatherCodes = (() => {
  const table = {
    0: ["Helder", "clear"],
    1: ["Overwegend helder", "clear"],
    2: ["Gedeeltelijk bewolkt", "partly"],
    3: ["Bewolkt", "cloud"],
    45: ["Mist", "fog"],
    48: ["Rijpmist", "fog"],
    51: ["Lichte motregen", "drizzle"],
    53: ["Motregen", "drizzle"],
    55: ["Dichte motregen", "drizzle"],
    56: ["Ijzel (motregen)", "drizzle"],
    57: ["Ijzel (motregen)", "drizzle"],
    61: ["Lichte regen", "rain"],
    63: ["Regen", "rain"],
    65: ["Zware regen", "rain"],
    66: ["Ijzel", "rain"],
    67: ["Zware ijzel", "rain"],
    71: ["Lichte sneeuw", "snow"],
    73: ["Sneeuw", "snow"],
    75: ["Zware sneeuw", "snow"],
    77: ["Sneeuwkorrels", "snow"],
    80: ["Lichte buien", "rain"],
    81: ["Buien", "rain"],
    82: ["Hevige buien", "rain"],
    85: ["Sneeuwbuien", "snow"],
    86: ["Zware sneeuwbuien", "snow"],
    95: ["Onweer", "storm"],
    96: ["Onweer met hagel", "storm"],
    99: ["Zwaar onweer met hagel", "storm"],
  };

  return {
    describe: (code) => (table[code] || ["Onbekend", "cloud"])[0],
    group: (code) => (table[code] || ["Onbekend", "cloud"])[1],
  };
})();
