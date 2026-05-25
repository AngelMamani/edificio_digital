// Ayuda a detectar pantalla en blanco si Blazor WASM no arranca
(function () {
  const loading = document.getElementById("ed-app-loading");
  const errorBox = document.getElementById("ed-app-loading-error");
  const errorText = document.getElementById("ed-app-loading-error-text");
  const maxWaitMs = 45000;
  const started = Date.now();

  function hideLoading() {
    if (!loading) return;
    loading.classList.add("ed-app-loading--hide");
    loading.setAttribute("aria-busy", "false");
    setTimeout(function () { loading.remove(); }, 450);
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
    const msg = String(e.message || "");
    if (
      msg.includes("download") ||
      msg.includes("SRI") ||
      msg.includes("Failed to fetch") ||
      msg.includes("Failed to start platform")
    ) {
      showError(
        "Los archivos de la aplicación no cargaron (caché desactualizada o servidor detenido)."
      );
    }
  });

  window.addEventListener("unhandledrejection", function (e) {
    const msg = String((e.reason && e.reason.message) || e.reason || "");
    if (msg.includes("download") || msg.includes("Failed to fetch") || msg.includes("SRI")) {
      showError(
        "Error al descargar componentes WebAssembly. Detén dotnet run, vuelve a compilar y recarga forzada."
      );
    }
  });

  const poll = window.setInterval(function () {
    if (appRendered()) {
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
