/* Voorbeeldgegevens voor de demo-modus (thema ontwerpen in een gewone browser). */
LiveSaver.demoData = (() => {
  const wave = (base, spread, speed = 1) => base + Math.sin((Date.now() / 1000) * speed) * spread + Math.random() * spread * 0.4;
  const hoursFromNow = (h) => new Date(Date.now() + h * 3600_000).toISOString();
  const day = (offset) => new Date(Date.now() + offset * 86400_000).toISOString().slice(0, 10);

  return {
    weather: () => ({
      city: "Brugge", temperature: 6.4, feelsLike: 3.1, humidity: 87, windSpeed: 18, code: 61, isDay: false,
      daily: [
        { date: day(0), code: 61, max: 8, min: 3, rainChance: 80 },
        { date: day(1), code: 3, max: 7, min: 2, rainChance: 20 },
        { date: day(2), code: 2, max: 9, min: 4, rainChance: 10 },
        { date: day(3), code: 0, max: 10, min: 1, rainChance: 0 },
        { date: day(4), code: 95, max: 11, min: 6, rainChance: 70 },
      ],
    }),
    media: (startedAt) => ({
      active: true, playing: true, title: "Derezzed", artist: "Demo Artist", album: "Grid Sessions", app: "Spotify",
      positionSeconds: ((Date.now() - startedAt) / 1000) % 104, durationSeconds: 104,
    }),
    system: () => ({
      machineName: "PREDATOR", cpu: wave(28, 14, 0.7), gpu: wave(12, 9, 0.4),
      memory: { totalBytes: 32 * 1024 ** 3, usedBytes: 14.2 * 1024 ** 3, percent: 44 },
      uptimeSeconds: 3 * 3600 + 1234,
    }),
    disks: () => ({
      disks: [
        { name: "C:", label: "Windows", totalBytes: 1e12, freeBytes: 2.1e11, percentUsed: 79 },
        { name: "D:", label: "Data", totalBytes: 2e12, freeBytes: 1.2e12, percentUsed: 40 },
      ],
    }),
    network: () => {
      const down = wave(2.5e6, 2e6, 1.3), up = wave(3e5, 2e5);
      return {
        adapter: "Ethernet", ipv4: "192.168.1.42/24", online: true, downBytesPerSec: down, upBytesPerSec: up, hiddenCount: 2,
        interfaces: [
          { name: "Ethernet", kind: "ethernet", isMain: true, ipv4: "192.168.1.42/24", gateway: "192.168.1.1", dns: ["192.168.1.1", "1.1.1.1"],
            linkBitsPerSec: 2.5e9, ipv6: null, mac: null, ssid: null, signalBars: null, downBytesPerSec: down * 0.8, upBytesPerSec: up * 0.7 },
          { name: "Wi-Fi", kind: "wifi", isMain: false, ipv4: "192.168.1.57/24", gateway: "192.168.1.1", dns: ["192.168.1.1"],
            linkBitsPerSec: 8.66e8, ipv6: null, mac: null, ssid: "Thuis-5G", signalBars: 4, downBytesPerSec: down * 0.2, upBytesPerSec: up * 0.3 },
          { name: "Tailscale", kind: "vpn", isMain: false, ipv4: "100.101.12.7/32", gateway: null, dns: ["100.100.100.100"],
            linkBitsPerSec: null, ipv6: null, mac: null, ssid: null, signalBars: null, downBytesPerSec: wave(4e4, 3e4), upBytesPerSec: wave(1e4, 8e3) },
        ],
      };
    },
    battery: () => ({ hasBattery: true, percent: 76, charging: false, pluggedIn: false, remainingMinutes: 214 }),
    calendar: () => ({
      events: [
        { title: "Labo Embedded", start: hoursFromNow(14), end: hoursFromNow(17), allDay: false, location: "VIVES Brugge" },
        { title: "Enterprise Networks", start: hoursFromNow(38), end: hoursFromNow(40), allDay: false, location: null },
        { title: "Deadline integratieopdracht", start: hoursFromNow(60), allDay: true },
      ],
    }),
    news: () => ({
      source: "Demo-nieuws",
      items: [
        { title: "Nieuwe Raspberry Pi aangekondigd" },
        { title: "Storm verwacht aan de kust dit weekend" },
        { title: "Club Brugge wint opnieuw" },
        { title: "Open-source schermbeveiliging verovert bureaubladen" },
      ],
    }),
    ping: () => ({
      hosts: [
        { name: "Proxmox", address: "192.168.1.10", online: true, milliseconds: 2 },
        { name: "Router", address: "192.168.1.1", online: true, milliseconds: 1 },
        { name: "Pi 5", address: "192.168.1.30", online: false, milliseconds: null },
      ],
    }),
    "proxmox-history": () => {
      const now = Math.floor(Date.now() / 1000);
      const series = (base, swing, seed) => Array.from({ length: 60 }, (_, i) => ({
        time: now - (59 - i) * 60,
        cpu: Math.max(1, base + swing * Math.sin(i / 6 + seed) + Math.random() * swing * 0.6),
        memory: 55 + 6 * Math.sin(i / 20 + seed),
        netIn: 4e5 + 3e5 * Math.abs(Math.sin(i / 4 + seed)),
        netOut: 1e5 + 8e4 * Math.abs(Math.cos(i / 5 + seed)),
      }));
      return {
        timeframe: "hour",
        nodes: [{ name: "pve", kind: "node", id: null, points: series(18, 8, 0) }],
        guests: [
          { name: "minecraft", kind: "qemu", id: 101, points: series(35, 15, 1) },
          { name: "jellyfin", kind: "lxc", id: 105, points: series(12, 10, 2) },
          { name: "traefik", kind: "lxc", id: 102, points: series(4, 2, 3) },
        ],
      };
    },
    proxmox: () => ({
      nodes: [{ name: "pve", online: true, cpuPercent: wave(18, 8), memoryPercent: 61, uptimeSeconds: 12 * 86400 + 4000 }],
      guestsRunning: 5, guestsTotal: 7,
    }),
  };
})();
