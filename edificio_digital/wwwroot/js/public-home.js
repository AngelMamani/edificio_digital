// Animaciones landing pública (reveal, contadores, hero interactivo).
(function () {
  const rootKey = "__edPublicHomeCleanup";

  function prefersReducedMotion() {
    return window.matchMedia("(prefers-reduced-motion: reduce)").matches;
  }

  function animateCount(el, target, durationMs) {
    const start = performance.now();
    const from = 0;
    const tick = (now) => {
      const t = Math.min(1, (now - start) / durationMs);
      const eased = 1 - Math.pow(1 - t, 3);
      el.textContent = String(Math.round(from + (target - from) * eased));
      if (t < 1) requestAnimationFrame(tick);
      else el.textContent = String(target);
    };
    requestAnimationFrame(tick);
  }

  function resolveRoot(rootOrId) {
    if (!rootOrId) return null;
    if (typeof rootOrId === "string") return document.getElementById(rootOrId);
    return rootOrId;
  }

  function initHeroParallax(hero) {
    if (prefersReducedMotion()) return () => {};

    const mesh = hero.querySelector("[data-ed-hero-mesh]");
    const tilt = hero.querySelector("[data-ed-hero-tilt]");
    const orb = hero.querySelector(".ed-hero-pro__orb");
    const spotlight = hero.querySelector("[data-ed-hero-spotlight]");
    let raf = 0;
    let targetX = 0;
    let targetY = 0;
    let currentX = 0;
    let currentY = 0;

    const onMove = (e) => {
      const rect = hero.getBoundingClientRect();
      targetX = ((e.clientX - rect.left) / rect.width - 0.5) * 2;
      targetY = ((e.clientY - rect.top) / rect.height - 0.5) * 2;
      if (spotlight) {
        const x = ((e.clientX - rect.left) / rect.width) * 100;
        const y = ((e.clientY - rect.top) / rect.height) * 100;
        spotlight.style.setProperty("--spot-x", x + "%");
        spotlight.style.setProperty("--spot-y", y + "%");
      }
      hero.classList.add("ed-hero-pro--interactive");
    };

    const onLeave = () => {
      targetX = 0;
      targetY = 0;
      hero.classList.remove("ed-hero-pro--interactive");
    };

    const tick = () => {
      currentX += (targetX - currentX) * 0.08;
      currentY += (targetY - currentY) * 0.08;

      if (mesh) {
        mesh.style.transform =
          "translate3d(" + currentX * 14 + "px," + currentY * 10 + "px,0)";
      }
      if (tilt) {
        tilt.style.transform =
          "perspective(1000px) rotateY(" +
          currentX * 7 +
          "deg) rotateX(" +
          -currentY * 5 +
          "deg) translateZ(0)";
      }
      if (orb) {
        orb.style.transform =
          "translate3d(" +
          currentX * 22 +
          "px," +
          currentY * 18 +
          "px,0)";
      }

      raf = requestAnimationFrame(tick);
    };

    hero.addEventListener("mousemove", onMove);
    hero.addEventListener("mouseleave", onLeave);
    raf = requestAnimationFrame(tick);

    return () => {
      hero.removeEventListener("mousemove", onMove);
      hero.removeEventListener("mouseleave", onLeave);
      cancelAnimationFrame(raf);
      if (mesh) mesh.style.transform = "";
      if (tilt) tilt.style.transform = "";
      if (orb) orb.style.transform = "";
    };
  }

  function initHeroEntrance(hero) {
    const reduced = prefersReducedMotion();
    if (reduced) {
      hero.classList.add("ed-hero-pro--ready");
      return () => {};
    }

    const timer = window.setTimeout(() => hero.classList.add("ed-hero-pro--ready"), 60);
    return () => {
      window.clearTimeout(timer);
      hero.classList.remove("ed-hero-pro--ready");
    };
  }

  function initHomeBanner(banner) {
    if (prefersReducedMotion()) {
      banner.classList.add("ed-home-banner--ready");
      return () => {};
    }

    const mediaWrap = banner.querySelector("[data-ed-home-banner-media]");
    const media = banner.querySelector(".ed-home-banner__media");
    let raf = 0;
    let targetX = 0;
    let targetY = 0;
    let currentX = 0;
    let currentY = 0;

    const onMove = (e) => {
      const rect = banner.getBoundingClientRect();
      targetX = ((e.clientX - rect.left) / rect.width - 0.5) * 2;
      targetY = ((e.clientY - rect.top) / rect.height - 0.5) * 2;
      banner.classList.add("ed-home-banner--interactive");
    };

    const onLeave = () => {
      targetX = 0;
      targetY = 0;
      banner.classList.remove("ed-home-banner--interactive");
    };

    const tick = () => {
      currentX += (targetX - currentX) * 0.07;
      currentY += (targetY - currentY) * 0.07;
      const active = banner.classList.contains("ed-home-banner--interactive");

      if (media) {
        if (active || Math.abs(currentX) > 0.01 || Math.abs(currentY) > 0.01) {
          media.style.transform =
            "scale(1.04) translate3d(" +
            currentX * 10 +
            "px," +
            currentY * 6 +
            "px,0)";
        } else {
          media.style.transform = "";
        }
      }
      if (mediaWrap && active) {
        mediaWrap.style.transform =
          "perspective(1200px) rotateY(" +
          currentX * 2.5 +
          "deg) rotateX(" +
          -currentY * 1.8 +
          "deg)";
      } else if (mediaWrap && banner.classList.contains("ed-home-banner--ready")) {
        mediaWrap.style.transform = "";
      }

      raf = requestAnimationFrame(tick);
    };

    banner.addEventListener("mousemove", onMove);
    banner.addEventListener("mouseleave", onLeave);
    raf = requestAnimationFrame(tick);

    const timer = window.setTimeout(() => banner.classList.add("ed-home-banner--ready"), 80);

    return () => {
      banner.removeEventListener("mousemove", onMove);
      banner.removeEventListener("mouseleave", onLeave);
      cancelAnimationFrame(raf);
      window.clearTimeout(timer);
      banner.classList.remove("ed-home-banner--ready", "ed-home-banner--interactive");
      if (media) media.style.transform = "";
      if (mediaWrap) mediaWrap.style.transform = "";
    };
  }

  function initPublicHome(rootOrId) {
    const root = resolveRoot(rootOrId);
    if (!root) return;

    disposePublicHome(rootOrId);

    const cleanups = [];

    const hero = root.querySelector("[data-ed-hero]");
    if (hero) {
      cleanups.push(initHeroEntrance(hero));
      cleanups.push(initHeroParallax(hero));

      if (!prefersReducedMotion()) {
        hero.querySelectorAll("[data-ed-count]").forEach((el) => {
          const target = parseInt(el.getAttribute("data-ed-count") || "0", 10);
          if (!Number.isNaN(target)) animateCount(el, target, 1200);
        });
      }
    }

    const homeBanner = root.querySelector("[data-ed-home-banner]");
    if (homeBanner) {
      cleanups.push(initHomeBanner(homeBanner));
    }

    if (!prefersReducedMotion()) {
      const revealEls = root.querySelectorAll(".ed-reveal:not(.ed-hero-reveal)");
      const io = new IntersectionObserver(
        (entries) => {
          entries.forEach((entry) => {
            if (!entry.isIntersecting) return;
            entry.target.classList.add("ed-reveal--visible");
            io.unobserve(entry.target);
          });
        },
        { threshold: 0.12, rootMargin: "0px 0px -40px 0px" }
      );
      revealEls.forEach((el) => io.observe(el));
      cleanups.push(() => io.disconnect());
    } else {
      root.querySelectorAll(".ed-reveal").forEach((el) => el.classList.add("ed-reveal--visible"));
    }

    const counters = root.querySelectorAll(
      ".ed-home-stats [data-ed-count], .ed-home-live-card [data-ed-count]"
    );
    if (counters.length && !prefersReducedMotion()) {
      const counterIo = new IntersectionObserver(
        (entries) => {
          entries.forEach((entry) => {
            if (!entry.isIntersecting) return;
            const el = entry.target;
            const target = parseInt(el.getAttribute("data-ed-count") || "0", 10);
            if (!Number.isNaN(target)) animateCount(el, target, 1400);
            counterIo.unobserve(el);
          });
        },
        { threshold: 0.4 }
      );
      counters.forEach((el) => counterIo.observe(el));
      cleanups.push(() => counterIo.disconnect());
    } else {
      counters.forEach((el) => {
        el.textContent = el.getAttribute("data-ed-count") || "0";
      });
    }

    const marquee = root.querySelector(".ed-home-marquee__track");
    if (marquee && !prefersReducedMotion()) {
      const pause = () => {
        marquee.style.animationPlayState = "paused";
      };
      const play = () => {
        marquee.style.animationPlayState = "running";
      };
      marquee.addEventListener("mouseenter", pause);
      marquee.addEventListener("mouseleave", play);
      marquee.addEventListener("focusin", pause);
      marquee.addEventListener("focusout", play);
      cleanups.push(() => {
        marquee.removeEventListener("mouseenter", pause);
        marquee.removeEventListener("mouseleave", play);
        marquee.removeEventListener("focusin", pause);
        marquee.removeEventListener("focusout", play);
      });
    }

    root[rootKey] = () => cleanups.forEach((fn) => fn());
  }

  function disposePublicHome(rootOrId) {
    const root = resolveRoot(rootOrId);
    if (root && typeof root[rootKey] === "function") {
      root[rootKey]();
      delete root[rootKey];
    }
  }

  const brandTiltKey = "__edBrandTiltCleanup";

  function initBrandTilt(scope) {
    const container = scope || document;
    disposeBrandTilt(container);
    if (prefersReducedMotion()) return;

    const zones = container.querySelectorAll(
      ".ed-public-nav__brand, .ed-hero-pro__showcase-core"
    );
    const zoneCleanups = [];

    zones.forEach((zone) => {
      const mark = zone.querySelector(".ed-brand-mark");
      if (!mark) return;

      let raf = 0;
      let targetX = 0;
      let targetY = 0;
      let currentX = 0;
      let currentY = 0;

      const onMove = (e) => {
        const rect = zone.getBoundingClientRect();
        targetX = ((e.clientX - rect.left) / rect.width - 0.5) * 2;
        targetY = ((e.clientY - rect.top) / rect.height - 0.5) * 2;
      };

      const onLeave = () => {
        targetX = 0;
        targetY = 0;
      };

      const tick = () => {
        currentX += (targetX - currentX) * 0.12;
        currentY += (targetY - currentY) * 0.12;
        const rotY = currentX * 11;
        const rotX = -currentY * 9;
        const scale = 1 + Math.min(0.07, Math.hypot(currentX, currentY) * 0.028);
        mark.style.transform =
          "perspective(900px) rotateY(" +
          rotY +
          "deg) rotateX(" +
          rotX +
          "deg) scale(" +
          scale +
          ")";
        raf = requestAnimationFrame(tick);
      };

      zone.addEventListener("mousemove", onMove);
      zone.addEventListener("mouseleave", onLeave);
      raf = requestAnimationFrame(tick);

      zoneCleanups.push(() => {
        zone.removeEventListener("mousemove", onMove);
        zone.removeEventListener("mouseleave", onLeave);
        cancelAnimationFrame(raf);
        mark.style.transform = "";
      });
    });

    if (zoneCleanups.length) {
      container[brandTiltKey] = () => zoneCleanups.forEach((fn) => fn());
    }
  }

  function disposeBrandTilt(scope) {
    const container = scope || document;
    if (typeof container[brandTiltKey] === "function") {
      container[brandTiltKey]();
      delete container[brandTiltKey];
    }
  }

  const navScrollKey = "__edPublicNavScrollCleanup";

  function initPublicNavScroll() {
    disposePublicNavScroll();
    if (prefersReducedMotion()) return;

    const wrap = document.querySelector("[data-ed-public-nav]");
    if (!wrap) return;

    const onScroll = () => {
      wrap.classList.toggle("ed-public-nav-wrap--scrolled", window.scrollY > 20);
    };

    window.addEventListener("scroll", onScroll, { passive: true });
    onScroll();
    document[navScrollKey] = () => window.removeEventListener("scroll", onScroll);
  }

  function disposePublicNavScroll() {
    if (typeof document[navScrollKey] === "function") {
      document[navScrollKey]();
      delete document[navScrollKey];
    }
  }

  window.EdificioDigital = window.EdificioDigital || {};
  window.EdificioDigital.initPublicHome = initPublicHome;
  window.EdificioDigital.disposePublicHome = disposePublicHome;
  window.EdificioDigital.initBrandTilt = initBrandTilt;
  window.EdificioDigital.disposeBrandTilt = disposeBrandTilt;
  window.EdificioDigital.initPublicNavScroll = initPublicNavScroll;
  window.EdificioDigital.disposePublicNavScroll = disposePublicNavScroll;
})();
