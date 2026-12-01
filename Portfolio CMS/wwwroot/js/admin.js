// Portfolio CMS — small helpers for the dashboard forms.
(function () {
  const token = () => document.querySelector('input[name="__RequestVerificationToken"]')?.value;

  // ── Repeaters: lists of rows (metrics, steps, article blocks…) ──
  // <div class="rep" data-rep> <template>row html using [__i__]</template> rows… <button data-rep-add> </div>
  // data-rep-roles="A|B|C" labels each row (the last role repeats), e.g. where a gallery image shows on the site.
  function reindex(rep) {
    const roles = rep.dataset.repRoles ? rep.dataset.repRoles.split('|') : [];
    rep.querySelectorAll(':scope > .rep-row').forEach((row, i) => {
      row.querySelectorAll('[data-rep-role]').forEach(el => { el.textContent = roles[Math.min(i, roles.length - 1)] ?? ''; });
      row.querySelectorAll('[name]').forEach(el => { el.name = el.name.replace(/\[(\d+|__i__)\]/, `[${i}]`); });
      row.querySelectorAll('[data-rep-num]').forEach(el => { el.textContent = i + 1; });
    });
  }
  document.addEventListener('click', e => {
    const add = e.target.closest('[data-rep-add]');
    if (add) {
      addRow(add.closest('[data-rep]')).querySelector('input,textarea,select')?.focus();
      return;
    }
    const bulk = e.target.closest('[data-rep-bulk]');
    if (bulk) { bulk.closest('[data-rep]').querySelector('[data-rep-bulk-file]').click(); return; }
    const tool = e.target.closest('[data-rep-act]');
    if (tool) {
      const row = tool.closest('.rep-row'), rep = row.parentElement, act = tool.dataset.repAct;
      if (act === 'del') row.remove();
      if (act === 'up' && row.previousElementSibling?.classList.contains('rep-row')) row.parentElement.insertBefore(row, row.previousElementSibling);
      if (act === 'down' && row.nextElementSibling?.classList.contains('rep-row')) row.parentElement.insertBefore(row.nextElementSibling, row);
      reindex(rep);
    }
  });
  // A new row goes after the last row (before the add buttons).
  function addRow(rep) {
    const tpl = rep.querySelector(':scope > template');
    const rows = rep.querySelectorAll(':scope > .rep-row');
    const anchor = rows[rows.length - 1] || tpl;
    anchor.insertAdjacentHTML('afterend', tpl.innerHTML);
    reindex(rep);
    return anchor.nextElementSibling;
  }
  // "Upload many images": uploads the chosen files in name order and adds one row per image.
  document.addEventListener('change', async e => {
    const file = e.target.closest('[data-rep-bulk-file]');
    if (!file || !file.files.length) return;
    const rep = file.closest('[data-rep]'), btn = rep.querySelector('[data-rep-bulk]'), label = btn.textContent;
    const files = [...file.files].sort((a, b) => a.name.localeCompare(b.name, undefined, { numeric: true }));
    btn.disabled = true;
    try {
      for (const [n, f] of files.entries()) {
        btn.textContent = `Uploading ${n + 1} of ${files.length}…`;
        const fd = new FormData(); fd.append('file', f); fd.append('__RequestVerificationToken', token());
        const res = await fetch('/media/upload?json=true', { method: 'POST', body: fd });
        const data = await res.json();
        if (!res.ok) throw new Error(`${f.name}: ${data.error || 'Upload failed'}`);
        const input = addRow(rep).querySelector('.img-field input[type=text]');
        input.value = data.url;
        input.dispatchEvent(new Event('change'));
      }
    } catch (err) { alert(err.message); }
    finally { btn.disabled = false; btn.textContent = label; file.value = ''; }
  });
  document.querySelectorAll('[data-rep]').forEach(reindex);
  document.addEventListener('submit', e => e.target.querySelectorAll('[data-rep]').forEach(reindex), true);

  // ── Colour fields: text box + colour picker stay in sync ──
  document.querySelectorAll('.color').forEach(box => {
    const text = box.querySelector('input[type=text]'), pick = box.querySelector('input[type=color]');
    const valid = v => /^#[0-9a-f]{6}$/i.test(v);
    if (valid(text.value)) pick.value = text.value;
    pick.addEventListener('input', () => { text.value = pick.value; });
    text.addEventListener('input', () => { if (valid(text.value)) pick.value = text.value; });
  });

  // ── Image fields: upload button + preview ──
  const previewSrc = v => (v.startsWith('/uploads/') || v.startsWith('http')) ? v : '';
  function bindImage(box) {
    if (box.dataset.bound) return; box.dataset.bound = '1';
    const input = box.querySelector('input[type=text]'), file = box.querySelector('input[type=file]');
    const btn = box.querySelector('[data-upload]'), img = box.parentElement.querySelector('.img-preview');
    const show = () => { if (!img) return; const s = previewSrc(input.value.trim()); img.src = s; img.classList.toggle('show', !!s); };
    show(); input.addEventListener('change', show);
    btn.addEventListener('click', () => file.click());
    file.addEventListener('change', async () => {
      if (!file.files[0]) return;
      const fd = new FormData(); fd.append('file', file.files[0]); fd.append('__RequestVerificationToken', token());
      btn.disabled = true; btn.textContent = 'Uploading…';
      try {
        const res = await fetch('/media/upload?json=true', { method: 'POST', body: fd });
        const data = await res.json();
        if (!res.ok) throw new Error(data.error || 'Upload failed');
        input.value = data.url; show();
      } catch (err) { alert(err.message); }
      finally { btn.disabled = false; btn.textContent = 'Upload'; file.value = ''; }
    });
  }
  document.querySelectorAll('.img-field').forEach(bindImage);
  new MutationObserver(() => document.querySelectorAll('.img-field').forEach(bindImage)).observe(document.body, { childList: true, subtree: true });

  // ── Confirm popup before deleting (any form with data-confirm) ──
  // Shows a summary of the item (picture, type, name, details, status) taken from the row/card that was clicked.
  const modal = document.querySelector('[data-confirm-modal]');
  const KINDS = { projects: 'Project', services: 'Service', posts: 'Blog post', reviews: 'Review', faq: 'FAQ question',
    tools: 'Tool', experience: 'Experience', social: 'Social link', inbox: 'Message', media: 'Image',
    employees: 'Employee', salary: 'Salary row', leave: 'Leave application', letters: 'Letter', tasks: 'Task' };
  let pendingForm = null, lastFocus = null;
  const $ = s => modal.querySelector(s);

  function openConfirm(form) {
    pendingForm = form; lastFocus = document.activeElement;
    const isDelete = /\/delete/i.test(form.getAttribute('action') || '');
    const ctrl = (form.getAttribute('action') || '').split('/').filter(Boolean)[0]?.toLowerCase() ?? '';
    const kind = form.dataset.kind || KINDS[ctrl] || 'Item';
    const name = form.dataset.name || '';
    const host = form.closest('tr, .card, .media-item');

    $('[data-confirm-title]').textContent = isDelete ? `Delete this ${kind.toLowerCase()}?` : (form.dataset.confirmTitle || 'Are you sure?');
    $('[data-confirm-text]').textContent = isDelete
      ? (form.dataset.confirmText || "It will be removed from the dashboard and your website. This can't be undone.")
      : form.dataset.confirm;
    const ok = $('[data-confirm-ok]');
    ok.disabled = false;
    ok.textContent = form.dataset.confirmOk || (isDelete ? `Delete ${kind.toLowerCase()}` : 'Continue');
    ok.className = 'btn ' + (isDelete || form.dataset.danger !== undefined ? 'btn-danger-solid' : 'btn-accent-solid');
    $('.modal-ico').style.display = isDelete ? '' : 'none';

    // Summary card
    const summary = $('[data-confirm-summary]');
    summary.hidden = !name;
    $('[data-confirm-kind]').textContent = kind;
    $('[data-confirm-name]').textContent = name;
    // Subtitle: the longest description available (card text / quote first, then the list row's sub line).
    const sub = (host?.querySelector('.card-text, .quote, .sub, .card-meta, code')?.textContent || form.dataset.sub || '').trim().replace(/\s+/g, ' ');
    $('[data-confirm-sub]').textContent = sub.length > 220 ? sub.slice(0, 218) + '…' : sub;

    // Big picture on top: photos fill the box; logos, icons and avatars are shown large in the middle.
    const media = $('[data-confirm-media]');
    media.innerHTML = ''; media.removeAttribute('style'); media.classList.remove('icon');
    const pic = host?.querySelector('.thumb, .card-media, .media-item img, .avatar, .tool-logo, .social-ico, .initial, .emp-av');
    if (pic?.matches('.thumb, .card-media')) {
      media.setAttribute('style', pic.getAttribute('style') || '');          // image or colour gradient
      media.style.backgroundSize = 'cover'; media.style.backgroundPosition = 'center';
    } else if (pic?.tagName === 'IMG') {
      media.appendChild(pic.cloneNode(true));
    } else if (pic) {
      media.classList.add('icon');
      media.appendChild(pic.cloneNode(true));
    } else {
      // Edit page: use the image shown in the form, if any.
      const preview = document.querySelector('.img-preview.show');
      if (preview) { const i = document.createElement('img'); i.src = preview.src; i.alt = ''; media.appendChild(i); }
    }
    // Hide the picture area only when there is no picture (a background-only image counts too).
    media.hidden = !media.firstChild && !media.getAttribute('style');
    const st = $('[data-confirm-status]'); st.innerHTML = '';
    const sw = host?.querySelector('[data-pub-toggle] .switch');
    if (sw) {
      const on = sw.classList.contains('on'), pill = document.createElement('span');
      pill.className = `pill ${on ? 'ok' : 'off'}`; pill.textContent = on ? 'Published' : 'Hidden';
      st.appendChild(pill);
    }

    modal.hidden = false;
    $('[data-confirm-cancel]').focus(); // safer default
  }
  function closeConfirm() {
    if (!modal) return;
    modal.hidden = true; pendingForm = null;
    lastFocus?.focus?.();
  }
  if (modal) {
    document.addEventListener('submit', e => {
      const form = e.target;
      if (!form.matches('form[data-confirm]')) return;
      e.preventDefault();
      openConfirm(form);
    });
    $('[data-confirm-cancel]').addEventListener('click', closeConfirm);
    $('[data-confirm-ok]').addEventListener('click', () => {
      const f = pendingForm; if (!f) return;
      const ok = $('[data-confirm-ok]'); ok.disabled = true;
      ok.textContent = /\/delete/i.test(f.getAttribute('action') || '') ? 'Deleting…' : 'Working…';
      f.submit(); // submit() skips the submit event, so the popup doesn't open again
    });
    modal.addEventListener('click', e => { if (e.target === modal) closeConfirm(); });
    document.addEventListener('keydown', e => { if (!modal.hidden && e.key === 'Escape') closeConfirm(); });
  }

  // ── Slug preview from title ──
  const title = document.querySelector('[data-slug-from]'), slug = document.querySelector('[data-slug]');
  if (title && slug) {
    const make = s => s.toLowerCase().replace(/&/g, 'and').replace(/[^a-z0-9]+/g, '-').replace(/^-|-$/g, '');
    let auto = !slug.value || slug.value === make(title.value);
    title.addEventListener('input', () => { if (auto) slug.value = make(title.value); });
    slug.addEventListener('input', () => { auto = false; });
  }

  // ── Copy buttons ──
  document.addEventListener('click', e => {
    const b = e.target.closest('[data-copy]');
    if (!b) return;
    navigator.clipboard.writeText(b.dataset.copy).then(() => { const t = b.textContent; b.textContent = 'Copied'; setTimeout(() => b.textContent = t, 1200); });
  });

  // ── List / Grid view switch (remembered per page) ──
  document.querySelectorAll('[data-views]').forEach(box => {
    const key = 'cms-view-' + box.dataset.views;
    const buttons = document.querySelectorAll('[data-view-set]');
    const set = (view, save) => {
      box.dataset.view = view;
      buttons.forEach(b => b.setAttribute('aria-pressed', String(b.dataset.viewSet === view)));
      if (save) try { localStorage.setItem(key, view); } catch { }
    };
    let saved = null;
    try { saved = localStorage.getItem(key); } catch { }
    set(saved === 'grid' ? 'grid' : 'list', false);
    buttons.forEach(b => b.addEventListener('click', () => set(b.dataset.viewSet, true)));
  });

  // ── Time zone dropdown: keep the "shown as …" hint in step with the choice ──
  document.querySelectorAll('select[data-tz]').forEach(sel => {
    const hint = sel.closest('.f')?.querySelector('.hint');
    sel.addEventListener('change', () => { if (hint) hint.textContent = `— shown as “${sel.value}”`; });
  });

  // ── Toasts: close on ×, or on their own when the timer bar runs out (success 4 s, error 7 s).
  //    Hovering a toast pauses its timer. calendar.js uses the same bar through window.cmsToastTimer. ──
  const closeToast = t => { if (t.classList.contains('hide')) return; t.classList.add('hide'); setTimeout(() => t.remove(), 300); };
  const toastTimer = (t, ms, onEnd = () => closeToast(t)) => {
    const bar = document.createElement('i');
    bar.className = 'toast-bar'; bar.setAttribute('aria-hidden', 'true');
    bar.style.setProperty('--dur', ms + 'ms');
    bar.addEventListener('animationend', onEnd);
    t.appendChild(bar);
  };
  window.cmsToastTimer = toastTimer;
  const bindToast = t => {
    t.querySelector('.toast-close')?.addEventListener('click', () => closeToast(t));
    toastTimer(t, t.classList.contains('err') ? 7000 : 4000);
  };
  document.querySelectorAll('.toast').forEach(bindToast);
  const TOAST_ICON = {
    ok: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="9"/><path d="m8 12 3 3 5-6"/></svg>',
    err: '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="9"/><path d="M12 8v5M12 16h.01"/></svg>',
  };
  function toast(kind, text) {
    const box = document.querySelector('.toasts'); if (!box) return;
    const t = document.createElement('div');
    t.className = `toast ${kind}`; t.setAttribute('role', kind === 'ok' ? 'status' : 'alert');
    t.innerHTML = `${TOAST_ICON[kind]}<span></span><button type="button" class="toast-close" aria-label="Close">×</button>`;
    t.querySelector('span').textContent = text;
    box.appendChild(t); bindToast(t);
  }

  // ── Published / Hidden switch in the lists: saves straight away, no page reload ──
  document.addEventListener('submit', async e => {
    const form = e.target.closest('[data-pub-toggle]');
    if (!form) return;
    e.preventDefault();
    const sw = form.querySelector('.switch');
    if (sw.disabled) return;
    const setState = on => {
      sw.classList.toggle('on', on); sw.setAttribute('aria-checked', on);
      sw.title = on ? 'On the website. Click to hide it.' : 'Hidden. Click to publish it on the website.';
    };
    const was = sw.classList.contains('on');
    setState(!was); sw.disabled = true; // flip at once, undo if saving fails
    try {
      const res = await fetch(form.action, { method: 'POST', body: new FormData(form), headers: { Accept: 'application/json' } });
      if (!res.ok) throw new Error('Could not save. Please try again.');
      const data = await res.json();
      setState(data.published); toast('ok', data.message);
    } catch (err) { setState(was); toast('err', err.message); }
    finally { sw.disabled = false; }
  });

  // ── Live clock on the dashboard (your computer's time, updates every second) ──
  document.querySelectorAll('[data-clock]').forEach(el => {
    const tick = () => {
      const now = new Date();
      el.textContent = now.toLocaleTimeString('en-US', { hour: 'numeric', minute: '2-digit', second: '2-digit' });
      el.dateTime = now.toISOString();
    };
    tick();
    setInterval(tick, 1000);
  });

  // ── Light / dark theme (remembered in this browser) ──
  document.querySelectorAll('[data-theme-toggle]').forEach(b => b.addEventListener('click', () => {
    const next = document.documentElement.dataset.theme === 'light' ? 'dark' : 'light';
    document.documentElement.dataset.theme = next;
    try { localStorage.setItem('cms-theme', next); } catch { }
  }));

  // ── Colour theme (Site settings): recolour the CMS at once, then save it ──
  document.querySelector('[data-palette-form]')?.addEventListener('change', e => {
    if (e.target.name !== 'palette') return;
    document.documentElement.dataset.palette = e.target.value;
    e.currentTarget.submit();
  });

  // ── New colour theme: show the form, and preview the shades the server will make (same maths as Palettes.cs) ──
  const newBtn = document.querySelector('[data-palette-new]');
  const createForm = document.querySelector('[data-palette-create]');
  if (newBtn && createForm) {
    const show = open => {
      createForm.hidden = !open; newBtn.setAttribute('aria-expanded', String(open));
      if (open) createForm.querySelector('input[name=name]').focus();
    };
    newBtn.addEventListener('click', () => show(createForm.hidden));
    createForm.querySelector('[data-palette-cancel]').addEventListener('click', () => { show(false); newBtn.focus(); });

    const rgb = h => [1, 3, 5].map(i => parseInt(h.slice(i, i + 2), 16));
    const hex = c => '#' + c.map(v => Math.round(v).toString(16).padStart(2, '0')).join('').toUpperCase();
    const mix = (a, b, t) => { const x = rgb(a), y = rgb(b); return hex(x.map((v, i) => v + (y[i] - v) * t)); };
    const lum = h => rgb(h).map(c => { c /= 255; return c <= .03928 ? c / 12.92 : ((c + .055) / 1.055) ** 2.4; })
      .reduce((s, c, i) => s + c * [.2126, .7152, .0722][i], 0);
    const contrast = (a, b) => { const x = lum(a), y = lum(b); return (Math.max(x, y) + .05) / (Math.min(x, y) + .05); };
    const shades = h => {
      let dark = h, light = h;
      for (let i = 0; i < 20 && contrast(dark, '#0A0A0A') < 7; i++) dark = mix(dark, '#FFFFFF', .12);
      for (let i = 0; i < 20 && contrast(light, '#FFFFFF') < 5; i++) light = mix(light, '#000000', .12);
      return [dark, mix(h, '#000000', .45), light];
    };
    const color = createForm.querySelector('[data-palette-color]');
    const code = createForm.querySelector('[data-palette-hex]');
    const sw = createForm.querySelectorAll('[data-palette-preview] i');
    const paint = () => {
      const v = color.value.toUpperCase(); code.textContent = v;
      shades(v).forEach((c, i) => { sw[i].style.background = c; });
    };
    color.addEventListener('input', paint); paint();
  }

  // ── Command palette: Ctrl+K (or ⌘K, or the search box) to jump to any page or action ──
  const cmdk = document.querySelector('[data-cmdk]');
  if (cmdk) {
    const input = cmdk.querySelector('[data-cmdk-input]');
    const list = cmdk.querySelector('[data-cmdk-list]');
    const pages = [...document.querySelectorAll('.nav a')].map(a => ({
      group: 'Pages', label: a.textContent.trim().replace(/\s+\d+$/, ''), href: a.getAttribute('href'),
      icon: a.querySelector('svg')?.outerHTML ?? '', external: a.target === '_blank'
    }));
    const plus = '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round"><path d="M12 5v14M5 12h14"/></svg>';
    const actions = [...cmdk.querySelector('[data-cmdk-actions]').content.querySelectorAll('a')].map(a => ({
      group: 'Actions', label: a.textContent.trim(), href: a.getAttribute('href'), icon: plus, external: a.hasAttribute('data-external')
    }));
    const all = [...pages, ...actions];
    let shown = [], sel = 0;
    // Content matches (projects, posts, services, inbox…) from /search, for the text typed now.
    let content = [], contentFor = '', loading = false, timer = 0;
    const doc = '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round"><path d="M14 3H6v18h12V7z"/><path d="M14 3v4h4M9 13h6M9 17h4"/></svg>';
    const esc = s => String(s ?? '').replace(/[&<>"]/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' }[c]));
    const render = () => {
      const raw = input.value.trim(), q = raw.toLowerCase();
      shown = all.filter(i => !q || i.label.toLowerCase().includes(q));
      if (q && contentFor === raw) shown = [...shown, ...content];
      sel = Math.min(sel, Math.max(shown.length - 1, 0));
      if (!shown.length) {
        list.innerHTML = `<div class="cmdk-empty">${loading ? 'Searching…' : 'Nothing found'}</div>`;
        return;
      }
      let html = '', group = '';
      shown.forEach((i, n) => {
        if (i.group !== group) { group = i.group; html += `<div class="cmdk-group">${esc(group)}</div>`; }
        const sub = i.sub ? `<small class="cmdk-sub">${esc(i.sub)}</small>` : '';
        const hidden = i.hidden ? '<span class="pill off cmdk-pill">Hidden</span>' : '';
        html += `<a class="cmdk-item${n === sel ? ' sel' : ''}" data-n="${n}" href="${esc(i.href)}"${i.external ? ' target="_blank" rel="noopener"' : ''}>${i.icon}<span>${esc(i.label)}${sub}</span>${hidden}</a>`;
      });
      if (loading) html += '<div class="cmdk-empty">Searching…</div>';
      list.innerHTML = html;
      list.querySelector('.sel')?.scrollIntoView({ block: 'nearest' });
    };
    const searchContent = () => {
      clearTimeout(timer);
      const raw = input.value.trim();
      if (raw.length < 2) { content = []; contentFor = ''; loading = false; return; }
      loading = true;
      timer = setTimeout(async () => {
        try {
          const res = await fetch('/search?q=' + encodeURIComponent(raw), { headers: { Accept: 'application/json' } });
          if (!res.ok) throw new Error();
          const hits = await res.json();
          if (input.value.trim() !== raw) return; // typed more since — a newer search is on its way
          content = hits.map(h => ({ group: h.group, label: h.label, sub: h.sub, href: h.href, icon: doc, hidden: !h.published }));
          contentFor = raw;
        } catch { content = []; contentFor = raw; }
        loading = false; render();
      }, 180);
    };
    const open = () => { cmdk.classList.add('open'); input.value = ''; sel = 0; content = []; contentFor = ''; loading = false; render(); setTimeout(() => input.focus(), 0); };
    const close = () => cmdk.classList.remove('open');
    const go = () => { const i = shown[sel]; if (!i) return; close(); i.external ? window.open(i.href, '_blank', 'noopener') : (location.href = i.href); };
    document.querySelectorAll('[data-cmdk-open]').forEach(b => b.addEventListener('click', open));
    document.addEventListener('keydown', e => {
      if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === 'k') { e.preventDefault(); cmdk.classList.contains('open') ? close() : open(); }
      else if (cmdk.classList.contains('open')) {
        if (e.key === 'Escape') close();
        else if (e.key === 'ArrowDown' && shown.length) { e.preventDefault(); sel = (sel + 1) % shown.length; render(); }
        else if (e.key === 'ArrowUp' && shown.length) { e.preventDefault(); sel = (sel - 1 + shown.length) % shown.length; render(); }
        else if (e.key === 'Enter') { e.preventDefault(); go(); }
      }
    });
    input.addEventListener('input', () => { sel = 0; searchContent(); render(); });
    list.addEventListener('mousemove', e => { const a = e.target.closest('.cmdk-item'); if (a && +a.dataset.n !== sel) { sel = +a.dataset.n; list.querySelectorAll('.cmdk-item').forEach(x => x.classList.toggle('sel', +x.dataset.n === sel)); } });
    cmdk.addEventListener('click', e => { if (e.target === cmdk) close(); });
  }

  // ── Search result opened a list (e.g. /projects?find=5): scroll to that item and highlight it ──
  (function findItem() {
    const url = new URL(location.href), id = url.searchParams.get('find');
    if (!id || !/^\d+$/.test(id)) return;
    url.searchParams.delete('find');
    history.replaceState(null, '', url.pathname + url.search + url.hash); // a reload won't flash it again
    const end = `/edit/${id}`;
    // List and grid views both exist; use the one that is showing.
    const hosts = [...document.querySelectorAll('.views a[href]')]
      .filter(a => a.getAttribute('href').toLowerCase().endsWith(end) && a.offsetParent)
      .map(a => a.closest('tr, .card')).filter(Boolean);
    const el = hosts[0];
    if (!el) return;
    el.classList.add('found');
    requestAnimationFrame(() => el.scrollIntoView({ block: 'center', behavior: 'smooth' }));
    setTimeout(() => el.classList.remove('found'), 3500);
  })();

  // ── Mobile menu (closes when you tap outside it) ──
  document.addEventListener('click', e => {
    const side = document.querySelector('.side');
    if (side?.classList.contains('open') && !side.contains(e.target) && !e.target.closest('[data-menu]')) side.classList.remove('open');
  });
  document.querySelector('[data-menu]')?.addEventListener('click', () => document.querySelector('.side').classList.toggle('open'));
})();
