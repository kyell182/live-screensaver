class GpuWidget extends LiveSaver.GaugeWidget {
  static id = "gpu";
  static title = "GPU";

  read(s) {
    return { value: s.gpu, caption: s.gpu === null || s.gpu === undefined ? "geen gegevens" : "3D-belasting" };
  }
}
LiveSaver.registerWidget(GpuWidget);
