// Tema UI: localStorage + html[data-ed-theme="dark"] + color-scheme
(function () {
  const STORAGE_KEY = "ed-ui-theme-v1";

  const defaults = {
    darkMode: false,
    buttonPrimary: "#c62828",
    buttonHover: "#8e1c1c",
    tableHeaderBg: "#1a2744",
    tableHeaderText: "#f8fafc",
    tableRowStripe: "#eef1f6",
    tableRowHover: "#ffebee",
    surfaceBg: "#f4f6fa"
  };

  const darkDefaults = {
    darkMode: true,
    buttonPrimary: "#ef5350",
    buttonHover: "#c62828",
    tableHeaderBg: "#0f172a",
    tableHeaderText: "#f1f5f9",
    tableRowStripe: "#243044",
    tableRowHover: "#334155",
    surfaceBg: "#0f172a"
  };

  function normalizeHex(value, fallback) {
    if (typeof value !== "string") return fallback;
    const v = value.trim();
    return /^#[0-9A-Fa-f]{6}$/.test(v) ? v : fallback;
  }

  function mergeSettings(raw) {
    if (!raw || typeof raw !== "object") return { ...defaults };
    const base = raw.darkMode ? darkDefaults : defaults;
    return {
      darkMode: !!raw.darkMode,
      buttonPrimary: normalizeHex(raw.buttonPrimary, base.buttonPrimary),
      buttonHover: normalizeHex(raw.buttonHover, base.buttonHover),
      tableHeaderBg: normalizeHex(raw.tableHeaderBg, base.tableHeaderBg),
      tableHeaderText: normalizeHex(raw.tableHeaderText, base.tableHeaderText),
      tableRowStripe: normalizeHex(raw.tableRowStripe, base.tableRowStripe),
      tableRowHover: normalizeHex(raw.tableRowHover, base.tableRowHover),
      surfaceBg: normalizeHex(raw.surfaceBg, base.surfaceBg)
    };
  }

  function apply(settings) {
    const s = mergeSettings(settings);
    const root = document.documentElement;

    if (s.darkMode) {
      root.setAttribute("data-ed-theme", "dark");
      root.style.colorScheme = "dark";
    } else {
      root.removeAttribute("data-ed-theme");
      root.style.colorScheme = "light";
    }

    root.style.setProperty("--ed-theme-btn", s.buttonPrimary);
    root.style.setProperty("--ed-theme-btn-hover", s.buttonHover);
    root.style.setProperty("--ed-theme-btn-soft", s.tableRowHover);
    root.style.setProperty("--ed-theme-table-header-bg", s.tableHeaderBg);
    root.style.setProperty("--ed-theme-table-header-text", s.tableHeaderText);
    root.style.setProperty("--ed-theme-table-stripe", s.tableRowStripe);
    root.style.setProperty("--ed-theme-table-hover", s.tableRowHover);
    root.style.setProperty("--ed-theme-surface", s.surfaceBg);

    return s;
  }

  window.EdTheme = {
    load: function () {
      try {
        const raw = localStorage.getItem(STORAGE_KEY);
        if (!raw) return null;
        return apply(JSON.parse(raw));
      } catch {
        return null;
      }
    },
    apply: function (settings) {
      return apply(settings);
    },
    save: function (settings) {
      const s = apply(settings);
      localStorage.setItem(STORAGE_KEY, JSON.stringify(s));
      return s;
    },
    reset: function () {
      localStorage.removeItem(STORAGE_KEY);
      document.documentElement.style.colorScheme = "light";
      [
        "--ed-theme-btn",
        "--ed-theme-btn-hover",
        "--ed-theme-btn-soft",
        "--ed-theme-table-header-bg",
        "--ed-theme-table-header-text",
        "--ed-theme-table-stripe",
        "--ed-theme-table-hover",
        "--ed-theme-surface"
      ].forEach(function (k) {
        document.documentElement.style.removeProperty(k);
      });
      document.documentElement.removeAttribute("data-ed-theme");
      return apply(defaults);
    }
  };

  window.EdTheme.load();
})();
