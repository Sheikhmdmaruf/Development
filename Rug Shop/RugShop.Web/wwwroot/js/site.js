/* Shared behaviour: menu, tabs, scroll effects, footer wordmark. No libraries. */
(() => {
  const $ = (s, r = document) => r.querySelector(s), $$ = (s, r = document) => [...r.querySelectorAll(s)];
  const still = matchMedia('(prefers-reduced-motion: reduce)').matches;

  // menu
  const nav = $('.nav'), menu = $('.menu-btn');
  const setMenu = open => { nav.classList.toggle('open', open); menu.setAttribute('aria-expanded', open); menu.textContent = open ? 'Close' : 'Menu'; };
  menu.addEventListener('click', () => setMenu(!nav.classList.contains('open')));
  addEventListener('keydown', e => { if (e.key === 'Escape' && nav.classList.contains('open')) { setMenu(false); menu.focus(); } });
  document.addEventListener('click', e => { if (!nav.contains(e.target)) setMenu(false); });

  // tabs, with optional autoplay that stops as soon as the visitor picks one
  $$('[data-tabs]').forEach((box, n) => {
    const tabs = $$('[role=tab]', box), panels = $$('[role=tabpanel]', box), imgs = $$('.ph img', box);
    const show = i => {
      tabs.forEach((t, k) => { t.setAttribute('aria-selected', k === i); t.tabIndex = k === i ? 0 : -1; });
      panels.forEach((p, k) => p.classList.toggle('on', k === i));
      imgs.forEach((p, k) => p.classList.toggle('on', k === i));
      box.dataset.i = i;
    };
    tabs.forEach((t, i) => {
      t.id = `tab-${n}-${i}`; panels[i].id = `panel-${n}-${i}`;
      t.setAttribute('aria-controls', panels[i].id); panels[i].setAttribute('aria-labelledby', t.id);
      t.addEventListener('click', () => { stop(); show(i); });
      t.addEventListener('keydown', e => {
        const d = { ArrowRight: 1, ArrowLeft: -1 }[e.key]; if (!d) return;
        const k = (i + d + tabs.length) % tabs.length; stop(); show(k); tabs[k].focus();
      });
    });
    const stop = () => box.classList.remove('playing');
    show(0);
    if ('auto' in box.dataset && !still) {
      new IntersectionObserver((es, o) => { if (es[0].isIntersecting) { box.classList.add('playing'); o.disconnect(); } }, { threshold: .4 }).observe(box);
      box.addEventListener('animationend', e => { if (e.animationName === 'fill') show((+box.dataset.i + 1) % tabs.length); });
    }
  });

  // blocks rise in, lead text sharpens word by word
  const seen = new IntersectionObserver(es => es.forEach(e => { if (e.isIntersecting) { e.target.classList.add('on'); seen.unobserve(e.target); } }), { rootMargin: '0px 0px -6% 0px' });
  $$('.rise').forEach(el => seen.observe(el));
  const words = $$('.words');
  words.forEach(p => { p.innerHTML = p.textContent.trim().split(/\s+/).map(w => `<span>${w.replace(/&/g, '&amp;').replace(/</g, '&lt;')}</span>`).join(' '); });

  // sketch-to-floor: cards stack while the section is pinned
  const story = $('[data-story]');
  const cards = story ? $$('.deck img', story) : [], moments = story ? $$('.moment', story) : [], ticks = story ? $$('.ticks i', story) : [];
  const narrow = matchMedia('(max-width: 809px)'); // phones: cards fade in so they never cover the text
  let current = -1;
  function frame() {
    const vh = innerHeight;
    words.forEach(p => {
      const r = p.getBoundingClientRect(), s = [...p.children], k = (vh * .92 - r.top) / (vh * .38 + r.height);
      s.forEach((w, i) => { if (k > i / s.length) w.classList.add('on'); });
    });
    if (story) {
      const r = story.getBoundingClientRect(), p = Math.max(0, Math.min(1, -r.top / (r.height - vh))) * (cards.length - 1);
      if (r.top < vh && r.bottom > 0) cards.forEach((c, i) => {
        const raw = p - i, ahead = Math.max(0, Math.min(1, -raw)), ease = ahead * ahead * (3 - 2 * ahead), behind = Math.max(0, raw);
        if (narrow.matches) c.style.opacity = 1 - ease; else c.style.opacity = '';
        c.style.transform = raw < 0 ? (narrow.matches ? `translateY(${ease * 40}px)` : `translateY(${ease * 135}%)`) : `translateY(${-behind * 4.5}%) scale(${1 - behind * .05})`;
      });
      const now = Math.round(p);
      if (now !== current) { current = now; moments.forEach((m, i) => m.classList.toggle('on', i === now)); ticks.forEach((m, i) => m.classList.toggle('on', i === now)); }
    }
    if (document.body.classList.contains('over-photo')) nav.classList.toggle('solid', scrollY > vh * .85);
  }
  let queued = false;
  addEventListener('scroll', () => { if (!queued) { queued = true; requestAnimationFrame(() => { queued = false; frame(); }); } }, { passive: true });

  // menu hides on the way down and returns on the way up
  let lastY = scrollY;
  addEventListener('scroll', () => {
    const y = Math.max(0, Math.min(scrollY, document.documentElement.scrollHeight - innerHeight)), d = y - lastY;
    if (y < 80) nav.classList.remove('away');
    else if (Math.abs(d) < 6) return;
    else nav.classList.toggle('away', d > 0 && !nav.classList.contains('open') && !nav.querySelector(':focus-visible'));
    lastY = y;
  }, { passive: true });
  nav.addEventListener('focusin', () => nav.classList.remove('away'));

  // footer name fills the full width, edge to edge; the slide-under effect is used only if the footer fits the screen
  const mark = $('.wordmark'), foot = $('.foot'), pen = document.createElement('canvas').getContext('2d');
  const fit = () => {
    const room = foot.clientWidth - parseFloat(getComputedStyle(foot).paddingLeft) * 2, name = mark.textContent;
    pen.font = '300 100px Inter';
    const a = pen.measureText(name[0]), z = pen.measureText(name.at(-1));
    const left = -a.actualBoundingBoxLeft, right = z.width - z.actualBoundingBoxRight - 5; // 5 = letter spacing
    mark.style.fontSize = '100px';
    mark.style.marginLeft = -left / 100 + 'em';
    mark.style.paddingBottom = Math.max(0, pen.measureText(name).actualBoundingBoxDescent - 3) / 100 + 'em';
    mark.style.fontSize = 100 * room / (mark.offsetWidth - left - right) + 'px';
    foot.classList.toggle('reveal', foot.offsetHeight <= innerHeight);
  };
  addEventListener('resize', () => { fit(); frame(); });
  document.fonts?.ready.then(fit);
  fit(); frame();
})();
