/* Cart, checkout, order placed and tracking pages.
   DEMO: placing an order only saves it in this browser. No payment is taken and nothing is sent.
   Back end: replace placeOrder() with a POST, then send the customer to the payment gateway. */
(() => {
  const { cart, orders, taka, esc, cfg } = Shop, $ = id => document.getElementById(id);
  const row = (a, b, cls = '') => `<div class="${cls}"><dt>${a}</dt><dd class="num">${b}</dd></div>`;
  const phoneOf = v => v.replace(/[^\d]/g, '').replace(/^880/, '0');

  // ---------- cart ----------
  if ($('lines')) {
    const pic = i => i.img ? `<img src="${esc(i.img)}" alt="">` : `<div style="height:100%;background:linear-gradient(${(i.hexes?.length > 1 ? i.hexes : [i.hexes?.[0] || '#e6dccb', i.hexes?.[0] || '#c9a27c']).filter(h => /^#[0-9a-f]{6}$/i.test(h)).join(',')})"></div>`;
    const draw = () => {
      const items = cart.items(); $('empty').hidden = !!items.length; $('full').hidden = !items.length;
      $('lines').innerHTML = items.map(i => `<article class="line" data-key="${esc(i.key)}">
        <div class="ph">${pic(i)}</div>
        <div class="line-info">
          <h2 class="h5"><a href="${esc(i.url)}">${esc(i.name)}</a></h2>
          <p class="muted">${esc(i.size)}${i.shape && i.shape !== 'Round' ? ', ' + esc(i.shape.toLowerCase()) : ''}</p>
          ${i.type === 'custom' ? `<p class="small">${[i.file && 'Design: ' + esc(i.file), i.colors.length && esc(i.colors.join(', ')), i.notes && '“' + esc(i.notes.slice(0, 90)) + (i.notes.length > 90 ? '…' : '') + '”'].filter(Boolean).join('<br>')}</p>` : ''}
          <div class="line-act">${i.type === 'ready' ? `<div class="qty"><button type="button" data-d="-1" aria-label="One fewer ${esc(i.name)}" ${i.qty <= 1 ? 'disabled' : ''}>−</button><span class="num">${i.qty}</span><button type="button" data-d="1" aria-label="One more ${esc(i.name)}" ${i.qty >= i.max ? 'disabled' : ''}>+</button></div>` : ''}<button type="button" class="text-btn" data-x aria-label="Remove ${esc(i.name)}, ${esc(i.size)}">Remove</button></div>
        </div>
        <p class="line-price num">${taka(i.price * i.qty)}</p></article>`).join('');
      const t = cart.totals();
      $('sums').innerHTML = (t.ready ? row('Ready rugs', taka(t.ready)) : '') + (t.custom ? row('Custom rugs', taka(t.custom)) : '') + row('Total before delivery', taka(t.total), 'total');
      $('note').textContent = t.custom ? `You pay ${cfg.advance}% of the custom rug now (${taka(t.advance)}) and ${taka(t.later)} before delivery. Delivery is added at checkout.` : 'Delivery is added at checkout.';
    };
    $('lines').addEventListener('click', e => {
      const b = e.target.closest('button'); if (!b) return;
      const key = b.closest('.line').dataset.key, d = b.dataset.d;
      if (d) cart.setQty(key, cart.items().find(i => i.key === key).qty + +d); else cart.remove(key);
      draw();
      const again = d && document.querySelector(`[data-key="${CSS.escape(key)}"] [data-d="${d}"]`); if (again && !again.disabled) again.focus();
    });
    draw();
  }

  // ---------- checkout ----------
  const form = $('checkout');
  if (form) {
    const items = cart.items();
    if (!items.length) { location.replace(cfg.root + 'cart'); return; }
    const custom = items.some(i => i.type === 'custom');
    if (custom) { form.pay.value = 'online'; form.querySelector('[value=cod]').disabled = true; $('cod-note').textContent = 'Not available with a custom rug, which needs an advance'; }
    $('items').innerHTML = items.map(i => row(`${esc(i.name)}, ${esc(i.size)}${i.qty > 1 ? ' × ' + i.qty : ''}`, taka(i.price * i.qty))).join('');
    const draw = () => {
      const t = cart.totals(form.zone.value), cod = form.pay.value === 'cod';
      $('sums').innerHTML = row(t.large ? 'Delivery, large rug' : 'Delivery', taka(t.delivery)) + row('Total', taka(t.total), 'total') +
        (custom ? row('Pay now', taka(t.now)) + row('Before delivery', taka(t.later)) : '');
      $('place').textContent = cod ? 'Place order' : `Place order, pay ${taka(t.now)}`;
    };
    form.addEventListener('change', draw); draw();
    const rules = { name: v => v.trim().length > 1, phone: v => /^01[3-9]\d{8}$/.test(phoneOf(v)), email: v => !v.trim() || /^\S+@\S+\.\S+$/.test(v.trim()), address: v => v.trim().length > 9 };
    const check = n => { const ok = rules[n](form[n].value); $(n + '-e').hidden = ok; form[n].setAttribute('aria-invalid', !ok); return ok; };
    Object.keys(rules).forEach(n => form[n].addEventListener('input', () => { if (form[n].getAttribute('aria-invalid') === 'true') check(n); }));
    form.addEventListener('submit', e => {
      e.preventDefault();
      const bad = Object.keys(rules).filter(n => !check(n)); if (bad.length) return form[bad[0]].focus();
      placeOrder();
    });
    function placeOrder() {
      const t = cart.totals(form.zone.value), cod = form.pay.value === 'cod';
      const order = { no: 'RUG-' + String(Math.floor(Math.random() * 900000) + 100000), phone: phoneOf(form.phone.value), name: form.name.value.trim(), date: new Date().toISOString(), cod, custom, total: t.total, now: cod ? 0 : t.now, later: cod ? t.total : t.later, items: items.map(({ name, size, qty }) => ({ name, size, qty })) };
      if (!orders.add(order)) return Shop.toast('This browser blocks storage, so the order could not be saved');
      cart.clear(); location.href = cfg.root + 'order-placed';
    }
  }

  // ---------- order placed ----------
  if ($('placed')) {
    const o = orders.all()[0]; $('placed').hidden = !o; $('none').hidden = !!o;
    if (o) {
      $('placed-text').textContent = o.custom ? `We will check your design, ${o.name}, and send a preview for you to approve.` : `We will call you to confirm, ${o.name}, then pack it.`;
      $('placed-list').innerHTML = row('Order number', esc(o.no)) + o.items.map(i => row(esc(i.name), esc(i.size) + (i.qty > 1 ? ' × ' + i.qty : ''))).join('') + row('Total', taka(o.total)) + (o.now ? row('To pay now', taka(o.now)) : '') + (o.later ? row(o.cod ? 'To pay on delivery' : 'Before delivery', taka(o.later)) : '');
      $('placed-track').href += '?no=' + encodeURIComponent(o.no);
    }
  }

  // ---------- tracking ----------
  if ($('track')) $('track').addEventListener('submit', e => {
    e.preventDefault();
    const no = $('no').value.trim().toUpperCase(), phone = phoneOf($('phone').value), err = t => { $('track-err').textContent = t; $('track-err').hidden = !t; };
    $('result').innerHTML = '';
    if (!no || !phone) return err('Enter both the order number and the mobile number.');
    const o = orders.all().find(x => x.no === no && x.phone === phone);
    if (!o) return err('We could not find an order with that number and phone. Check both, or message us.');
    err('');
    const steps = o.custom ? ['Order received', 'Design checked', 'Preview sent to you', 'You approved the design', 'Making your rug', 'Finished, balance due', 'With the courier', 'Delivered'] : ['Order received', 'Confirmed', 'Packed and with the courier', 'Delivered'];
    $('result').innerHTML = `<h2 class="h4">${esc(o.no)}</h2><p class="muted" style="margin:6px 0 28px">${new Date(o.date).toLocaleDateString('en-GB', { day: 'numeric', month: 'long', year: 'numeric' })}, ${taka(o.total)}</p><ol class="steps">${steps.map((s, i) => `<li class="${i ? '' : 'done'}">${s}</li>`).join('')}</ol>`;
  });
})();
