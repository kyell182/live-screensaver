/*
 * LiveSaver loader – laadt alle gedeelde scripts in de juiste volgorde.
 * Een thema hoeft alleen dit bestand en _shared/base.css op te nemen.
 */
(function () {
  const base = document.currentScript.src.replace(/loader\.js(\?.*)?$/, "");

  const scripts = [
    "core/namespace.js",
    "core/dom.js",
    "core/format.js",
    "core/weather-codes.js",
    "core/icons.js",
    "core/gauge.js",
    "core/widget.js",
    "core/gauge-widget.js",
    "core/device-list.js",
    "core/widget-group.js",
    "core/line-chart.js",
    "widgets/clock.js",
    "widgets/date.js",
    "widgets/greeting.js",
    "widgets/message.js",
    "widgets/weather.js",
    "widgets/forecast.js",
    "widgets/media.js",
    "widgets/cpu.js",
    "widgets/memory.js",
    "widgets/gpu.js",
    "widgets/uptime.js",
    "widgets/disks.js",
    "widgets/network-interface.js",
    "widgets/network.js",
    "widgets/battery.js",
    "widgets/calendar.js",
    "widgets/news.js",
    "widgets/hosts.js",
    "widgets/proxmox.js",
    "widgets/proxmox-history.js",
    "core/spectrum.js",
    "core/live-frame.js",
    "core/screen-care.js",
    "core/zone-fitter.js",
    "core/plugin-loader.js",
    "core/free-slot.js",
    "editor/history.js",
    "editor/slot-handle.js",
    "editor/palette.js",
    "editor/layout-editor.js",
    "core/bridge.js",
    "core/demo-data.js",
    "core/demo.js",
    "core/app.js",
  ];

  for (const path of scripts) {
    const el = document.createElement("script");
    el.src = base + path;
    el.async = false; // volgorde behouden
    document.head.appendChild(el);
  }
})();
