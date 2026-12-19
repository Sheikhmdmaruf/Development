/* Custom rug page: live price, size rules, upload check and the shape preview.
   The same price rule is in CustomRugOptions.PriceFor (C#). Use that one at checkout. */
(() => {
  const { cfg, cart, taka, price, toast } = Shop;
  const $ = id => document.getElementById(id), form = $('custom');
  const fields = ['wf', 'wi', 'lf', 'li'].map($);
  const FREE = '58% 42% 46% 54% / 46% 58% 42% 54%';
  let file = null, thumb = '';

  const shape = () => form.querySelector('[name=shape]:checked').value;
  const colors = () => [...form.querySelectorAll('[name=color]:checked')];
  const num = el => { const v = el.value.trim(); return v === '' ? 0 : /^\d+(\.\d+)?$/.test(v) ? +v : NaN; };
  const label = ft => { const t = Math.round(ft * 120) / 10, f = Math.floor(t / 12), i = Math.round((t - f * 12) * 10) / 10; return [f ? f + ' ft' : '', i ? i + ' in' : ''].filter(Boolean).join(' ') || '0 ft'; };
  const trim = n => String(Math.round(n * 100) / 100);

  function measure() {
    const round = shape() === 'Round';
    const [wf, wi, lf, li] = fields.map(num);
    const w = wf + wi / 12, l = round ? w : lf + li / 12;
    let error = '', tooBig = false, bad = [];
    if ([wf, wi, ...(round ? [] : [lf, li])].some(Number.isNaN)) { error = 'Use numbers only for the size.'; bad = fields.filter(f => Number.isNaN(num(f))); }
    else if (wi >= 12 || (!round && li >= 12)) { error = 'Inches must be below 12. Add a foot instead.'; bad = [fields[1], fields[3]].filter(f => num(f) >= 12); }
    else if (w < cfg.minSide || l < cfg.minSide) { error = `Each side must be at least ${label(cfg.minSide)}.`; bad = [...(w < cfg.minSide ? fields.slice(0, 2) : []), ...(l < cfg.minSide ? fields.slice(2) : [])]; }
    else if (Math.min(w, l) > Math.min(cfg.maxW, cfg.maxL) || Math.max(w, l) > Math.max(cfg.maxW, cfg.maxL)) { tooBig = true; error = `Our frame makes rugs up to ${trim(cfg.maxW)} × ${trim(cfg.maxL)} ft. Contact us about a larger one.`; }
    return { w, l, round, error, tooBig, bad };
  }

  function sync() {
    const m = measure();
    $('len').hidden = m.round; $('w-label').textContent = m.round ? 'Diameter' : 'Width';
    fields[0].setAttribute('aria-label', (m.round ? 'Diameter' : 'Width') + ', feet'); fields[1].setAttribute('aria-label', (m.round ? 'Diameter' : 'Width') + ', inches');
    fields.forEach(f => f.setAttribute('aria-invalid', m.bad.includes(f)));
    $('q-err').hidden = !m.error; $('q-err').textContent = m.error;
    $('q-contact').hidden = !m.tooBig; $('q-lines').hidden = !!m.error; $('add').disabled = !!m.error;
    if (m.error) { $('q-price').textContent = '—'; return; }
    const area = m.w * m.l, p = price(m.w, m.l), adv = Math.round(p * cfg.advance / 100);
    $('q-price').textContent = taka(p);
    $('q-area').textContent = area < cfg.minArea ? `${trim(area)} sq ft, charged as ${trim(cfg.minArea)}` : `${trim(area)} sq ft × ${taka(cfg.rate)}`;
    $('q-adv').textContent = taka(adv); $('q-bal').textContent = taka(p - adv);
    // preview: largest side takes 66% of the stage
    const big = Math.max(m.w, m.l), st = document.querySelector('.stage').getBoundingClientRect(), k = Math.min(st.width, st.height) * .66 / big;
    $('mat').style.width = m.w * k + 'px'; $('mat').style.height = m.l * k + 'px';
    $('mat-in').style.borderRadius = { Rectangle: '5px', Round: '50%', Oval: '50%', 'Free form': FREE }[shape()];
    $('dim-w').textContent = label(m.w); $('dim-l').textContent = m.round ? '' : label(m.l);
  }

  // without an image, draw soft bands in the chosen wool colours
  function bands() {
    const c = colors().map(x => x.dataset.hex); if (!c.length) c.push('#e6dccb', '#c9a27c', '#8a9a7b', '#35504f');
    const n = c.length, step = 100 / n;
    return `<svg viewBox="0 0 100 100" preserveAspectRatio="none">${c.map((h, i) => i ? `<path fill="${h}" d="M0 ${i * step} C25 ${i * step - 13} 45 ${i * step + 13} 65 ${i * step} S90 ${i * step - 9} 100 ${i * step + 4} V100 H0Z"/>` : `<rect width="100" height="100" fill="${h}"/>`).join('')}</svg>`;
  }
  function paint() {
    if (thumb) { const i = new Image(); i.src = thumb; i.alt = ''; $('mat-in').replaceChildren(i); } else $('mat-in').innerHTML = bands();
    const n = colors().length; $('picked').textContent = n ? colors().map(x => x.value).join(', ') : '(optional)';
  }

  // upload: checked here for a quick answer; the server must check type and size again
  const fileErr = t => { $('file-err').textContent = t; $('file-err').hidden = !t; };
  function clearFile() { file = null; thumb = ''; $('file').value = ''; $('file-row').hidden = true; paint(); }
  async function take(f) {
    fileErr('');
    if (!f) return;
    if (!/\.(jpe?g|png|pdf)$/i.test(f.name)) { clearFile(); return fileErr(`“${f.name}” is not a JPG, PNG or PDF.`); }
    if (f.size > cfg.maxMb * 1048576) { clearFile(); return fileErr(`This file is ${(f.size / 1048576).toFixed(1)} MB. The limit is ${cfg.maxMb} MB.`); }
    let t = '';
    if (!/\.pdf$/i.test(f.name)) {
      try {
        const b = await createImageBitmap(f), k = Math.min(1, 640 / Math.max(b.width, b.height)), cv = document.createElement('canvas');
        cv.width = Math.max(1, b.width * k); cv.height = Math.max(1, b.height * k);
        const g = cv.getContext('2d'); g.fillStyle = '#fff'; g.fillRect(0, 0, cv.width, cv.height); g.drawImage(b, 0, 0, cv.width, cv.height);
        t = cv.toDataURL('image/jpeg', .8);
      } catch { clearFile(); return fileErr('We could not open this image. Try saving it again as a JPG or PNG.'); }
    }
    file = f; thumb = t; $('file-name').textContent = f.name; $('file-row').hidden = false; $('notes-err').hidden = true;
    $('preview-note').textContent = t ? 'Your image on the rug shape. We redraw it for wool and send you a preview.' : 'PDF added. We will open it and send you a preview.';
    paint();
  }
  $('file').addEventListener('change', e => take(e.target.files[0]));
  $('file-x').addEventListener('click', () => { clearFile(); $('file').focus(); });
  const drop = $('drop');
  ['dragenter', 'dragover'].forEach(n => drop.addEventListener(n, () => drop.classList.add('over')));
  ['dragleave', 'drop'].forEach(n => drop.addEventListener(n, () => drop.classList.remove('over')));

  form.addEventListener('input', e => { if (fields.includes(e.target) || e.target.name === 'shape') sync(); if (e.target.name === 'color') paint(); });
  addEventListener('resize', sync);

  form.addEventListener('submit', e => {
    e.preventDefault();
    const m = measure(), notes = $('notes').value.trim();
    if (m.error) return fields[0].focus();
    const none = !file && !notes;
    $('notes-err').hidden = !none; $('notes-err').textContent = 'Add a design file or describe your idea, so we know what to make.';
    if (none) return $('notes').focus();
    const ticked = $('own').checked && $('policy').checked; $('tick-err').hidden = ticked;
    if (!ticked) return ($('own').checked ? $('policy') : $('own')).focus();
    const ok = cart.add({
      key: 'custom-' + Date.now(), type: 'custom', name: 'Custom rug', shape: shape(),
      size: m.round ? `${label(m.w)} round` : `${label(m.w)} × ${label(m.l)}`, widthFt: m.w, lengthFt: m.l, sqft: m.w * m.l,
      price: price(m.w, m.l), qty: 1, max: 1, img: thumb, hexes: colors().map(x => x.dataset.hex),
      colors: colors().map(x => x.value), notes, file: file?.name || '', url: location.pathname
    });
    toast(ok ? 'Custom rug added' : 'Your browser storage is full. Remove an item from the cart first.');
  });

  paint(); sync();
})();
