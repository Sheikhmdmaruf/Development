/* ===========================================================
   Tide & Plaster — shop script
   Edit WHATSAPP_NUMBER, FREE_DELIVERY and PRODUCTS below.
   Photos live in the images/ folder (file name = photo id).
   =========================================================== */

const WHATSAPP_NUMBER = "8801700000000"; // your WhatsApp number, country code first, no "+"
const FREE_DELIVERY = 3000;             // free delivery in Dhaka above this amount (৳)

/* img: main photo. gallery: extra photos shown as round swatches in the hero */
const PRODUCTS = [
  { id: "ocean-geode", name: "Ocean Geode Coasters", cat: "resin", gift: true, price: 1650, badge: "Best seller", img: "7256634", gallery: ["7256634", "7256649", "7256635", "7258056"], colour: "Ocean blue & gold",
    desc: "Four round coasters in deep ocean blue with a white foam ring and a gold-leaf centre.",
    specs: { Size: "10 cm each", Pieces: "Set of 4", Material: "Epoxy resin, gold leaf", Finish: "High gloss" } },
  { id: "sea-platter", name: "Sea Platter", cat: "resin", gift: true, price: 2450, badge: "Best seller", img: "7256845", gallery: ["7256845", "7256647", "7256575", "7256646"], colour: "Deep blue",
    desc: "A free-form serving platter poured in layers of blue, white and gold, like waves on the shore.",
    specs: { Size: "30 × 24 cm", Weight: "850 g", Material: "Epoxy resin", Finish: "High gloss" } },
  { id: "flower-coasters", name: "Pressed Flower Coasters", cat: "resin", gift: true, price: 1450, badge: "New", img: "7257922", gallery: ["7257922", "7256838", "7257811", "7257825"], colour: "Clear & blush",
    desc: "Real dried flowers set in crystal-clear resin. Send us your wedding flowers and we'll keep them forever.",
    specs: { Size: "11 cm each", Pieces: "Set of 2", Material: "Resin, dried flowers", Finish: "Crystal clear" } },
  { id: "rose-gold-art", name: "Rose Gold Wall Art", cat: "resin", price: 3200, badge: "New", img: "7256846", gallery: ["7256846", "7257918"], colour: "Rose & gold",
    desc: "A wall piece in layered rose pink with veins of gold leaf, ready to hang.",
    specs: { Size: "40 × 30 cm", Weight: "1.6 kg", Material: "Resin on wood panel", Hanging: "Hook included" } },
  { id: "hexagon-panel", name: "Hexagon Wall Panel", cat: "resin", gift: true, price: 2800, img: "7257918", gallery: ["7257918", "7256846"], colour: "Ruby red",
    desc: "A six-sided resin panel in ruby red with gold edges. Hang one alone or make a cluster.",
    specs: { Size: "25 cm across", Weight: "900 g", Material: "Epoxy resin", Hanging: "Hook included" } },
  { id: "river-table", name: "Custom River Table", cat: "resin", price: 38000, badge: "Made to order", img: "15209792", gallery: ["15209792", "7256764"], colour: "Wood & amber",
    desc: "A solid wood table with a resin river poured down the middle. Built to your size in about 4 weeks.",
    specs: { Size: "Your size", Wood: "Mango or acacia", Material: "Wood, epoxy resin", Ready: "About 4 weeks" } },
  { id: "hex-holders", name: "Hexagon Candle Holders", cat: "gypsum", gift: true, price: 850, badge: "Best seller", img: "7175398", gallery: ["7175398", "7175396", "7175391"], colour: "Stone grey",
    desc: "Two six-sided tealight holders cast in grey gypsum stone, sanded smooth and sealed.",
    specs: { Size: "8 cm tall", Pieces: "Set of 2", Material: "Gypsum stone", Fits: "Standard tealight" } },
  { id: "marbled-pair", name: "Marbled Tealight Pair", cat: "gypsum", gift: true, price: 750, badge: "New", img: "7175385", gallery: ["7175385", "7175401", "7175402"], colour: "Lemon marble",
    desc: "Two stacking tealight holders with soft lemon and grey marbling. Every swirl is different.",
    specs: { Size: "7 cm tall", Pieces: "Set of 2", Material: "Gypsum, pigment", Finish: "Matte, sealed" } },
  { id: "blush-hex", name: "Blush Hexagon Holders", cat: "gypsum", gift: true, price: 650, was: 850, img: "7175388", gallery: ["7175388", "7175402"], colour: "Blush & white",
    desc: "White hexagon holders with a blush pink pour at the base. Lovely with fresh or dried flowers.",
    specs: { Size: "8 cm tall", Pieces: "Set of 2", Material: "Gypsum, pigment", Finish: "Matte, sealed" } },
  { id: "cork-candle", name: "Cork Band Candle", cat: "gypsum", gift: true, price: 950, img: "32541187", gallery: ["32541187", "13632831"], colour: "Concrete & cork",
    desc: "A soy wax candle in a grey stone jar with a cork band. Reuse the jar as a pen or plant pot.",
    specs: { Size: "9 cm across", Burn: "About 35 hours", Material: "Gypsum stone, cork, soy wax", Wick: "Wooden" } },
  { id: "plaster-bust", name: "Classic Plaster Bust", cat: "gypsum", price: 1850, badge: "Best seller", img: "9574083", gallery: ["9574083", "15296257"], colour: "Plaster white",
    desc: "A classic Greek-style head cast in fine white plaster. A calm piece for a shelf or desk.",
    specs: { Size: "22 cm tall", Weight: "1.2 kg", Material: "Fine plaster", Finish: "Matte white" } },
  { id: "muse-bust", name: "Muse Bust", cat: "gypsum", gift: true, price: 2250, badge: "New", img: "12266839", gallery: ["12266839", "9574083"], colour: "Warm white",
    desc: "A graceful woman's head with flowing hair, cast in plaster with a warm, soft finish.",
    specs: { Size: "25 cm tall", Weight: "1.4 kg", Material: "Fine plaster", Finish: "Satin white" } },
  { id: "twist-holders", name: "Twist Taper Holders", cat: "gypsum", gift: true, price: 550, was: 700, img: "7302754", gallery: ["7302754", "7302778", "7302776"], colour: "Chalk white",
    desc: "Small hand-shaped holders for taper candles. Buy two or three to make a little group.",
    specs: { Size: "4 cm tall", Pieces: "Set of 2", Material: "Gypsum", Fits: "Taper candles" } },
  { id: "concrete-planter", name: "Stone Planter", cat: "gypsum", price: 1150, img: "8272682", gallery: ["8272682"], colour: "Raw grey",
    desc: "A low round planter with a matching saucer, cast in grey gypsum stone and sealed inside.",
    specs: { Size: "14 cm across", Weight: "1.3 kg", Material: "Gypsum stone", Includes: "Saucer" } },
];

/* Hero slides: product, big word and size label */
const HERO = [
  { id: "ocean-geode", word: "OCEAN", tab: "Ocean", size: "10 cm each" },
  { id: "flower-coasters", word: "BLOOM", tab: "Bloom", size: "11 cm each" },
  { id: "plaster-bust", word: "MUSE", tab: "Muse", size: "22 cm tall" },
  { id: "hex-holders", word: "HEXA", tab: "Hexa", size: "8 cm tall" },
  { id: "sea-platter", word: "WAVE", tab: "Wave", size: "30 × 24 cm" },
];
const NEW_IDS = ["flower-coasters", "marbled-pair", "rose-gold-art", "muse-bust", "hexagon-panel", "cork-candle", "blush-hex", "twist-holders"];
const BEST_IDS = ["ocean-geode", "sea-platter", "plaster-bust", "hex-holders", "flower-coasters", "concrete-planter", "river-table", "marbled-pair"];
const SPEC_ID = "ocean-geode";
const SPEC_VIEWS = ["Finished set", "The pour", "Gold leaf", "In your hands"];

const INFO = {
  delivery: ["Delivery", "<p>Inside Dhaka: 1 to 2 days, ৳70. Free over ৳3,000.</p><p>Outside Dhaka: 3 to 5 days, ৳130, to all 64 districts.</p>"],
  returns: ["Returns", "<p>If a piece arrives broken, send us a photo within 24 hours and we'll replace it free.</p><p>Custom pieces can't be returned unless they arrive damaged.</p>"],
  care: ["Care", "<p>Wipe resin with a soft damp cloth. Keep very hot pots off resin pieces.</p><p>Gypsum is sealed but not waterproof. Keep it dry and dust it with a soft brush.</p>"],
  payment: ["Payment", "<p>Pay cash on delivery, or with bKash, Nagad or card. Custom orders need a 50% advance.</p>"],
  privacy: ["Privacy", "<p>We only use your name, phone and address to deliver your order. We never share them.</p>"],
  terms: ["Terms", "<p>Every piece is handmade, so small bubbles, swirls and colour changes are part of its charm, not a fault.</p>"],
};

/* ---------- Helpers ---------- */
const $ = (s, el = document) => el.querySelector(s);
const $$ = (s, el = document) => [...el.querySelectorAll(s)];
const taka = n => "৳" + n.toLocaleString("en-IN");
const byId = id => PRODUCTS.find(p => p.id === id);
const catLabel = p => p.cat === "resin" ? "Epoxy resin" : "Gypsum";
const photo = (id, alt = "", lazy = true) => `<img src="images/${id}.jpg" alt="${alt.replace(/"/g, "&quot;")}"${lazy ? ' loading="lazy"' : ""} decoding="async">`;
const BAG = `<svg viewBox="0 0 24 24"><path d="M5 8h14l-1.2 11.2a1 1 0 0 1-1 .8H7.2a1 1 0 0 1-1-.8Z"/><path d="M9 8V6.5a3 3 0 0 1 6 0V8"/></svg>`;

function toast(msg) {
  const t = $("#toast");
  t.textContent = msg;
  t.classList.add("show");
  clearTimeout(toast.timer);
  toast.timer = setTimeout(() => t.classList.remove("show"), 2300);
}

/* Tick arcs and ruler */
function ticks(cx, cy, r, from, to, step, len, color, hi = []) {
  let s = "";
  for (let a = from, i = 0; a <= to + .001; a += step, i++) {
    const t = a * Math.PI / 180, c = Math.cos(t), si = Math.sin(t);
    const L = i % 5 === 0 ? len * 1.35 : len;
    const col = hi.includes(i) ? "var(--accent)" : color;
    s += `<line x1="${(cx + c * r).toFixed(1)}" y1="${(cy + si * r).toFixed(1)}" x2="${(cx + c * (r - L)).toFixed(1)}" y2="${(cy + si * (r - L)).toFixed(1)}" stroke="${col}" stroke-width="${hi.includes(i) ? 2.2 : 1.4}" stroke-linecap="round"/>`;
  }
  return s;
}
function ruler() {
  let s = `<line x1="0" y1="0" x2="780" y2="0" stroke="#9a9a96" stroke-width="1"/>`;
  for (let i = 0; i <= 35; i++) {
    const x = (i * 780 / 35).toFixed(1), major = i % 5 === 0;
    s += `<line x1="${x}" y1="0" x2="${x}" y2="${major ? 12 : 6}" stroke="#9a9a96" stroke-width="1"/>`;
    if (major) s += `<text x="${x}" y="28" text-anchor="middle" font-size="11" fill="#6b6b68" font-family="inherit">${i}</text>`;
  }
  return s;
}

/* ---------- Product cards ---------- */
function card(p) {
  const badge = p.was ? `<span class="badge badge--sale">Sale</span>`
    : p.badge ? `<span class="badge ${p.badge === "New" ? "badge--new" : ""}"><i></i>${p.badge}</span>` : "";
  const price = p.was ? `<s>${taka(p.was)}</s><b>${taka(p.price)}</b>` : taka(p.price);
  return `<article class="pcard" data-id="${p.id}" tabindex="0" aria-label="${p.name}, ${taka(p.price)}">
    <div class="pcard__media">${badge}<div class="pcard__price">${price}</div>${photo(p.img, p.name)}</div>
    <div class="pcard__foot"><div><h3>${p.name}</h3><p>${catLabel(p)}</p></div><button class="shop-btn" data-add="${p.id}">${BAG}Shop</button></div>
  </article>`;
}

/* ---------- Hero ---------- */
let hi = 0, hv = 0, heroTimer;
function renderHero(animate = true) {
  const h = HERO[hi], p = byId(h.id), pic = p.gallery[hv] || p.img;
  const word = $("#heroWord"), a = $("#heroArt");
  const apply = () => {
    word.textContent = h.word;
    a.innerHTML = photo(pic, p.name, false);
    word.classList.remove("out"); a.classList.remove("out");
  };
  if (animate) { word.classList.add("out"); a.classList.add("out"); setTimeout(apply, 280); } else apply();
  $$("#heroTabs button").forEach((b, i) => { b.classList.toggle("is-active", i === hi); b.setAttribute("aria-selected", i === hi); });
  $("#heroCount").textContent = `${hi + 1} / ${HERO.length}`;
  $("#heroSize").textContent = h.size;
  $("#heroName").textContent = `${p.name}.`;
  $("#heroDesc").textContent = p.desc;
  $("#heroPrice").textContent = taka(p.price);
  $("#heroColour").textContent = p.colour;
  $("#heroSwatches").innerHTML = p.gallery.slice(0, 4).map((g, i) =>
    `<button class="${i === hv ? "is-active" : ""}" data-v="${i}" aria-label="Photo ${i + 1}">${photo(g, "", false)}</button>`).join("");
}
function heroGo(i) { hi = (i + HERO.length) % HERO.length; hv = 0; renderHero(); restartHeroTimer(); }
function restartHeroTimer() { clearInterval(heroTimer); heroTimer = setInterval(() => heroGo(hi + 1), 7000); }

/* ---------- Spec box ---------- */
let specV = 0;
function renderSpec() {
  const p = byId(SPEC_ID);
  $("#specArt").innerHTML = photo(p.gallery[specV], p.name);
  $("#specColour").textContent = SPEC_VIEWS[specV] || "";
  $$("#specThumbs button").forEach((b, i) => b.classList.toggle("is-active", i === specV));
}

/* ---------- All-pieces sheet ---------- */
let filter = "all";
function renderSheet() {
  const list = PRODUCTS.filter(p => filter === "all" || (filter === "gift" ? p.gift : p.cat === filter));
  $("#sheetGrid").innerHTML = list.map(card).join("");
  const names = { all: ["All", "pieces"], resin: ["Epoxy", "resin"], gypsum: ["Gypsum", "pieces"], gift: ["Gift", "ideas"] }[filter];
  $("#sheetTitle").innerHTML = `${names[0]} <em>${names[1]}</em>`;
  $$("#filters button").forEach(b => b.classList.toggle("is-active", b.dataset.filter === filter));
}
function openSheet(f) {
  filter = f || "all";
  renderSheet();
  $("#sheet").classList.add("open"); $("#sheet").setAttribute("aria-hidden", "false");
  $("#sheet").scrollTop = 0;
  document.body.classList.add("lock");
}
function closeSheet() { $("#sheet").classList.remove("open"); $("#sheet").setAttribute("aria-hidden", "true"); unlock(); }

/* ---------- Cart (saved in this browser) ---------- */
let cart = {};
try { cart = JSON.parse(localStorage.getItem("tp-cart-v3")) || {}; } catch (e) { cart = {}; }
const saveCart = () => { try { localStorage.setItem("tp-cart-v3", JSON.stringify(cart)); } catch (e) {} };
const cartLines = () => Object.entries(cart).map(([id, q]) => ({ id, q, p: byId(id) })).filter(l => l.p);
const cartTotal = () => cartLines().reduce((s, l) => s + l.p.price * l.q, 0);

function addToCart(id, qty = 1) {
  cart[id] = (cart[id] || 0) + qty;
  saveCart(); renderCart();
  const c = $("#cartCount");
  c.classList.remove("bump"); void c.offsetWidth; c.classList.add("bump");
  toast(`${byId(id).name} added to your cart`);
}
function setQty(id, q) { if (q <= 0) delete cart[id]; else cart[id] = q; saveCart(); renderCart(); }

function renderCart() {
  const lines = cartLines(), total = cartTotal(), count = lines.reduce((s, l) => s + l.q, 0);
  const c = $("#cartCount");
  c.textContent = count; c.classList.toggle("on", count > 0);
  $("#cartTotal").textContent = taka(total);
  $("#cartItems").innerHTML = lines.length ? lines.map(({ id, q, p }) => `
    <div class="citem">
      ${photo(p.img, p.name)}
      <div><h4>${p.name}</h4><small class="drawer__small">${p.colour}</small>
        <div class="qty"><button data-dec="${id}" aria-label="Less">−</button><span>${q}</span><button data-inc="${id}" aria-label="More">+</button></div>
        <button class="citem__rm" data-rem="${id}">Remove</button></div>
      <strong>${taka(p.price * q)}</strong>
    </div>`).join("") : `<div class="empty">Your cart is empty.<br>Find something lovely to bring home.</div>`;
  const left = FREE_DELIVERY - total;
  $("#shipMsg").textContent = left > 0 ? `You're ${taka(left)} away from free delivery in Dhaka` : "Free delivery in Dhaka unlocked";
  $("#shipFill").style.width = Math.min(100, total / FREE_DELIVERY * 100) + "%";
  $("#checkout").disabled = !lines.length;
  $("#checkout").style.opacity = lines.length ? 1 : .4;
}

/* ---------- Modals ---------- */
function openModal(id) { const m = $("#" + id); m.classList.add("open"); m.setAttribute("aria-hidden", "false"); document.body.classList.add("lock"); }
function closeModals() { $$(".modal.open").forEach(m => { m.classList.remove("open"); m.setAttribute("aria-hidden", "true"); }); unlock(); }
function openDrawer() { $("#drawer").classList.add("open"); $("#drawer").setAttribute("aria-hidden", "false"); document.body.classList.add("lock"); }
function closeDrawer() { $("#drawer").classList.remove("open"); $("#drawer").setAttribute("aria-hidden", "true"); unlock(); }
function unlock() { if (!$(".modal.open, .drawer.open, .sheet.open")) document.body.classList.remove("lock"); }

let qv = { id: null, qty: 1 };
function quickView(id, pic) {
  const p = byId(id); if (!p) return;
  qv = { id, qty: 1 };
  $("#mArt").innerHTML = photo(pic || p.img, p.name, false);
  $("#mCat").textContent = catLabel(p);
  $("#mName").textContent = p.name;
  $("#mPrice").innerHTML = taka(p.price) + (p.was ? `<s>${taka(p.was)}</s>` : "");
  $("#mDesc").textContent = p.desc;
  $("#mSpecs").innerHTML = Object.entries({ Colour: p.colour, ...p.specs }).map(([k, v]) => `<dt>${k}</dt><dd>${v}</dd>`).join("");
  $("#mQty").textContent = 1;
  $("#mAddPrice").textContent = taka(p.price);
  openModal("modal");
}

const openWhatsApp = text => window.open(`https://wa.me/${WHATSAPP_NUMBER}?text=${encodeURIComponent(text)}`, "_blank", "noopener");

/* ---------- Search ---------- */
function renderSearch(q = "") {
  q = q.trim().toLowerCase();
  const list = PRODUCTS.filter(p => !q || (p.name + " " + catLabel(p) + " " + p.desc).toLowerCase().includes(q));
  $("#searchList").innerHTML = list.length ? list.map(p => `<button class="sitem" data-id="${p.id}">${photo(p.img, p.name)}<span>${p.name}<small>${catLabel(p)}</small></span><b>${taka(p.price)}</b></button>`).join("")
    : `<p class="empty">Nothing found for "${q.replace(/[<>&"]/g, "")}".</p>`;
}

/* ---------- Reveal on scroll ---------- */
const io = "IntersectionObserver" in window
  ? new IntersectionObserver(es => es.forEach(e => { if (e.isIntersecting) { e.target.classList.add("in"); io.unobserve(e.target); } }), { threshold: .12 })
  : null;
const observe = () => $$(".reveal:not(.in)").forEach(el => io ? io.observe(el) : el.classList.add("in"));

/* ---------- Start ---------- */
document.addEventListener("DOMContentLoaded", () => {
  // photos placed in the page with data-img="<photo id>"
  $$("[data-img]").forEach(el => { if (!el.querySelector("img")) el.innerHTML = photo(el.dataset.img); const i = el.querySelector("img"); if (el.dataset.pos) i.style.objectPosition = el.dataset.pos; });
  $("#heroArc").innerHTML = ticks(720, 1010, 900, 199, 341, 1.4, 22, "#c4c4bf", [8, 9, 10]);
  $("#heroRuler").innerHTML = ruler();
  $("#panelArc").innerHTML = ticks(300, 300, 290, 0, 358, 4, 18, "rgba(255,255,255,.45)");
  const sp = byId(SPEC_ID);
  $("#specThumbs").innerHTML = sp.gallery.slice(0, 4).map((g, i) => `<button data-sv="${i}" aria-label="${SPEC_VIEWS[i]}">${photo(g)}</button>`).join("");
  renderSpec();

  // marquee band
  const band = (texts, pics) => { const one = texts.map((t, i) => `<b>${t}</b><span>${photo(pics[i])}</span>`).join(""); return one + one + one + one; };
  $("#bandA").innerHTML = band(["Free delivery over ৳3,000", "Poured by hand in Dhaka", "Cash on delivery"], ["7256634", "7175398", "7257922"]);
  $("#bandB").innerHTML = band(["Your names, your colours", "72 hours to cure", "Safe packing, free replacement"], ["7256846", "9574083", "7175385"]);

  // hero
  $("#heroTabs").innerHTML = HERO.map((h, i) => `<button role="tab" data-h="${i}">${h.tab}</button>`).join("");
  renderHero(false); restartHeroTimer();
  $("#heroPrev").addEventListener("click", () => heroGo(hi - 1));
  $("#heroNext").addEventListener("click", () => heroGo(hi + 1));
  $("#heroBuy").addEventListener("click", () => addToCart(HERO[hi].id));
  const heroQuick = e => { e.preventDefault(); const p = byId(HERO[hi].id); quickView(p.id, p.gallery[hv]); };
  $("#heroDetails").addEventListener("click", heroQuick);
  $("#heroName").addEventListener("click", heroQuick);

  // product lists
  $("#newCarousel").innerHTML = NEW_IDS.map(id => card(byId(id))).join("");
  $("#bestGrid").innerHTML = BEST_IDS.map(id => card(byId(id))).join("");
  const car = $("#newCarousel");
  const step = () => car.querySelector(".pcard").offsetWidth + 16;
  $("#newPrev").addEventListener("click", () => car.scrollBy({ left: -step(), behavior: "smooth" }));
  $("#newNext").addEventListener("click", () => car.scrollBy({ left: step(), behavior: "smooth" }));

  // collection tiles: hovered tile grows and shows its label
  $$(".tile").forEach(t => t.addEventListener("mouseenter", () => { $$(".tile").forEach(x => x.classList.toggle("is-active", x === t)); }));

  renderCart();

  // mobile menu
  function closeMenu() { $("#mnav").classList.remove("open"); $("#menuBtn").classList.remove("open"); }
  $("#menuBtn").addEventListener("click", () => { $("#mnav").classList.toggle("open"); $("#menuBtn").classList.toggle("open"); });
  $$("#mnav a").forEach(a => a.addEventListener("click", closeMenu));

  // one click handler for everything
  document.addEventListener("click", e => {
    const t = e.target;
    const add = t.closest("[data-add]");
    if (add) { e.stopPropagation(); addToCart(add.dataset.add); return; }
    const panel = t.closest("[data-panel]");
    if (panel) { e.preventDefault(); closeMenu(); closeModals(); openSheet(panel.dataset.panel); return; }
    if (t.closest("[data-custom]")) { e.preventDefault(); closeMenu(); closeModals(); closeSheet(); openModal("custom"); return; }
    const info = t.closest("[data-info]");
    if (info) { e.preventDefault(); const [h, body] = INFO[info.dataset.info]; $("#infoTitle").textContent = h; $("#infoText").innerHTML = body; openModal("info"); return; }
    const quick = t.closest("[data-quick]");
    if (quick) { quickView(quick.dataset.quick); return; }
    const sitem = t.closest(".sitem");
    if (sitem) { closeModals(); quickView(sitem.dataset.id); return; }
    const pc = t.closest(".pcard");
    if (pc) { quickView(pc.dataset.id); return; }
    const tab = t.closest("[data-h]");
    if (tab) { heroGo(+tab.dataset.h); return; }
    const sw = t.closest("[data-v]");
    if (sw) { hv = +sw.dataset.v; renderHero(); restartHeroTimer(); return; }
    const sv = t.closest("[data-sv]");
    if (sv) { specV = +sv.dataset.sv; renderSpec(); return; }
    const f = t.closest("[data-filter]");
    if (f) { filter = f.dataset.filter; renderSheet(); return; }
    const inc = t.closest("[data-inc]"); if (inc) return setQty(inc.dataset.inc, cart[inc.dataset.inc] + 1);
    const dec = t.closest("[data-dec]"); if (dec) return setQty(dec.dataset.dec, cart[dec.dataset.dec] - 1);
    const rem = t.closest("[data-rem]"); if (rem) return setQty(rem.dataset.rem, 0);
    if (t.closest("[data-close]")) closeModals();
    if (t.closest("[data-dclose]")) closeDrawer();
    if (t.closest("[data-close-sheet]")) closeSheet();
  });
  document.addEventListener("keydown", e => {
    if (e.key === "Escape") { closeModals(); closeDrawer(); closeSheet(); }
    if (e.key === "Enter" && e.target.classList?.contains("pcard")) quickView(e.target.dataset.id);
  });

  // quick view
  $("#mPlus").addEventListener("click", () => { $("#mQty").textContent = ++qv.qty; $("#mAddPrice").textContent = taka(byId(qv.id).price * qv.qty); });
  $("#mMinus").addEventListener("click", () => { qv.qty = Math.max(1, qv.qty - 1); $("#mQty").textContent = qv.qty; $("#mAddPrice").textContent = taka(byId(qv.id).price * qv.qty); });
  $("#mAdd").addEventListener("click", () => { addToCart(qv.id, qv.qty); closeModals(); });

  // cart + checkout
  $("#cartOpen").addEventListener("click", openDrawer);
  $("#checkout").addEventListener("click", () => {
    const lines = cartLines().map(l => `• ${l.p.name} × ${l.q} = ${taka(l.p.price * l.q)}`);
    openWhatsApp(`Hello Tide & Plaster! I'd like to order:\n${lines.join("\n")}\n\nSubtotal: ${taka(cartTotal())}\n\nName:\nAddress:\nPhone:`);
  });

  // forms
  $("#customForm").addEventListener("submit", e => {
    e.preventDefault();
    const f = new FormData(e.target);
    openWhatsApp(`Hello Tide & Plaster! Custom order request:\nName: ${f.get("name")}\nPhone: ${f.get("phone")}\nItem: ${f.get("type")}\nDetails: ${f.get("notes") || "-"}`);
    e.target.reset(); closeModals(); toast("Opening WhatsApp…");
  });
  $("#newsForm").addEventListener("submit", e => { e.preventDefault(); e.target.reset(); toast("Thank you! You're on the list."); });

  // search
  $("#searchOpen").addEventListener("click", () => { renderSearch(); openModal("search"); setTimeout(() => $("#searchInput").focus(), 50); });
  $("#searchInput").addEventListener("input", e => renderSearch(e.target.value));

  $("#year").textContent = new Date().getFullYear();
  if (/[?&]grid/.test(location.search)) document.body.insertAdjacentHTML("beforeend", `<div class="grid-guide" aria-hidden="true">${"<i></i>".repeat(12)}</div>`);
  $$(".tile, #bestGrid .pcard, .mosaic__img, .spec, .studio, .band").forEach(el => el.classList.add("reveal"));
  observe();
});
