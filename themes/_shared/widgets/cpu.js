class CpuWidget extends LiveSaver.GaugeWidget {
  static id = "cpu";
  static title = "CPU";

  read(s) {
    return { value: s.cpu, caption: s.machineName };
  }
}
LiveSaver.registerWidget(CpuWidget);
