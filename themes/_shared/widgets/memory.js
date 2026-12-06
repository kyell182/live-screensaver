class MemoryWidget extends LiveSaver.GaugeWidget {
  static id = "memory";
  static title = "RAM";

  read(s) {
    const m = s.memory;
    if (!m) return { value: null, caption: "" };
    const f = LiveSaver.format;
    return { value: m.percent, caption: `${f.bytes(m.usedBytes)} / ${f.bytes(m.totalBytes)}` };
  }
}
LiveSaver.registerWidget(MemoryWidget);
