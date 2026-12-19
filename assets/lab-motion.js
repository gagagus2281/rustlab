/* RustLab preview: local motion enhancements, no requests or telemetry. */
(() => {
  "use strict";
  const root = document.documentElement;
  const preference = window.matchMedia("(prefers-reduced-motion: reduce)");
  const colors = window.matchMedia("(forced-colors: active)");
  const precision = window.matchMedia("(any-hover: hover) and (any-pointer: fine)");
  const theaters = [...document.querySelectorAll("[data-motion-theater]")];
  const storageKey = "rustlab.preview.motion.paused";
  let paused = false;
  try { paused = localStorage.getItem(storageKey) === "1"; } catch {}
  const isAvailable = () => !preference.matches && !colors.matches;
  const isActive = () => isAvailable() && !paused && !document.hidden;
  const buttons = [];
  const effects = [];
  const visibleTheaters = new Set();
  const activeAnimations = new Set();
  let frameId = 0;
  let frameTime = 0;

  const el = (name, className) => {
    const item = document.createElement(name);
    item.className = className;
    return item;
  };
  // The timeline is derived from actual document position, not a wheel listener or a one-shot reveal.
  const clip01 = (value) => Math.max(0, Math.min(1, value));
  const chapters = [];
  const scrollItems = [];
  let scrollFrame = 0;
  let needsLayout = true;
  let addressed = null;
  let viewport = 0;
  const layoutPosition = (element) => {
    let top = 0, left = 0;
    for (let node = element; node; node = node.offsetParent) {
      top += node.offsetTop;
      left += node.offsetLeft;
    }
    return { top, left };
  };
  function renderScroll() {
    scrollFrame = 0;
    if (!isActive()) return;
    const y = window.scrollY;
    if (needsLayout) {
      viewport = window.visualViewport?.height || window.innerHeight;
      const width = document.documentElement.clientWidth;
      const compact = width < 640;
      needsLayout = false;
      for (const item of scrollItems) {
        const { top, left } = layoutPosition(item.node);
        item.top = top;
        const lateralRoom = item.side < 0 ? left : width - left - item.node.offsetWidth;
        item.travel = Math.max(0, Math.min(lateralRoom - 3, compact ? 19 : 110));
        item.lift = item.heading ? 41 : (compact ? 42 : 65);
        item.twist = item.heading ? 0 : (compact ? 1.2 : 2.7);
        item.range = Math.min(item.heading ? 340 : 460, Math.max(185, viewport * (item.heading ? .37 : .48)));
        item.stagger = item.heading ? 0 : (compact ? 3 : 9) * item.index;
      }
      for (const chapter of chapters) {
        // A sticky lead can be pinned when reloading or resizing mid-page. Use its section's unpinned origin.
        if (chapter.heading) {
          const chapterTop = layoutPosition(chapter.node).top;
          chapter.heading.top = chapterTop + (parseFloat(getComputedStyle(chapter.node).paddingTop) || 0);
        }
        chapter.start = (chapter.heading?.top ?? chapter.items[0].top) - viewport * .96;
        const tail = chapter.items[chapter.items.length - 1];
        chapter.range = Math.max(190, tail.top - viewport * .96 + tail.range - chapter.start + tail.stagger);
      }
    }
    for (const chapter of chapters) {
      const progress = clip01((y - chapter.start) / chapter.range).toFixed(4);
      if (chapter.progress === progress) continue;
      chapter.progress = progress;
      chapter.node.style.setProperty("--lab-chapter-progress", progress);
    }
    for (const item of scrollItems) {
      const progress = clip01((y + viewport * .96 - item.top - item.stagger) / item.range);
      const eased = progress * (1.24 - .24 * progress);
      const rest = 1 - eased;
      const key = [progress.toFixed(4),item.travel,item.lift,item.twist].join("/");
      if (item.key === key) continue;
      item.key = key;
      const css = item.node.style;
      css.setProperty("--lab-scroll-progress", progress.toFixed(4));
      css.setProperty("--lab-scroll-opacity", (.43 + .57 * eased).toFixed(3));
      css.setProperty("--lab-scroll-x", (item.side * item.travel * rest).toFixed(2) + "px");
      css.setProperty("--lab-scroll-y", (item.lift * rest).toFixed(2) + "px");
      css.setProperty("--lab-scroll-turn", (-item.side * item.twist * rest).toFixed(2) + "deg");
      css.setProperty("--lab-scroll-scale", (.955 + .045 * eased).toFixed(4));
    }
  }
  function queueScroll(measure = false) {
    if (measure) needsLayout = true;
    if (scrollFrame || !isActive() || !scrollItems.length) return;
    scrollFrame = requestAnimationFrame(renderScroll);
  }
  function clearAddress() {
    addressed?.classList.remove("lab-scroll-addressed");
    addressed = null;
  }
  function markAddress() {
    clearAddress();
    if (!location.hash) return;
    let id;
    try { id = decodeURIComponent(location.hash.slice(1)); } catch { return; }
    const anchor = document.getElementById(id);
    addressed = anchor?.closest(".lab-scroll-item") || anchor?.querySelector(".lab-scroll-heading");
    addressed?.classList.add("lab-scroll-addressed");
  }
  function bootScroll() {
    for (const chapter of document.querySelectorAll("#features, #tools")) {
      const heading = chapter.querySelector(".section-heading[data-motion-reveal]");
      const authored = [...chapter.querySelectorAll("[data-scroll-card]")];
      const cards = authored.length ? authored : [...chapter.querySelectorAll(".module-card[data-motion-reveal], .tool-card[data-motion-reveal]")];
      if (!cards.length) continue;
      chapter.classList.add("lab-scroll-chapter");
      const makeItem = (node, ix, isHeading = false) => {
        const lane = node.dataset.motionLane;
        const side = lane === "left" ? -1 : lane === "right" ? 1 : lane === "up" || isHeading ? 0 : ix % 2 ? 1 : -1;
        node.classList.add("lab-scroll-item", isHeading ? "lab-scroll-heading" : "lab-scroll-card");
        const item = { node, side, index: ix, heading: isHeading };
        scrollItems.push(item);
        return item;
      };
      const headingItem = heading ? makeItem(heading, 0, true) : null;
      const items = cards.map((card, ix) => makeItem(card, ix));
      if (heading) {
        const rail = el("span", "lab-scroll-rail");
        rail.setAttribute("aria-hidden", "true");
        rail.append(el("span", "lab-scroll-rail-fill"));
        heading.append(rail);
      }
      chapters.push({ node:chapter, items, heading:headingItem });
    }
    if (!scrollItems.length) return;
    markAddress();
    window.addEventListener("hashchange", () => { markAddress(); queueScroll(true); });
    for (const type of ["wheel", "touchmove"]) window.addEventListener(type, clearAddress, { passive:true });
    window.addEventListener("keydown", (event) => {
      if (["PageUp", "PageDown", "Home", "End", "ArrowUp", "ArrowDown", " "].includes(event.key)) clearAddress();
    });
    window.visualViewport?.addEventListener("resize", () => queueScroll(true), { passive:true });
    if ("ResizeObserver" in window) {
      const observer = new ResizeObserver(() => queueScroll(true));
      const main = document.querySelector("main");
      if (main) observer.observe(main);
      for (const chapter of chapters) observer.observe(chapter.node);
    }
    document.fonts?.ready.then(() => queueScroll(true));
  }
  const animate = (element, keyframes, options) => {
    if (!isActive() || !element.animate) return;
    const motion = element.animate(keyframes, options);
    activeAnimations.add(motion);
    const clear = () => activeAnimations.delete(motion);
    motion.addEventListener("finish", clear, { once: true });
    motion.addEventListener("cancel", clear, { once: true });
  };
  function renderFrame(now) {
    frameId = 0;
    const mix = frameTime ? 1 - Math.exp(-Math.min(now - frameTime, 30) / 46) : .30;
    frameTime = now;
    let needsFrame = false;
    for (const item of effects) {
      const { target } = item;
      if (!item.dirty) continue;
      const deltaX = item.goalX - item.x;
      const deltaY = item.goalY - item.y;
      item.dirty = Math.abs(deltaX) + Math.abs(deltaY) > .11;
      item.x = item.dirty ? item.x + deltaX * mix : item.goalX;
      item.y = item.dirty ? item.y + deltaY * mix : item.goalY;
      target.style.setProperty("--lab-light-x", item.x.toFixed(1) + "px");
      target.style.setProperty("--lab-light-y", item.y.toFixed(1) + "px");
      if (item.theater) {
        item.rect ??= target.getBoundingClientRect();
        const panX = Math.max(-1, Math.min(1, item.x / (item.rect.width || 1) * 2 - 1));
        const panY = Math.max(-1, Math.min(1, item.y / (item.rect.height || 1) * 2 - 1));
        const tilt = Math.min(1, Math.hypot(panX, panY)) * 3.25;
        target.style.setProperty("--lab-pan-x", panX.toFixed(3));
        target.style.setProperty("--lab-pan-y", panY.toFixed(3));
        target.style.setProperty("--lab-rot-x", (-panY).toFixed(3));
        target.style.setProperty("--lab-rot-y", panX.toFixed(3));
        target.style.setProperty("--lab-rot-angle", tilt.toFixed(2) + "deg");
      }
      needsFrame ||= item.dirty;
    }
    if (needsFrame && isActive()) frameId = requestAnimationFrame(renderFrame);
    else frameTime = 0;
  }
  const scheduleFrame = () => {
    if (!frameId && isActive()) frameId = requestAnimationFrame(renderFrame);
  };
  function addEffect(target, theater) {
    const item = { target, theater, rect: null, x: 0, y: 0, goalX: 0, goalY: 0, dirty: false };
    effects.push(item);
    const point = (event) => {
      if (!isActive() || !precision.matches || event.pointerType === "touch") return;
      if (!item.rect) item.rect = target.getBoundingClientRect();
      item.goalX = event.clientX - item.rect.left;
      item.goalY = event.clientY - item.rect.top;
      if (!target.classList.contains("lab-motion-point")) {
        if (theater) {
          item.x = item.rect.width / 2;
          item.y = item.rect.height / 2;
        } else {
          item.x = item.goalX;
          item.y = item.goalY;
        }
        target.classList.add("lab-motion-point");
      }
      item.dirty = true;
      scheduleFrame();
    };
    const reset = () => {
      target.classList.remove("lab-motion-point");
      item.rect ??= target.getBoundingClientRect();
      item.goalX = item.rect.width / 2;
      item.goalY = item.rect.height / 2;
      item.dirty = true;
      scheduleFrame();
    };
    target.addEventListener("pointermove", point, { passive: true });
    target.addEventListener("pointerleave", reset, { passive: true });
    target.addEventListener("pointercancel", reset, { passive: true });
  }
  function resetPointerEffects() {
    if (frameId) cancelAnimationFrame(frameId);
    frameId = 0;
    frameTime = 0;
    for (const item of effects) {
      item.target.classList.remove("lab-motion-point");
      for (const property of ["--lab-pan-x","--lab-pan-y","--lab-light-x","--lab-light-y","--lab-rot-x","--lab-rot-y","--lab-rot-angle"]) {
        item.target.style.removeProperty(property);
      }
      item.dirty = false;
      item.rect = null;
    }
  }
  function sync() {
    root.dataset.labMotion = isAvailable() && !paused && !document.hidden ? "active" : "paused";
    for (const button of buttons) {
      button.hidden = !isAvailable();
      button.setAttribute("aria-pressed", paused ? "true" : "false");
      button.title = paused ? "Включить анимацию" : "Пауза анимации";
    }
    for (const theater of theaters) {
      theater.classList.toggle("lab-theater-live", isActive() && visibleTheaters.has(theater));
    }
    if (!isActive()) {
      resetPointerEffects();
      if (scrollFrame) cancelAnimationFrame(scrollFrame);
      scrollFrame = 0;
      for (const motion of activeAnimations) motion.cancel();
      activeAnimations.clear();
    } else queueScroll(true);
  }

  root.classList.add("lab-motion-root");
  for (const theater of theaters) {
    const atmosphere = el("div", "lab-theater-motion");
    atmosphere.setAttribute("aria-hidden", "true");
    for (const layer of ["lab-heat", "lab-echo", "lab-scan", "lab-pointer-light"]) {
      atmosphere.append(el("span", layer));
    }
    theater.append(atmosphere);
    const button = el("button", "lab-motion-toggle");
    button.type = "button";
    button.setAttribute("aria-label", "Пауза анимации");
    button.innerHTML = '<svg viewBox="0 0 20 20" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path class="lab-pause" d="M7 5v10m6-10v10"/><path class="lab-play" d="M7 4.5 15 10l-8 5.5z"/></svg>';
    theater.append(button);
    buttons.push(button);
    button.addEventListener("click", () => {
      paused = !paused;
      try { localStorage.setItem(storageKey, paused ? "1" : "0"); } catch {}
      sync();
    });
    theater.addEventListener("change", (event) => {
      if (!event.target.matches?.('input[type="radio"]') || !isActive()) return;
      requestAnimationFrame(() => {
        const panel = [...theater.querySelectorAll(".mode-panel")].find(item => item.getClientRects().length && getComputedStyle(item).visibility !== "hidden");
        if (panel) {
          animate(panel, [{ opacity:.58, transform:"translateY(6px)" }, { opacity:1, transform:"none" }],
            { duration: 285, easing:"cubic-bezier(.2,.7,.2,1)" });
          for (const meter of panel.querySelectorAll("[data-motion-meter]")) {
            animate(meter, [{ scale:".05 1" }, { scale:"1 1" }], { duration: 470, easing:"cubic-bezier(.2,.7,.2,1)" });
          }
        }
      });
    });
    addEffect(theater, true);
  }
  for (const track of document.querySelectorAll("[data-motion-track]")) {
    const light = el("span", "lab-card-light");
    light.setAttribute("aria-hidden", "true");
    track.append(light);
    addEffect(track, false);
  }

  if ("IntersectionObserver" in window) {
    const theaterObserver = new IntersectionObserver((entries) => {
      for (const entry of entries) {
        if (entry.isIntersecting) visibleTheaters.add(entry.target);
        else visibleTheaters.delete(entry.target);
        entry.target.classList.toggle("lab-theater-live", isActive() && entry.isIntersecting);
      }
    });
    for (const theater of theaters) theaterObserver.observe(theater);

  }
  bootScroll();
  if (isActive() && !location.hash) {
    root.classList.add("lab-motion-boot");
    window.setTimeout(() => root.classList.remove("lab-motion-boot"), 1150);
  }
  const invalidateRects = () => { for (const item of effects) item.rect = null; };
  window.addEventListener("resize", () => { invalidateRects(); queueScroll(true); }, { passive:true });
  window.addEventListener("scroll", () => { invalidateRects(); queueScroll(); }, { passive:true });
  window.addEventListener("pageshow", () => { markAddress(); queueScroll(true); }, { passive:true });
  document.addEventListener("visibilitychange", sync);
  preference.addEventListener?.("change", sync);
  colors.addEventListener?.("change", sync);
  precision.addEventListener?.("change", resetPointerEffects);
  sync();
})();
