async function loadCourses() {
  const list = document.querySelector("#course-list");
  const status = document.querySelector("#api-status");
  try {
    const response = await fetch("/api/courses");
    if (!response.ok) throw new Error("API unavailable");
    const courses = await response.json();
    if (courses.length === 0) {
      status.textContent = "Скоро здесь появятся первые курсы LearnSphere.";
      return;
    }
    list.innerHTML = courses.map(course => `
      <article class="course-card">
        <span class="course-label">${escapeHtml(course.category.toUpperCase())}</span>
        <h3>${escapeHtml(course.title)}</h3>
        <p>${escapeHtml(course.description)}</p>
        <div class="course-meta"><span>${escapeHtml(course.level)}</span><span>Бесплатно</span></div>
      </article>`).join("");
    status.textContent = "Каталог загружен с сервера LearnSphere.";
  } catch {
    status.textContent = "Не удалось связаться с сервером. Обновите страницу позже.";
  }
}
function escapeHtml(value) {
  return String(value).replace(/[&<>"']/g, char => ({
    "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;"
  })[char]);
}
loadCourses();
