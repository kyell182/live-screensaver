/*
 * Code: vult de achtergrond met regels "code" (een mengeling van C, Python, JS en config)
 * met eenvoudige kleuring en regelnummers. Het blok staat er twee keer in, zodat het
 * naadloos omhoog kan blijven schuiven.
 */
(() => {
  const host = document.querySelector("[data-code]");
  if (!host) return;

  const LINES = [
    "#include <stdint.h>", "", "void setup() {", "  pinMode(LED_PIN, OUTPUT);", "  Serial.begin(115200);", "}", "",
    "void loop() {", "  uint16_t raw = analogRead(A0);  // sensor", "  float volt = raw * 3.3f / 4095;", "  digitalWrite(LED_PIN, volt > 1.6f);", "  delay(250);", "}", "",
    "def ping(host: str) -> bool:", "    \"\"\"Is de host bereikbaar?\"\"\"", "    return subprocess.run([\"ping\", \"-c1\", host]).returncode == 0", "",
    "for node in [\"pve\", \"nas\", \"pi5\"]:", "    print(f\"{node}: {'up' if ping(node) else 'down'}\")", "",
    "const saver = new LiveSaver.App(stage);", "saver.on(\"data\", (src, json) => render(src, json));", "await saver.start();", "",
    "interface eth0", "  address 192.168.1.10/24", "  gateway 192.168.1.1", "",
    "class Widget {", "  update(payload) { this.el.textContent = payload.value; }", "}", "",
    "git commit -m \"Bambu-widget met AMS\"", "git push origin main", "",
    "SELECT name, status FROM printers WHERE status = 'RUNNING';", "",
    "while True:", "    temp = sensor.read()", "    mqtt.publish(\"thuis/temp\", temp)", "    time.sleep(5)", "",
  ];
  const KEYWORDS = new Set(["void", "const", "let", "await", "new", "return", "def", "for", "in", "while", "class",
    "import", "interface", "if", "else", "True", "False", "SELECT", "FROM", "WHERE", "float", "uint16_t"]);
  // Eén doorloop: strings, commentaar, getallen en woorden, elk maar één keer gekleurd.
  const TOKEN = /(\/\/.*$|#(?!include).*$)|(".*?"|'.*?')|(\b\d+(?:\.\d+)?f?\b)|([A-Za-z_]\w*)/g;

  const escape = (s) => s.replace(/[&<>]/g, (c) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;" })[c]);
  const span = (cls, text) => `<span class="${cls}">${escape(text)}</span>`;
  const highlight = (line) => {
    let html = "", last = 0;
    for (const m of line.matchAll(TOKEN)) {
      html += escape(line.slice(last, m.index));
      const [text, comment, str, num, word] = m;
      if (comment) html += span("c-com", text);
      else if (str) html += span("c-str", text);
      else if (num) html += span("c-num", text);
      else html += KEYWORDS.has(word) ? span("c-key", text) : escape(text);
      last = m.index + text.length;
    }
    return html + escape(line.slice(last));
  };

  const block = (offset) =>
    LINES.map((line, i) => `<div class="code-line"><span class="code-nr">${offset + i + 1}</span>${highlight(line) || "&nbsp;"}</div>`).join("");

  // Twee identieke helften: bij 50% verschuiving ziet het er hetzelfde uit als bij 0%.
  host.innerHTML = `<div class="code-scroll">${block(0)}${block(0)}</div>`;
})();
