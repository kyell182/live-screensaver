/* Nederlandse namen voor de codes die een Bambu Lab-printer doorstuurt. */
LiveSaver.BambuLabels = {
  STATES: {
    IDLE: "Inactief", PREPARE: "Voorbereiden", SLICING: "Slicen", RUNNING: "Printen",
    PAUSE: "Gepauzeerd", FINISH: "Klaar", FAILED: "Mislukt",
  },

  /** stg_cur: wat de printer op dit moment doet (enkel getoond als het geen gewoon printen is). */
  STAGES: {
    1: "Bed nivelleren", 2: "Bed opwarmen", 3: "Trillingscompensatie", 4: "Filament wisselen",
    5: "Pauze (M400)", 6: "Pauze: filament op", 7: "Nozzle opwarmen", 8: "Extrusie kalibreren",
    9: "Bed scannen", 10: "Eerste laag controleren", 11: "Printplaat herkennen", 12: "Lidar kalibreren",
    13: "Printkop naar thuispositie", 14: "Nozzle schoonmaken", 15: "Extrudertemperatuur controleren",
    16: "Gepauzeerd door gebruiker", 17: "Pauze: frontklep", 18: "Lidar kalibreren",
    19: "Flow kalibreren", 20: "Pauze: nozzletemperatuur", 21: "Pauze: bedtemperatuur",
    22: "Filament uitladen", 23: "Pauze: stappen overgeslagen", 24: "Filament laden",
    25: "Motorgeluid kalibreren", 26: "Pauze: AMS kwijt", 27: "Pauze: ventilator heatbreak",
    28: "Pauze: kamertemperatuur", 29: "Kamer afkoelen", 30: "Pauze (G-code)",
    32: "Pauze: filament rond nozzle", 33: "Pauze: snijder", 34: "Pauze: eerste laag", 35: "Pauze: nozzle verstopt",
  },

  SPEEDS: { 1: "Stil", 2: "Standaard", 3: "Sport", 4: "Turbo" },

  state(code) {
    return this.STATES[code] || code.charAt(0) + code.slice(1).toLowerCase();
  },
};
