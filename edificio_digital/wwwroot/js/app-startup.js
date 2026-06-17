// Ayuda a detectar pantalla en blanco si Blazor WASM no arranca
(function () {
  const loading = document.getElementById("ed-app-loading");
  const errorBox = document.getElementById("ed-app-loading-error");
  const errorText = document.getElementById("ed-app-loading-error-text");
  const maxWaitMs = 45000;
  const started = Date.now();
  const reloadKey = "ed-wasm-cache-reload";

  function isWasmAssetError(message) {
    const msg = String(message || "");
    return (
      msg.includes("download") ||
      msg.includes("SRI") ||
      msg.includes("integrity") ||
      msg.includes("Failed to fetch") ||
      msg.includes("Failed to start platform")
    );
  }

  function tryRecoverFromStaleCache() {
    if (sessionStorage.getItem(reloadKey)) return false;
    sessionStorage.setItem(reloadKey, "1");
    if (window.caches && typeof window.caches.keys === "function") {
      window.caches.keys().then(function (keys) {
        return Promise.all(keys.map(function (k) { return window.caches.delete(k); }));
      }).catch(function () { /* ignore */ });
    }
    const url = new URL(window.location.href);
    url.searchParams.set("_cb", Date.now().toString());
    window.location.replace(url.toString());
    return true;
  }

  function hideLoading() {
    if (!loading) return;
    loading.classList.add("ed-app-loading--hide");
    loading.setAttribute("aria-busy", "false");
    setTimeout(function () { loading.remove(); }, 450);
    if (window.EdificioDigital && typeof window.EdificioDigital.initBrandTilt === "function") {
      window.EdificioDigital.initBrandTilt(document);
    }
    if (window.EdificioDigital && typeof window.EdificioDigital.initPublicNavScroll === "function") {
      window.EdificioDigital.initPublicNavScroll();
    }
  }

  function showError(message) {
    if (!errorBox || !errorText) return;
    errorText.textContent = message;
    errorBox.hidden = false;
    loading?.setAttribute("aria-busy", "false");
  }

  function appRendered() {
    return !!document.querySelector(
      ".layout-public, .layout-admin, .layout-solicitante, .ed-login-page, .ed-app-route-ready"
    );
  }

  window.addEventListener("error", function (e) {
    if (!isWasmAssetError(e.message)) return;
    if (tryRecoverFromStaleCache()) return;
    showError(
      "Los archivos WASM no cargaron. Cierra otras ventanas de dotnet run, recompila y borra datos del sitio (DevTools → Application → Clear site data)."
    );
  });

  window.addEventListener("unhandledrejection", function (e) {
    const msg = String((e.reason && e.reason.message) || e.reason || "");
    if (!isWasmAssetError(msg)) return;
    if (tryRecoverFromStaleCache()) return;
    showError(
      "Error al descargar componentes WebAssembly. Detén dotnet run, vuelve a compilar y recarga forzada (Ctrl+Shift+R)."
    );
  });

  const poll = window.setInterval(function () {
    if (appRendered()) {
      sessionStorage.removeItem(reloadKey);
      hideLoading();
      window.clearInterval(poll);
      return;
    }
    if (Date.now() - started > maxWaitMs) {
      window.clearInterval(poll);
      showError(
        "La carga superó el tiempo límite. Confirma PostgreSQL, http://localhost:5049 y que no haya otro dotnet run bloqueando archivos."
      );
    }
  }, 250);

  if (window.Blazor && typeof window.Blazor.addEventListener === "function") {
    window.Blazor.addEventListener("enhancedload", hideLoading);
  }
})();
