/* Cart for the front end. Items and demo orders are kept in this browser only (localStorage).
   When the back end is ready, post the cart to the server and recalculate every price there. */
(() => {
  const cfg = JSON.parse(document.getElementById('shop-config').textContent);
  const read = k => { try { return JSON.parse(localStorage.getItem(k)) || []; } catch { return []; } };
  const write = (k, v) => { try { localStorage.setItem(k, JSON.stringify(v)); return true; } catch { return false; } };
  const KEY = 'rug-cart', ORDERS = 'rug-orders';

  const taka = n => '৳' + Math.round(n).toLocaleString('en-US');
  const esc = s => String(s ?? '').replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
  const price = (w, l) => Math.round(Math.max(w * l, cfg.minArea) * cfg.rate);

  const cart = {
    items: () => read(KEY),
    save(items) { const ok = write(KEY, items); badge(); return ok; },
    add(item) {
      const items = cart.items(), same = items.find(i => i.key === item.key);
      if (same) same.qty = Math.min(same.qty + item.qty, same.max); else items.push(item);
      return cart.save(items);
    },
    setQty(key, qty) { cart.save(cart.items().map(i => i.key === key ? { ...i, qty: Math.max(1, Math.min(qty, i.max || 1)) } : i)); },
    remove(key) { cart.save(cart.items().filter(i => i.key !== key)); },
    clear() { cart.save([]); },
    totals(zone) {
      const t = { ready: 0, custom: 0, large: 0 };
      for (const i of cart.items()) {
        t[i.type] += i.price * i.qty;
        if (i.sqft > cfg.largeSqFt) t.large += i.qty;
      }
      t.advance = Math.round(t.custom * cfg.advance / 100);
      t.delivery = zone ? (zone === 'inside' ? cfg.inside : cfg.outside) + t.large * cfg.largeFee : 0;
      t.total = t.ready + t.custom + t.delivery;
      t.later = t.custom - t.advance;
      t.now = t.total - t.later;
      return t;
    }
  };
  const orders = { all: () => read(ORDERS), add: o => write(ORDERS, [o, ...read(ORDERS)].slice(0, 20)) };

  function badge() {
    const n = cart.items().reduce((a, i) => a + i.qty, 0), el = document.querySelector('.cart-count');
    el.hidden = !n; el.textContent = n;
    document.querySelector('.cart-link').setAttribute('aria-label', n ? `Cart, ${n} item${n > 1 ? 's' : ''}` : 'Cart');
  }
  let timer;
  function toast(msg) {
    const t = document.querySelector('.toast'); t.firstElementChild.textContent = msg; t.classList.add('on');
    clearTimeout(timer); timer = setTimeout(() => t.classList.remove('on'), 5000);
  }
  window.Shop = { cfg, cart, orders, taka, esc, price, toast };
  badge();
  addEventListener('storage', badge);
  addEventListener('pageshow', badge);
})();
