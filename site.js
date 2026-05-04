'use strict';

// ── Staggered card reveal ──────────────────────────────────────────────────
document.addEventListener('DOMContentLoaded', () => {
  const cards = document.querySelectorAll('.movie-card');
  if (cards.length) {
    const observer = new IntersectionObserver((entries) => {
      entries.forEach(entry => {
        if (entry.isIntersecting) {
          entry.target.style.opacity = '1';
          observer.unobserve(entry.target);
        }
      });
    }, { threshold: 0.08 });

    cards.forEach(card => observer.observe(card));
  }

  // ── Trailer modal ────────────────────────────────────────────────────────
  const modal       = document.getElementById('trailerModal');
  const iframe      = document.getElementById('trailerIframe');
  const titleEl     = document.getElementById('trailerModalTitle');
  const closeBtn    = document.getElementById('trailerModalClose');
  const backdrop    = modal?.querySelector('.trailer-modal-backdrop');

  if (!modal || !iframe) return;

  /**
   * Convert any YouTube URL to an embed URL.
   * Handles:
   *   https://www.youtube.com/watch?v=XXXXX
   *   https://youtu.be/XXXXX
   *   https://www.youtube.com/embed/XXXXX  (already embed)
   */
  function toEmbedUrl(url) {
    if (!url) return '';

    // Already an embed URL
    if (url.includes('/embed/')) return url;

    // youtu.be short link
    const shortMatch = url.match(/youtu\.be\/([A-Za-z0-9_-]{11})/);
    if (shortMatch) return `https://www.youtube.com/embed/${shortMatch[1]}?autoplay=1&rel=0`;

    // Standard watch URL
    const watchMatch = url.match(/[?&]v=([A-Za-z0-9_-]{11})/);
    if (watchMatch) return `https://www.youtube.com/embed/${watchMatch[1]}?autoplay=1&rel=0`;

    return url; // fallback: return as-is
  }

  function openModal(trailerUrl, movieTitle) {
    iframe.src    = toEmbedUrl(trailerUrl);
    titleEl.textContent = movieTitle || 'Трейлер';
    modal.removeAttribute('hidden');
    document.body.style.overflow = 'hidden'; // prevent background scroll
    closeBtn.focus();
  }

  function closeModal() {
    modal.setAttribute('hidden', '');
    iframe.src = '';                          // stop video playback
    document.body.style.overflow = '';
  }

  // Open on trailer button click
  document.querySelectorAll('.trailer-btn').forEach(btn => {
    btn.addEventListener('click', () => {
      openModal(btn.dataset.trailer, btn.dataset.title);
    });
  });

  // Close on X button
  closeBtn.addEventListener('click', closeModal);

  // Close on backdrop click
  backdrop.addEventListener('click', closeModal);

  // Close on Escape key
  document.addEventListener('keydown', e => {
    if (e.key === 'Escape' && !modal.hasAttribute('hidden')) closeModal();
  });
});
