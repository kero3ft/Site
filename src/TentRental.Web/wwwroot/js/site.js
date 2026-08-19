document.querySelectorAll("[data-nav-toggle]").forEach((btn) => {
  btn.addEventListener("click", () => {
    document.querySelector("[data-nav]")?.classList.toggle("open");
  });
});
