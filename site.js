'use strict';

// Staggered reveal of cards as they enter viewport
document.addEventListener('DOMContentLoaded', () => {
  const cards = document.querySelectorAll('.movie-card');
  if (!cards.length) return;

  const observer = new IntersectionObserver((entries) => {
    entries.forEach(entry => {
      if (entry.isIntersecting) {
        entry.target.style.opacity = '1';
        observer.unobserve(entry.target);
      }
    });
  }, { threshold: 0.08 });

  cards.forEach(card => observer.observe(card));
});
