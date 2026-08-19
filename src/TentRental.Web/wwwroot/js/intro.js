(() => {
  const overlay = document.getElementById("intro-overlay");
  const video = document.getElementById("intro-video");
  if (!overlay || !video) return;

    const played = sessionStorage.getItem("malikIntroPlayed");
    if (played) {
      overlay.remove();
      return;
    }
  const bar = overlay.querySelector(".intro-progress span");
  const close = () => {
    sessionStorage.setItem("malikIntroPlayed", "1");
    overlay.classList.add("is-out");
    video.pause();
    setTimeout(() => overlay.remove(), 800);
  };

  overlay.querySelector("[data-skip-intro]")?.addEventListener("click", close);
  video.addEventListener("ended", close);
  video.addEventListener("timeupdate", () => {
    if (!bar || !video.duration) return;
    bar.style.width = `${(video.currentTime / video.duration) * 100}%`;
  });

  const tryPlay = () => video.play().catch(() => {
    video.muted = true;
    video.play().catch(close);
  });

  tryPlay();
})();
