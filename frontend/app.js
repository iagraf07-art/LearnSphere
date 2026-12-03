/* LearnSphere — frontend behaviour
   Reveal-on-scroll, counters, tilt, parallax, menu, FAQ, courses.
   Everything degrades gracefully: no JS means a fully readable static page. */

(function () {
  "use strict";

  const reducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
  const finePointer = window.matchMedia("(hover: hover) and (pointer: fine)").matches;

  /* ---------------------------------------------------------------------- */
  /* Reveal on scroll                                                        */
  /* ---------------------------------------------------------------------- */

  const revealQueue = [];

  function checkReveal() {
    if (revealQueue.length === 0) return;
    const viewport = window.innerHeight || document.documentElement.clientHeight;

    for (let index = revealQueue.length - 1; index >= 0; index -= 1) {
      const element = revealQueue[index];
      const rect = element.getBoundingClientRect();
      if (rect.top < viewport * 0.9 && rect.bottom > 0) {
        element.classList.add("in");
        revealQueue.splice(index, 1);
      }
    }
  }

  function observeReveal(element) {
    if (!element || element.classList.contains("in")) return;
    if (reducedMotion) {
      element.classList.add("in");
      return;
    }
    revealQueue.push(element);
    checkReveal();
  }

  /* ---------------------------------------------------------------------- */
  /* Counters                                                                */
  /* ---------------------------------------------------------------------- */

  const easeOutExpo = (t) => (t === 1 ? 1 : 1 - Math.pow(2, -10 * t));

  function runCounter(element) {
    const target = Number(element.dataset.count || 0);
    if (reducedMotion) {
      element.textContent = String(target);
      return;
    }
    const duration = 1400;
    const start = performance.now();

    function frame(now) {
      const progress = Math.min(Math.max((now - start) / duration, 0), 1);
      element.textContent = String(Math.round(easeOutExpo(progress) * target));
      if (progress < 1) requestAnimationFrame(frame);
    }

    requestAnimationFrame(frame);
  }

  const counterQueue = [];

  function checkCounters() {
    if (counterQueue.length === 0) return;
    const viewport = window.innerHeight || document.documentElement.clientHeight;

    for (let index = counterQueue.length - 1; index >= 0; index -= 1) {
      const element = counterQueue[index];
      const rect = element.getBoundingClientRect();
      if (rect.top < viewport * 0.9 && rect.bottom > 0) {
        counterQueue.splice(index, 1);
        runCounter(element);
      }
    }
  }

  /* ---------------------------------------------------------------------- */
  /* Tilt + spotlight for cards                                              */
  /* ---------------------------------------------------------------------- */

  function bindCard(card) {
    if (!card || card.dataset.bound === "1") return;
    card.dataset.bound = "1";

    const maxTilt = card.classList.contains("direction-card") ? 7 : 5;

    card.addEventListener("pointermove", (event) => {
      if (!finePointer || reducedMotion) return;
      const rect = card.getBoundingClientRect();
      const x = (event.clientX - rect.left) / rect.width;
      const y = (event.clientY - rect.top) / rect.height;

      card.style.setProperty("--mx", (x * 100).toFixed(1) + "%");
      card.style.setProperty("--my", (y * 100).toFixed(1) + "%");
      card.style.setProperty("--ry", ((x - 0.5) * maxTilt).toFixed(2) + "deg");
      card.style.setProperty("--rx", ((0.5 - y) * maxTilt).toFixed(2) + "deg");
    });

    card.addEventListener("pointerleave", () => {
      card.style.setProperty("--rx", "0deg");
      card.style.setProperty("--ry", "0deg");
      card.style.setProperty("--mx", "50%");
      card.style.setProperty("--my", "0%");
    });
  }

  /* ---------------------------------------------------------------------- */
  /* Pointer: cursor glow + hero parallax                                    */
  /* ---------------------------------------------------------------------- */

  const glow = document.getElementById("cursorGlow");
  const orbStage = document.getElementById("orbStage");

  let pointerX = 0;
  let pointerY = 0;
  let glowX = 0;
  let glowY = 0;
  let glowVisible = false;
  let pointerFrame = 0;

  function animatePointer() {
    pointerFrame = 0;

    if (glow) {
      glowX += (pointerX - glowX) * 0.14;
      glowY += (pointerY - glowY) * 0.14;
      glow.style.transform = `translate3d(${glowX.toFixed(1)}px, ${glowY.toFixed(1)}px, 0)`;
      if (glowVisible) glow.classList.add("is-on");
    }

    if (orbStage && finePointer && !reducedMotion) {
      const nx = pointerX / window.innerWidth - 0.5;
      const ny = pointerY / window.innerHeight - 0.5;
      orbStage.style.setProperty("--px", (nx * 34).toFixed(1) + "px");
      orbStage.style.setProperty("--py", (ny * 30).toFixed(1) + "px");
    }
  }

  if (finePointer && !reducedMotion) {
    window.addEventListener(
      "pointermove",
      (event) => {
        pointerX = event.clientX;
        pointerY = event.clientY;
        glowVisible = true;
        if (!pointerFrame) pointerFrame = requestAnimationFrame(animatePointer);
      },
      { passive: true }
    );

    document.addEventListener("pointerleave", () => {
      glowVisible = false;
      if (glow) glow.classList.remove("is-on");
    });
  }

  /* ---------------------------------------------------------------------- */
  /* Header, progress bar, back-to-top                                       */
  /* ---------------------------------------------------------------------- */

  const topbar = document.getElementById("topbar");
  const scrollBar = document.getElementById("scrollBar");
  const toTop = document.getElementById("toTop");
  let scrollFrame = 0;

  function onScroll() {
    scrollFrame = 0;
    const y = window.scrollY || window.pageYOffset;
    const height = document.documentElement.scrollHeight - window.innerHeight;

    if (topbar) topbar.classList.toggle("is-scrolled", y > 8);
    if (toTop) toTop.classList.toggle("is-on", y > 620);
    if (scrollBar) scrollBar.style.width = (height > 0 ? (y / height) * 100 : 0).toFixed(2) + "%";

    checkReveal();
    checkCounters();
  }

  window.addEventListener(
    "scroll",
    () => {
      if (!scrollFrame) scrollFrame = requestAnimationFrame(onScroll);
    },
    { passive: true }
  );

  if (toTop) {
    toTop.addEventListener("click", () => {
      window.scrollTo({ top: 0, behavior: reducedMotion ? "auto" : "smooth" });
    });
  }

  /* ---------------------------------------------------------------------- */
  /* Mobile menu                                                             */
  /* ---------------------------------------------------------------------- */

  const burger = document.getElementById("burger");
  const mobileMenu = document.getElementById("mobileMenu");

  function setMenu(open) {
    if (!burger || !mobileMenu) return;
    burger.setAttribute("aria-expanded", String(open));
    burger.setAttribute("aria-label", open ? "Закрыть меню" : "Открыть меню");
    mobileMenu.classList.toggle("is-open", open);
    mobileMenu.toggleAttribute("inert", !open);
    document.body.classList.toggle("menu-open", open);
  }

  if (burger && mobileMenu) {
    setMenu(false);
    burger.addEventListener("click", () => {
      setMenu(burger.getAttribute("aria-expanded") !== "true");
    });
    mobileMenu.addEventListener("click", (event) => {
      if (event.target.closest("a")) setMenu(false);
    });
    document.addEventListener("keydown", (event) => {
      if (event.key === "Escape") setMenu(false);
    });
    window.addEventListener("resize", () => {
      if (window.innerWidth > 820) setMenu(false);
    });
  }

  /* ---------------------------------------------------------------------- */
  /* FAQ accordion                                                           */
  /* ---------------------------------------------------------------------- */

  const faqItems = Array.from(document.querySelectorAll(".faq-item"));

  function closeFaq(item) {
    item.classList.remove("is-open");
    const button = item.querySelector(".faq-question");
    const answer = item.querySelector(".faq-answer");
    if (button) button.setAttribute("aria-expanded", "false");
    if (answer) answer.style.maxHeight = "0px";
  }

  function openFaq(item) {
    item.classList.add("is-open");
    const button = item.querySelector(".faq-question");
    const answer = item.querySelector(".faq-answer");
    if (button) button.setAttribute("aria-expanded", "true");
    if (answer) answer.style.maxHeight = answer.scrollHeight + "px";
  }

  faqItems.forEach((item) => {
    const button = item.querySelector(".faq-question");
    if (!button) return;
    button.addEventListener("click", () => {
      const isOpen = item.classList.contains("is-open");
      faqItems.forEach((other) => {
        if (other !== item) closeFaq(other);
      });
      if (isOpen) closeFaq(item);
      else openFaq(item);
    });
  });

  window.addEventListener("resize", () => {
    faqItems.forEach((item) => {
      if (!item.classList.contains("is-open")) return;
      const answer = item.querySelector(".faq-answer");
      if (answer) answer.style.maxHeight = answer.scrollHeight + "px";
    });
  });

  /* ---------------------------------------------------------------------- */
  /* Courses                                                                 */
  /* ---------------------------------------------------------------------- */

  const DEMO_COURSES = [
    {
      title: "Основы Python",
      description: "Переменные, типы данных, условия, циклы и функции на практических примерах.",
      level: "Начальный",
      category: "Программирование"
    },
    {
      title: "Основы HTML и CSS",
      description: "Создай свою первую веб-страницу и научись оформлять её с помощью CSS.",
      level: "Начальный",
      category: "Веб-разработка"
    },
    {
      title: "JavaScript с нуля",
      description: "Переменные, функции, массивы и интерактивность сайтов — шаг за шагом.",
      level: "Начальный",
      category: "Программирование"
    }
  ];

  const GLYPHS = [
    ["python", "Py"],
    ["javascript", "JS"],
    ["html", "</>"],
    ["css", "</>"],
    ["sql", "SQL"],
    ["матем", "∑"],
    ["язык", "文"]
  ];

  function glyphFor(course) {
    const haystack = (course.title + " " + (course.category || "")).toLowerCase();
    const match = GLYPHS.find(([needle]) => haystack.includes(needle));
    return match ? match[1] : "✦";
  }

  const courseList = document.getElementById("course-list");
  const apiStatus = document.getElementById("api-status");

  function escapeHtml(value) {
    return String(value).replace(/[&<>"']/g, (char) => ({
      "&": "&amp;",
      "<": "&lt;",
      ">": "&gt;",
      '"': "&quot;",
      "'": "&#39;"
    })[char]);
  }

  function renderCourses(courses) {
    if (!courseList) return;

    courseList.innerHTML = courses
      .map((course, index) => {
        const title = escapeHtml(course.title);
        const description = escapeHtml(course.description || "");
        const category = escapeHtml((course.category || "Курс").toUpperCase());
        const level = escapeHtml(course.level || "Начальный");
        const glyph = escapeHtml(glyphFor(course));
        const number = String(index + 1).padStart(2, "0");

        return `
          <article class="course-card" data-reveal data-tilt style="--i:${index}">
            <div class="card-shine" aria-hidden="true"></div>
            <div class="course-cover">
              <span class="course-cat">${category}</span>
              <span class="course-index">${number}</span>
              <span class="course-glyph">${glyph}</span>
            </div>
            <div class="course-body">
              <h3>${title}</h3>
              <p>${description}</p>
              <div class="course-meta">
                <span class="level-pill">${level}</span>
                <span class="meta-right">
                  <span class="price">Бесплатно</span>
                  <span class="course-arrow" aria-hidden="true">↗</span>
                </span>
              </div>
            </div>
          </article>`;
      })
      .join("");

    courseList.setAttribute("aria-busy", "false");
    courseList.querySelectorAll(".course-card").forEach((card) => {
      bindCard(card);
      observeReveal(card);
    });
  }

  async function loadCourses() {
    if (!courseList) return;

    const controller = new AbortController();
    const timeout = setTimeout(() => controller.abort(), 6000);

    try {
      const response = await fetch("/api/courses", {
        headers: { Accept: "application/json" },
        signal: controller.signal
      });
      if (!response.ok) throw new Error("API responded with " + response.status);

      const courses = await response.json();
      if (!Array.isArray(courses) || courses.length === 0) {
        renderCourses(DEMO_COURSES);
        if (apiStatus) apiStatus.lastChild.textContent = "Каталог пока пуст — скоро здесь появятся новые курсы.";
        return;
      }

      renderCourses(courses);
      if (apiStatus) {
        apiStatus.lastChild.textContent =
          `Каталог загружен с сервера LearnSphere · курсов: ${courses.length}`;
      }
    } catch {
      renderCourses(DEMO_COURSES);
      if (apiStatus) {
        apiStatus.lastChild.textContent =
          "Сервер недоступен — показан демонстрационный каталог.";
      }
    } finally {
      clearTimeout(timeout);
    }
  }

  /* ---------------------------------------------------------------------- */
  /* Boot                                                                    */
  /* ---------------------------------------------------------------------- */

  function boot() {
    document.querySelectorAll("[data-reveal]").forEach(observeReveal);
    document.querySelectorAll("[data-tilt]").forEach(bindCard);
    document.querySelectorAll("[data-count]").forEach((element) => {
      if (reducedMotion) runCounter(element);
      else counterQueue.push(element);
    });

    onScroll();
    loadCourses();

    // Re-check after webfonts/images settle the layout.
    window.addEventListener("load", () => {
      checkReveal();
      checkCounters();
    });
    window.setTimeout(() => {
      checkReveal();
      checkCounters();
    }, 1200);
  }

  if (document.readyState === "loading") {
    document.addEventListener("DOMContentLoaded", boot);
  } else {
    boot();
  }
})();
