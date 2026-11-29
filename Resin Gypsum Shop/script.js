/* ===========================================================
   Tide & Plaster — shop script
   Edit WHATSAPP_NUMBER, FREE_DELIVERY and PRODUCTS below.
   =========================================================== */

const WHATSAPP_NUMBER = "8801700000000"; // your WhatsApp number, country code first, no "+"
const FREE_DELIVERY = 3000;             // free delivery in Dhaka above this amount (৳)

/* Colour names used across the site */
const COLOURS = {
  ocean: "Sea / Foam", amethyst: "Amethyst / Gold", emerald: "Emerald / Pearl", sunset: "Sunset / Coral",
  rose: "Blush / Petal", chalk: "Chalk", sand: "Sand", sage: "Sage", terrazzo: "Terrazzo", shore: "Chalk / Sea", blush: "Blush stone",
};

const PRODUCTS = [
  { id: "ocean-tray", name: "Ocean Tray", cat: "resin", gift: true, price: 2450, badge: "Best seller", art: "tray", pal: "ocean",
    desc: "A serving tray with layered resin waves and a white foam edge, like the sea at Cox's Bazar.",
    specs: { Size: "35 × 22 cm", Weight: "900 g", Material: "Epoxy resin", Finish: "High gloss" } },
  { id: "geode-coasters", name: "Geode Coasters", cat: "resin", gift: true, price: 1650, badge: "New", art: "coaster", pal: "amethyst",
    desc: "Four geode coasters with crushed crystal centres and a hand-painted gold edge.",
    specs: { Size: "10 cm each", Pieces: "Set of 4", Material: "Resin, glass crystal", Finish: "Gloss, gold leaf" } },
  { id: "petal-frame", name: "Petal Frame", cat: "resin", gift: true, price: 1950, badge: "Best seller", art: "frame", pal: "rose",
    desc: "Real dried flowers set in a clear resin block. Send us your wedding flowers and we'll keep them forever.",
    specs: { Size: "15 × 20 cm", Weight: "650 g", Material: "Resin, dried flowers", Finish: "Crystal clear" } },
  { id: "river-clock", name: "River Clock", cat: "resin", price: 3800, badge: "Best seller", art: "clock", pal: "ocean",
    desc: "Mango wood split by a deep teal resin river, with silent sweep hands.",
    specs: { Size: "30 cm round", Weight: "1.4 kg", Material: "Mango wood, resin", Movement: "Silent sweep" } },
  { id: "name-plate", name: "Name Plate", cat: "resin", gift: true, price: 1450, art: "plate", pal: "rose",
    desc: "Your name or family name with little flower details. Choose any colour you like.",
    specs: { Size: "30 × 12 cm", Lettering: "Up to 12 letters", Material: "Epoxy resin", Ready: "5 to 7 days" } },
  { id: "shell-keychain", name: "Shell Keychain", cat: "resin", gift: true, price: 350, badge: "New", art: "keychain", pal: "ocean",
    desc: "A small resin drop holding a real seashell and a fleck of gold. A sweet little gift.",
    specs: { Size: "5 cm drop", Ring: "Gold-tone steel", Material: "Resin, shell", Finish: "Gloss" } },
  { id: "ribbed-planter", name: "Ribbed Planter", cat: "gypsum", price: 950, badge: "Best seller", art: "planter", pal: "chalk",
    desc: "A ribbed gypsum pot for succulents. Sealed inside, with a cork pad underneath.",
    specs: { Size: "12 cm tall", Weight: "700 g", Material: "Art-grade gypsum", Finish: "Matte, sealed" } },
  { id: "arch-candle", name: "Arch Candle", cat: "gypsum", gift: true, price: 750, badge: "New", art: "arch", pal: "sand",
    desc: "A soft arch that frames a tea-light. Lovely in a row of three on a shelf.",
    specs: { Size: "14 × 10 cm", Weight: "450 g", Material: "Gypsum", Fits: "Standard tea-light" } },
  { id: "terrazzo-dish", name: "Terrazzo Dish", cat: "gypsum", gift: true, price: 650, was: 850, art: "dish", pal: "terrazzo",
    desc: "A small dish with colourful terrazzo chips for rings, keys and earrings.",
    specs: { Size: "13 cm", Weight: "300 g", Material: "Gypsum, pigment chips", Finish: "Sanded, sealed" } },
  { id: "calm-bust", name: "Calm Face", cat: "gypsum", price: 1850, badge: "Best seller", art: "bust", pal: "sand",
    desc: "A peaceful face with closed eyes, cast in gypsum with a soft stone texture.",
    specs: { Size: "20 cm tall", Weight: "1.1 kg", Material: "Gypsum", Finish: "Stone matte" } },
  { id: "aroma-stones", name: "Aroma Stones", cat: "gypsum", gift: true, price: 550, was: 700, art: "stones", pal: "sage",
    desc: "Three porous stones topped with dried flowers. Add a few drops of oil for a gentle scent.",
    specs: { Pieces: "Set of 3", Size: "6 cm each", Material: "Gypsum, dried flowers", Includes: "Bamboo tray" } },
  { id: "shore-tray", name: "Shoreline Tray", cat: "gypsum", gift: true, price: 2150, badge: "New", art: "tray", pal: "shore",
    desc: "A gypsum tray with a glassy resin shore poured along one side. Both our materials in one piece.",
    specs: { Size: "28 × 18 cm", Weight: "1 kg", Material: "Gypsum, resin", Finish: "Matte & gloss" } },
];

/* Hero slides: product, big word, size label and colour choices */
const HERO = [
  { id: "ocean-tray", word: "OCEAN", tab: "Ocean", size: "35 × 22 cm", variants: ["ocean", "amethyst", "emerald", "sunset"] },
  { id: "geode-coasters", word: "GEODE", tab: "Geode", size: "10 cm each", variants: ["amethyst", "ocean", "emerald", "sunset"] },
  { id: "calm-bust", word: "CALM", tab: "Calm", size: "20 cm tall", variants: ["sand", "chalk", "sage", "blush"] },
  { id: "arch-candle", word: "ARCH", tab: "Arch", size: "14 × 10 cm", variants: ["sand", "chalk", "sage", "blush"] },
  { id: "river-clock", word: "RIVER", tab: "River", size: "30 cm round", variants: ["ocean", "emerald", "amethyst", "sunset"] },
];
const NEW_IDS = ["geode-coasters", "arch-candle", "shell-keychain", "shore-tray", "terrazzo-dish", "aroma-stones", "ocean-tray", "name-plate"];
const BEST_IDS = ["ocean-tray", "river-clock", "calm-bust", "petal-frame", "ribbed-planter", "geode-coasters", "terrazzo-dish", "aroma-stones"];

const INFO = {
  delivery: ["Delivery", "<p>Inside Dhaka: 1 to 2 days, ৳70. Free over ৳3,000.</p><p>Outside Dhaka: 3 to 5 days, ৳130, to all 64 districts.</p>"],
  returns: ["Returns", "<p>If a piece arrives broken, send us a photo within 24 hours and we'll replace it free.</p><p>Custom pieces can't be returned unless they arrive damaged.</p>"],
  care: ["Care", "<p>Wipe resin with a soft damp cloth. Keep very hot pots off resin trays.</p><p>Gypsum is sealed but not waterproof. Keep it dry and dust it with a soft brush.</p>"],
  payment: ["Payment", "<p>Pay cash on delivery, or with bKash, Nagad or card. Custom orders need a 50% advance.</p>"],
  privacy: ["Privacy", "<p>We only use your name, phone and address to deliver your order. We never share them.</p>"],
  terms: ["Terms", "<p>Every piece is handmade, so small bubbles, swirls and colour changes are part of its charm, not a fault.</p>"],
};

/* ---------- Colour palettes for the drawings ---------- */
const PAL = {
  ocean:    { a: "#0f4c5c", b: "#2f8f9d", c: "#9fd3cf", d: "#f4f0ea", wood: "#8a5a36" },
  amethyst: { a: "#3b2357", b: "#7a4f9a", c: "#d9b8f0", d: "#e6c27a", wood: "#7a5236" },
  emerald:  { a: "#0e4d3a", b: "#2e8c6a", c: "#a8dcc4", d: "#e6c27a", wood: "#8a5a36" },
  sunset:   { a: "#a8432b", b: "#ef8a5c", c: "#f9cfa8", d: "#f6e7c8", wood: "#6e4429" },
  rose:     { a: "#a24d5c", b: "#e39aa4", c: "#fbe3df", d: "#c9a27e", wood: "#8a5a36" },
  chalk:    { a: "#c9c0b2", b: "#f7f4ee", c: "#ece6dc", d: "#7f9a6e", wood: "#8a5a36" },
  sand:     { a: "#b7a189", b: "#efe5d7", c: "#e2d5c4", d: "#f2b14a", wood: "#8a5a36" },
  sage:     { a: "#97a58b", b: "#e3e8dc", c: "#cfd8c4", d: "#c46b7a", wood: "#8a5a36" },
  blush:    { a: "#c99f96", b: "#f4e1dc", c: "#ead0c8", d: "#f2b14a", wood: "#8a5a36" },
  terrazzo: { a: "#c9b8a6", b: "#f6efe6", c: "#d97b5a", d: "#3f6f6b", wood: "#8a5a36" },
  shore:    { a: "#cfc6b8", b: "#f6f3ed", c: "#2f8f9d", d: "#0f4c5c", wood: "#8a5a36" },
};

/* ---------- SVG drawings (no photos needed) ---------- */
let uid = 0;
function parts(kind, palName) {
  const P = PAL[palName] || PAL.ocean;
  const u = "s" + (++uid);
  const defs = `
    <linearGradient id="${u}g" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="${P.a}"/><stop offset=".55" stop-color="${P.b}"/><stop offset="1" stop-color="${P.c}"/></linearGradient>
    <radialGradient id="${u}r" cx=".5" cy=".5" r=".6"><stop offset="0" stop-color="${P.c}"/><stop offset=".45" stop-color="${P.b}"/><stop offset="1" stop-color="${P.a}"/></radialGradient>
    <filter id="${u}n" x="0" y="0" width="100%" height="100%">
      <feTurbulence type="fractalNoise" baseFrequency=".9" numOctaves="2" seed="${uid % 50}" result="t"/>
      <feColorMatrix in="t" type="matrix" values="0 0 0 0 .35  0 0 0 0 .3  0 0 0 0 .25  0 0 0 .22 0" result="m"/>
      <feComposite in="m" in2="SourceGraphic" operator="in" result="c"/>
      <feMerge><feMergeNode in="SourceGraphic"/><feMergeNode in="c"/></feMerge>
    </filter>
    <filter id="${u}w" x="-10%" y="-10%" width="120%" height="120%">
      <feTurbulence type="fractalNoise" baseFrequency=".018" numOctaves="2" seed="${(uid % 50) + 4}" result="t"/>
      <feDisplacementMap in="SourceGraphic" in2="t" scale="34"/>
    </filter>
    <filter id="${u}s" x="-30%" y="-30%" width="160%" height="160%"><feGaussianBlur stdDeviation="10"/></filter>`;
  const shadow = (cx, cy, rx, ry = 16) => `<ellipse cx="${cx}" cy="${cy}" rx="${rx}" ry="${ry}" fill="#000" opacity=".16" filter="url(#${u}s)"/>`;
  const gloss = d => `<path d="${d}" fill="#fff" opacity=".22"/>`;
  const flower = (x, y, s, col, mid) => `<g transform="translate(${x} ${y}) scale(${s})">${[0, 72, 144, 216, 288].map(r => `<ellipse rx="7" ry="13" cy="-10" fill="${col}" transform="rotate(${r})"/>`).join("")}<circle r="5" fill="${mid}"/></g>`;
  let body = "";

  switch (kind) {
    case "tray": {
      const mixed = palName === "shore";
      body = shadow(200, 312, 150) +
        `<rect x="56" y="118" width="288" height="184" rx="28" fill="${mixed ? P.b : `url(#${u}g)`}" ${mixed ? `filter="url(#${u}n)"` : ""}/>` +
        (mixed
          ? `<rect x="74" y="136" width="252" height="148" rx="18" fill="${P.c}" opacity=".9"/>
             <path d="M74 200 C130 170 170 230 230 196 S300 180 326 206 V266 a18 18 0 0 1-18 18 H92 a18 18 0 0 1-18-18Z" fill="${P.d}"/>
             <g filter="url(#${u}w)" fill="none" stroke="#fff" stroke-linecap="round"><path d="M80 204 C140 176 180 236 236 202 S300 186 322 210" stroke-width="7" opacity=".85"/><path d="M90 236 C150 220 190 250 250 230 S300 228 318 240" stroke-width="3" opacity=".5"/></g>
             <path d="M74 154 a18 18 0 0 1 18-18 H308 a18 18 0 0 1 18 18 V200 C300 180 260 196 230 196 C170 230 130 170 74 200Z" fill="${P.b}"/>`
          : `<g filter="url(#${u}w)" fill="none" stroke="#fff" stroke-linecap="round">
               <path d="M70 170 C130 140 180 200 240 168 S320 150 340 176" stroke-width="9" opacity=".9"/>
               <path d="M66 214 C126 192 186 236 246 210 S320 196 340 220" stroke-width="4" opacity=".6"/>
               <path d="M70 252 C140 236 190 270 250 250 S320 244 336 258" stroke-width="2" opacity=".45"/>
             </g>`) +
        `<rect x="56" y="118" width="288" height="184" rx="28" fill="none" stroke="#fff" stroke-opacity=".45" stroke-width="3"/>` +
        gloss("M84 132 h120 a8 8 0 0 1 0 6 h-120 a14 14 0 0 0 -14 14 v30 a3 3 0 0 1 -6 0 v-30 a20 20 0 0 1 20 -20Z");
      break;
    }
    case "coaster":
      body = shadow(214, 318, 120) +
        `<circle cx="236" cy="196" r="100" fill="${P.a}" opacity=".55"/>
         <circle cx="196" cy="214" r="104" fill="url(#${u}r)"/>
         <circle cx="196" cy="214" r="104" fill="none" stroke="${P.d}" stroke-width="7"/>
         <g filter="url(#${u}w)" fill="none" stroke="${P.c}" opacity=".6"><circle cx="196" cy="214" r="78" stroke-width="3"/><circle cx="196" cy="214" r="56" stroke-width="2"/></g>
         <g fill="#fff" opacity=".85"><polygon points="196,178 214,200 206,232 186,236 176,204"/><polygon points="214,200 232,214 206,232" opacity=".6"/><polygon points="176,204 160,226 186,236" opacity=".5"/></g>` +
        gloss("M130 170 a90 90 0 0 1 70 -46 a6 6 0 0 1 0 8 a80 80 0 0 0 -62 42 a5 5 0 0 1 -8 -4Z");
      break;
    case "frame":
      body = shadow(200, 330, 100) +
        `<rect x="108" y="66" width="184" height="256" rx="12" fill="${P.c}" opacity=".8"/>
         <rect x="108" y="66" width="184" height="256" rx="12" fill="none" stroke="#fff" stroke-width="4"/>
         <path d="M200 286 C196 240 204 210 200 178" stroke="#6f7f55" stroke-width="4" fill="none"/>
         <path d="M200 240 C180 232 170 216 172 206 C188 210 198 222 200 240Z M201 226 C220 220 228 206 228 196 C212 200 204 210 201 226Z" fill="#7f9a6e"/>
         <g transform="translate(200 160)">${[0, 72, 144, 216, 288].map(r => `<ellipse rx="18" ry="34" cy="-26" fill="${P.b}" transform="rotate(${r})"/>`).join("")}<circle r="13" fill="${P.d}"/></g>
         <g transform="translate(150 110) scale(.45)">${[0, 72, 144, 216, 288].map(r => `<ellipse rx="18" ry="34" cy="-26" fill="${P.a}" opacity=".7" transform="rotate(${r})"/>`).join("")}</g>` +
        gloss("M122 80 h40 l-40 120 z");
      break;
    case "clock":
      body = shadow(200, 344, 130) +
        `<clipPath id="${u}c"><circle cx="200" cy="200" r="134"/></clipPath>
         <g clip-path="url(#${u}c)">
           <rect x="60" y="60" width="280" height="280" fill="${P.wood}"/>
           <g stroke="#000" stroke-width="2" fill="none" opacity=".18">${[0, 1, 2, 3, 4, 5, 6, 7].map(i => `<path d="M60 ${80 + i * 36} C140 ${70 + i * 36} 260 ${96 + i * 36} 340 ${82 + i * 36}"/>`).join("")}</g>
           <path d="M150 60 C120 140 200 180 170 250 C150 300 190 330 210 340 H280 C250 300 230 270 250 220 C270 160 210 120 230 60Z" fill="url(#${u}g)"/>
           <g filter="url(#${u}w)" stroke="#fff" fill="none" opacity=".55"><path d="M190 80 C170 150 230 180 205 250 C190 290 220 320 240 340" stroke-width="3"/></g>
         </g>
         <circle cx="200" cy="200" r="134" fill="none" stroke="#000" stroke-opacity=".3" stroke-width="5"/>
         ${Array.from({ length: 12 }, (_, i) => { const t = i * Math.PI / 6; return `<circle cx="${(200 + Math.sin(t) * 112).toFixed(1)}" cy="${(200 - Math.cos(t) * 112).toFixed(1)}" r="${i % 3 ? 2.5 : 5}" fill="#f4e6c8"/>`; }).join("")}
         <line x1="200" y1="200" x2="200" y2="128" stroke="#f4e6c8" stroke-width="6" stroke-linecap="round"/>
         <line x1="200" y1="200" x2="256" y2="224" stroke="#f4e6c8" stroke-width="4" stroke-linecap="round"/>
         <circle cx="200" cy="200" r="8" fill="#f4e6c8"/>`;
      break;
    case "plate":
      body = shadow(200, 290, 140) +
        `<rect x="58" y="146" width="284" height="124" rx="62" fill="url(#${u}g)"/>
         <g filter="url(#${u}w)" fill="none" stroke="#fff" opacity=".35"><path d="M70 190 C140 170 220 220 330 186" stroke-width="5"/></g>
         <text x="206" y="226" text-anchor="middle" font-family="Georgia, serif" font-style="italic" font-size="52" fill="#fff">Ayaan</text>
         ${flower(98, 186, 1, P.c, P.d)}${flower(312, 236, .7, P.c, P.d)}` +
        gloss("M100 156 h150 a4 4 0 0 1 0 6 h-150 a40 40 0 0 0 -30 14 a4 4 0 0 1 -6 -4 a46 46 0 0 1 36 -16Z");
      break;
    case "planter":
      body = shadow(200, 336, 100) +
        `<g fill="${P.d}"><path d="M200 172 C170 120 150 100 128 92 C140 120 160 150 200 172Z"/><path d="M204 172 C214 110 240 84 268 78 C256 110 236 150 204 172Z"/><path d="M198 170 C200 120 196 90 186 60 C214 92 214 140 198 170Z" opacity=".85"/><path d="M200 172 C240 140 280 140 300 150 C270 170 236 178 200 172Z" opacity=".75"/></g>
         <g filter="url(#${u}n)">
           <path d="M118 168 H282 L262 320 Q260 334 246 334 H154 Q140 334 138 320Z" fill="${P.b}"/>
           <g stroke="${P.a}" stroke-width="3" opacity=".55">${[0, 1, 2, 3, 4, 5, 6, 7, 8].map(i => `<line x1="${136 + i * 16}" y1="186" x2="${150 + i * 12.5}" y2="326"/>`).join("")}</g>
           <rect x="110" y="158" width="180" height="24" rx="6" fill="${P.b}"/>
           <rect x="110" y="176" width="180" height="6" fill="${P.a}" opacity=".35"/>
         </g>`;
      break;
    case "arch":
      body = shadow(200, 336, 110) +
        `<g filter="url(#${u}n)">
           <path d="M116 334 V196 A84 84 0 0 1 284 196 V334Z" fill="${P.b}"/>
           <path d="M156 334 V210 A44 44 0 0 1 244 210 V334Z" fill="${P.a}" opacity=".55"/>
           <rect x="108" y="322" width="184" height="16" rx="4" fill="${P.c}"/>
         </g>
         <rect x="182" y="282" width="36" height="40" rx="4" fill="#fffaf0"/>
         <line x1="200" y1="282" x2="200" y2="272" stroke="#333" stroke-width="2"/>
         <ellipse cx="200" cy="292" rx="70" ry="60" fill="${P.d}" opacity=".18" filter="url(#${u}s)"/>
         <path d="M200 240 C210 256 210 268 200 272 C190 268 190 256 200 240Z" fill="${P.d}"/>
         <path d="M200 252 C204 260 204 266 200 268 C196 266 196 260 200 252Z" fill="#fff6d8"/>`;
      break;
    case "dish": {
      let seed = 7;
      const rnd = () => (seed = (seed * 9301 + 49297) % 233280) / 233280;
      const chips = Array.from({ length: 26 }, () => {
        const ang = rnd() * Math.PI * 2, rr = Math.sqrt(rnd());
        const x = (200 + Math.cos(ang) * rr * 104).toFixed(1), y = (236 + Math.sin(ang) * rr * 44).toFixed(1);
        const col = [P.c, P.d, "#e6c27a", P.a][Math.floor(rnd() * 4)];
        const s = 4 + rnd() * 7;
        return `<polygon points="${x},${y - s} ${+x + s},${+y + s * .4} ${x - s * .8},${+y + s * .6}" fill="${col}" transform="rotate(${Math.floor(rnd() * 360)} ${x} ${y})"/>`;
      }).join("");
      body = shadow(200, 300, 150, 20) +
        `<g filter="url(#${u}n)">
           <ellipse cx="200" cy="250" rx="146" ry="68" fill="${P.a}"/>
           <ellipse cx="200" cy="238" rx="146" ry="64" fill="${P.b}"/>
           <ellipse cx="200" cy="240" rx="118" ry="48" fill="${P.a}" opacity=".35"/>
           <ellipse cx="200" cy="236" rx="116" ry="46" fill="${P.b}"/>
           ${chips}
         </g>
         <circle cx="236" cy="226" r="14" fill="none" stroke="#d6a74a" stroke-width="5"/>`;
      break;
    }
    case "bust":
      body = shadow(200, 352, 110) +
        `<g filter="url(#${u}n)">
           <path d="M120 350 C130 300 160 290 170 270 H230 C240 290 270 300 280 350Z" fill="${P.c}"/>
           <rect x="172" y="236" width="56" height="50" fill="${P.b}"/>
           <ellipse cx="200" cy="170" rx="72" ry="92" fill="${P.b}"/>
           <path d="M200 78 C150 80 128 120 128 168 C150 120 180 104 220 96 C250 100 266 130 272 168 C272 118 250 80 200 78Z" fill="${P.a}" opacity=".5"/>
         </g>
         <g fill="none" stroke="${P.a}" stroke-width="3" stroke-linecap="round">
           <path d="M160 170 Q172 180 184 170"/><path d="M216 170 Q228 180 240 170"/>
           <path d="M200 176 V206 Q196 212 204 212"/><path d="M186 230 Q200 238 214 230"/>
         </g>`;
      break;
    case "stones":
      body = shadow(200, 312, 150) +
        `<rect x="66" y="270" width="268" height="40" rx="12" fill="#c7a679"/>
         <g stroke="#a88a60" stroke-width="2">${[0, 1, 2, 3, 4, 5, 6, 7].map(i => `<line x1="${86 + i * 32}" y1="274" x2="${86 + i * 32}" y2="306"/>`).join("")}</g>
         <g filter="url(#${u}n)">
           <ellipse cx="122" cy="252" rx="52" ry="30" fill="${P.b}"/>
           <ellipse cx="200" cy="244" rx="56" ry="36" fill="${P.c}"/>
           <ellipse cx="280" cy="252" rx="50" ry="28" fill="${P.b}"/>
         </g>
         ${flower(200, 230, 1, P.d, "#e6c27a")}
         <path d="M112 240 l18 -8 M118 246 l20 -4" stroke="${P.a}" stroke-width="4" stroke-linecap="round"/>
         <circle cx="282" cy="240" r="6" fill="#d6b4e0"/><circle cx="292" cy="246" r="5" fill="#d6b4e0"/>`;
      break;
    case "keychain":
      body = shadow(200, 340, 70) +
        `<circle cx="200" cy="82" r="30" fill="none" stroke="#c9a24a" stroke-width="6"/>
         <g fill="none" stroke="#c9a24a" stroke-width="5"><ellipse cx="200" cy="124" rx="7" ry="11"/><ellipse cx="200" cy="146" rx="7" ry="11"/></g>
         <path d="M200 160 C150 230 140 270 150 296 A54 54 0 0 0 250 296 C260 270 250 230 200 160Z" fill="url(#${u}g)" opacity=".94"/>
         <g filter="url(#${u}w)" fill="none" stroke="#fff" opacity=".6"><path d="M160 260 C180 250 220 270 240 256" stroke-width="4"/></g>
         <path d="M200 272 l-22 -22 a30 30 0 0 1 44 0Z" fill="#f6e3cf"/><g stroke="#d7b392" stroke-width="2"><line x1="200" y1="272" x2="186" y2="248"/><line x1="200" y1="272" x2="200" y2="244"/><line x1="200" y1="272" x2="214" y2="248"/></g>
         <circle cx="222" cy="300" r="4" fill="#e6c27a"/><circle cx="176" cy="292" r="3" fill="#e6c27a"/>` +
        gloss("M182 200 C168 222 160 244 160 262 a4 4 0 0 1 -6 0 C156 240 166 220 178 198Z");
      break;
  }
  return { defs, body };
}

/* A single product on a plain (or transparent) background */
function art(kind, palName, bg = "none") {
  const { defs, body } = parts(kind, palName);
  return `<svg viewBox="0 0 400 400" preserveAspectRatio="xMidYMid slice" xmlns="http://www.w3.org/2000/svg" aria-hidden="true">
    <defs>${defs}</defs>${bg !== "none" ? `<rect width="400" height="400" fill="${bg}"/>` : ""}${body}</svg>`;
}

/* Lifestyle "photo" scenes: wall + surface + products */
const SCENES = {
  tileResin:  { wall: ["#c6d6d4", "#e4ecea"], floor: "marble", floorY: 290, light: true, items: [["planter", "chalk", 300, 292, .55], ["tray", "ocean", 190, 395, .82]] },
  tileGypsum: { wall: ["#ddcfbb", "#efe6d9"], floor: "shelf", floorY: 330, light: true, items: [["arch", "sand", 190, 334, .95], ["stones", "sage", 285, 360, .4]] },
  tileGift:   { wall: ["#ebcfc7", "#f6e6e1"], floor: "linen", floorY: 290, items: [["frame", "rose", 260, 296, .62], ["plate", "rose", 200, 400, .74]] },
  mosA:       { wall: ["#a57c55", "#8d6644"], floor: "planks", items: [["coaster", "amethyst", 200, 420, 1.05]] },
  mosB:       { wall: ["#efd3da", "#f7e7ea"], floor: "linen", floorY: 390, light: true, items: [["frame", "rose", 200, 395, 1]] },
  mosC:       { wall: ["#d6dfcc", "#e8eee1"], floor: "marble", floorY: 400, light: true, items: [["planter", "chalk", 200, 405, 1]] },
  mosD:       { wall: ["#31507c", "#476a99"], floor: "denim", items: [["keychain", "ocean", 200, 440, 1.05]] },
  studioA:    { wall: ["#d5d0c7", "#e6e2da"], floor: "wood", floorY: 300, light: true, bottles: true, items: [["coaster", "ocean", 320, 380, .62], ["tray", "shore", 170, 440, .95], ["dish", "terrazzo", 320, 480, .6]] },
  studioB:    { wall: ["#e3dccf", "#efeae1"], floor: "wood", floorY: 400, light: true, items: [["bust", "sand", 200, 420, 1.2]] },
  pillA:      { wall: ["#cfe0de", "#e4ecea"], items: [["tray", "ocean", 200, 380, 1.1]] },
  pillB:      { wall: ["#ddcfbb", "#efe6d9"], items: [["arch", "sand", 200, 380, 1]] },
  pillC:      { wall: ["#ebcfc7", "#f6e6e1"], items: [["plate", "rose", 200, 360, 1.15]] },
};
function scene(name) {
  const S = SCENES[name];
  const id = "sc" + (++uid);
  const W = 400, H = 500, fy = S.floorY ?? H;
  let defs = `<linearGradient id="${id}w" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="${S.wall[0]}"/><stop offset="1" stop-color="${S.wall[1]}"/></linearGradient>
    <filter id="${id}b"><feGaussianBlur stdDeviation="14"/></filter>
    <filter id="${id}t"><feTurbulence type="fractalNoise" baseFrequency=".02 .5" numOctaves="2" seed="${uid % 40}"/><feColorMatrix values="0 0 0 0 0  0 0 0 0 0  0 0 0 0 0  0 0 0 .12 0"/><feComposite in2="SourceGraphic" operator="in"/></filter>`;
  let out = `<rect width="${W}" height="${H}" fill="url(#${id}w)"/>`;
  if (S.light) out += `<g filter="url(#${id}b)" opacity=".5"><polygon points="250,-20 400,-20 400,260 330,320" fill="#fff"/></g>`;
  if (S.floor === "planks" || S.floor === "denim") {
    const col = S.floor === "planks" ? "#000" : "#fff";
    out += `<g stroke="${col}" stroke-opacity="${S.floor === "planks" ? .22 : .18}" stroke-width="${S.floor === "planks" ? 3 : 1.5}" ${S.floor === "denim" ? 'stroke-dasharray="6 5"' : ""}>${[0, 1, 2, 3, 4, 5].map(i => `<line x1="${i * 80 + 40}" y1="0" x2="${i * 80 + 40}" y2="${H}"/>`).join("")}</g>`;
    out += `<rect width="${W}" height="${H}" fill="#fff" filter="url(#${id}t)"/>`;
  } else if (S.floor) {
    const fc = { marble: "#f1efea", linen: "#f6eee8", shelf: "#b8936b", wood: "#c4a17a" }[S.floor];
    out += `<rect y="${fy}" width="${W}" height="${H - fy}" fill="${fc}"/>`;
    if (S.floor === "shelf" || S.floor === "wood") out += `<rect y="${fy}" width="${W}" height="${H - fy}" fill="#fff" filter="url(#${id}t)"/><rect y="${fy}" width="${W}" height="6" fill="#fff" opacity=".25"/>`;
    if (S.floor === "marble") out += `<path d="M0 ${fy + 60} C80 ${fy + 40} 140 ${fy + 90} 220 ${fy + 70} S360 ${fy + 100} 400 ${fy + 80}" stroke="#d8d4cc" stroke-width="2" fill="none"/>`;
    if (S.floor === "linen") out += `<rect y="${fy}" width="${W}" height="${H - fy}" fill="#000" filter="url(#${id}t)" opacity=".5"/>`;
  }
  if (S.bottles) out += `<g><rect x="30" y="210" width="44" height="96" rx="8" fill="#f3f0ea"/><rect x="38" y="196" width="28" height="18" rx="4" fill="#2f8f9d"/><rect x="36" y="244" width="32" height="30" rx="3" fill="#fff"/>
    <rect x="84" y="226" width="40" height="80" rx="8" fill="#ece8e0"/><rect x="91" y="212" width="26" height="18" rx="4" fill="#1d1d1d"/><rect x="90" y="252" width="28" height="26" rx="3" fill="#fff"/>
    <path d="M140 262 h40 l-4 44 h-32Z" fill="#fff" opacity=".8"/><path d="M144 280 h32 l-2 26 h-28Z" fill="#9fd3cf"/></g>`;
  for (const [kind, pal, cx, by, s] of S.items) {
    const p = parts(kind, pal);
    defs += p.defs;
    out += `<g transform="translate(${cx - 200 * s} ${by - 340 * s}) scale(${s})">${p.body}</g>`;
  }
  return `<svg viewBox="0 0 ${W} ${H}" preserveAspectRatio="xMidYMid slice" xmlns="http://www.w3.org/2000/svg" aria-hidden="true"><defs>${defs}</defs>${out}</svg>`;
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

/* ---------- Helpers ---------- */
const $ = (s, el = document) => el.querySelector(s);
const $$ = (s, el = document) => [...el.querySelectorAll(s)];
const taka = n => "৳" + n.toLocaleString("en-IN");
const byId = id => PRODUCTS.find(p => p.id === id);
const catLabel = p => p.id === "shore-tray" ? "Gypsum & resin" : p.cat === "resin" ? "Epoxy resin" : "Gypsum";
const BAG = `<svg viewBox="0 0 24 24"><path d="M5 8h14l-1.2 11.2a1 1 0 0 1-1 .8H7.2a1 1 0 0 1-1-.8Z"/><path d="M9 8V6.5a3 3 0 0 1 6 0V8"/></svg>`;

function toast(msg) {
  const t = $("#toast");
  t.textContent = msg;
  t.classList.add("show");
  clearTimeout(toast.timer);
  toast.timer = setTimeout(() => t.classList.remove("show"), 2300);
}

/* ---------- Product cards ---------- */
function card(p) {
  const badge = p.was ? `<span class="badge badge--sale">Sale</span>`
    : p.badge ? `<span class="badge ${p.badge === "New" ? "badge--new" : ""}"><i></i>${p.badge}</span>` : "";
  const price = p.was ? `<s>${taka(p.was)}</s><b>${taka(p.price)}</b>` : taka(p.price);
  return `<article class="pcard" data-id="${p.id}" tabindex="0" aria-label="${p.name}, ${taka(p.price)}">
    <div class="pcard__media">${badge}<div class="pcard__price">${price}</div>${art(p.art, p.pal)}</div>
    <div class="pcard__foot"><div><h3>${p.name}</h3><p>${catLabel(p)}</p></div><button class="shop-btn" data-add="${p.id}">${BAG}Shop</button></div>
  </article>`;
}

/* ---------- Hero ---------- */
let hi = 0, hv = 0, heroTimer;
function renderHero(animate = true) {
  const h = HERO[hi], p = byId(h.id), pal = h.variants[hv];
  const word = $("#heroWord"), a = $("#heroArt");
  const apply = () => {
    word.textContent = h.word;
    a.innerHTML = art(p.art, pal);
    word.classList.remove("out"); a.classList.remove("out");
  };
  if (animate) { word.classList.add("out"); a.classList.add("out"); setTimeout(apply, 280); } else apply();
  $$("#heroTabs button").forEach((b, i) => { b.classList.toggle("is-active", i === hi); b.setAttribute("aria-selected", i === hi); });
  $("#heroCount").textContent = `${hi + 1} / ${HERO.length}`;
  $("#heroSize").textContent = h.size;
  $("#heroName").textContent = `The ${p.name}.`;
  $("#heroDesc").textContent = p.desc;
  $("#heroPrice").textContent = taka(p.price);
  $("#heroColour").textContent = COLOURS[pal];
  $("#heroSwatches").innerHTML = h.variants.map((v, i) =>
    `<button class="${i === hv ? "is-active" : ""}" data-v="${i}" aria-label="${COLOURS[v]}"><i style="background:linear-gradient(135deg, ${PAL[v].a}, ${PAL[v].b} 55%, ${PAL[v].c})"></i></button>`).join("");
}
function heroGo(i) {
  hi = (i + HERO.length) % HERO.length; hv = 0;
  renderHero();
  restartHeroTimer();
}
function restartHeroTimer() { clearInterval(heroTimer); heroTimer = setInterval(() => heroGo(hi + 1), 7000); }

/* ---------- Spec box (Ocean Tray colours) ---------- */
const SPEC_VARIANTS = ["ocean", "amethyst", "emerald", "sunset"];
let specV = 0;
function renderSpec() {
  $("#specArt").innerHTML = art("tray", SPEC_VARIANTS[specV]);
  $("#specColour").textContent = COLOURS[SPEC_VARIANTS[specV]];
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
try { cart = JSON.parse(localStorage.getItem("tp-cart-v2")) || {}; } catch (e) { cart = {}; }
const saveCart = () => { try { localStorage.setItem("tp-cart-v2", JSON.stringify(cart)); } catch (e) {} };
const keyOf = (id, pal) => `${id}|${pal || byId(id).pal}`;
const cartLines = () => Object.entries(cart).map(([k, q]) => { const [id, pal] = k.split("|"); return { k, q, p: byId(id), pal }; }).filter(l => l.p);
const cartTotal = () => cartLines().reduce((s, l) => s + l.p.price * l.q, 0);

function addToCart(id, qty = 1, pal) {
  const k = keyOf(id, pal);
  cart[k] = (cart[k] || 0) + qty;
  saveCart(); renderCart();
  const c = $("#cartCount");
  c.classList.remove("bump"); void c.offsetWidth; c.classList.add("bump");
  toast(`${byId(id).name} added to your cart`);
}
function setQty(k, q) { if (q <= 0) delete cart[k]; else cart[k] = q; saveCart(); renderCart(); }

function renderCart() {
  const lines = cartLines(), total = cartTotal(), count = lines.reduce((s, l) => s + l.q, 0);
  const c = $("#cartCount");
  c.textContent = count; c.classList.toggle("on", count > 0);
  $("#cartTotal").textContent = taka(total);
  $("#cartItems").innerHTML = lines.length ? lines.map(({ k, q, p, pal }) => `
    <div class="citem">
      ${art(p.art, pal, "#ecebe7")}
      <div><h4>${p.name}</h4><small class="drawer__small">${COLOURS[pal]}</small>
        <div class="qty"><button data-dec="${k}" aria-label="Less">−</button><span>${q}</span><button data-inc="${k}" aria-label="More">+</button></div>
        <button class="citem__rm" data-rem="${k}">Remove</button></div>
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

let qv = { id: null, pal: null, qty: 1 };
function quickView(id, pal) {
  const p = byId(id); if (!p) return;
  qv = { id, pal: pal || p.pal, qty: 1 };
  $("#mArt").innerHTML = art(p.art, qv.pal);
  $("#mCat").textContent = catLabel(p);
  $("#mName").textContent = p.name;
  $("#mPrice").innerHTML = taka(p.price) + (p.was ? `<s>${taka(p.was)}</s>` : "");
  $("#mDesc").textContent = p.desc;
  $("#mSpecs").innerHTML = Object.entries({ Colour: COLOURS[qv.pal], ...p.specs }).map(([k, v]) => `<dt>${k}</dt><dd>${v}</dd>`).join("");
  $("#mQty").textContent = 1;
  $("#mAddPrice").textContent = taka(p.price);
  openModal("modal");
}

const openWhatsApp = text => window.open(`https://wa.me/${WHATSAPP_NUMBER}?text=${encodeURIComponent(text)}`, "_blank", "noopener");

/* ---------- Search ---------- */
function renderSearch(q = "") {
  q = q.trim().toLowerCase();
  const list = PRODUCTS.filter(p => !q || (p.name + " " + catLabel(p) + " " + p.desc).toLowerCase().includes(q));
  $("#searchList").innerHTML = list.length ? list.map(p => `<button class="sitem" data-id="${p.id}">${art(p.art, p.pal, "#ecebe7")}<span>${p.name}<small>${catLabel(p)}</small></span><b>${taka(p.price)}</b></button>`).join("")
    : `<p class="empty">Nothing found for "${q.replace(/[<>&"]/g, "")}".</p>`;
}

/* ---------- Reveal on scroll ---------- */
const io = "IntersectionObserver" in window
  ? new IntersectionObserver(es => es.forEach(e => { if (e.isIntersecting) { e.target.classList.add("in"); io.unobserve(e.target); } }), { threshold: .12 })
  : null;
const observe = () => $$(".reveal:not(.in)").forEach(el => io ? io.observe(el) : el.classList.add("in"));

/* ---------- Start ---------- */
document.addEventListener("DOMContentLoaded", () => {
  // drawings
  $$("[data-scene]").forEach(el => { el.innerHTML = scene(el.dataset.scene); });
  $("#heroArc").innerHTML = ticks(720, 1010, 900, 199, 341, 1.4, 22, "#c4c4bf", [8, 9, 10]);
  $("#heroRuler").innerHTML = ruler();
  $("#panelArc").innerHTML = ticks(300, 300, 290, 0, 358, 4, 18, "rgba(255,255,255,.45)");
  $("#panelArt").innerHTML = art("clock", "ocean");
  $("#specThumbs").innerHTML = SPEC_VARIANTS.map((v, i) => `<button data-sv="${i}" aria-label="${COLOURS[v]}">${art("tray", v, "#ecebe7")}</button>`).join("");
  renderSpec();

  // marquee band
  const band = (texts, icons) => { const one = texts.map((t, i) => `<b>${t}</b><span>${art(icons[i][0], icons[i][1])}</span>`).join(""); return one + one + one + one; };
  $("#bandA").innerHTML = band(["Free delivery over ৳3,000", "Poured by hand in Dhaka", "Cash on delivery"], [["coaster", "sunset"], ["tray", "ocean"], ["arch", "sand"]]);
  $("#bandB").innerHTML = band(["Your names, your colours", "72 hours to cure", "Safe packing, free replacement"], [["plate", "rose"], ["keychain", "emerald"], ["planter", "chalk"]]);

  // hero
  $("#heroTabs").innerHTML = HERO.map((h, i) => `<button role="tab" data-h="${i}">${h.tab}</button>`).join("");
  renderHero(false); restartHeroTimer();
  $("#heroPrev").addEventListener("click", () => heroGo(hi - 1));
  $("#heroNext").addEventListener("click", () => heroGo(hi + 1));
  $("#heroBuy").addEventListener("click", () => addToCart(HERO[hi].id, 1, HERO[hi].variants[hv]));
  $("#heroDetails").addEventListener("click", e => { e.preventDefault(); quickView(HERO[hi].id, HERO[hi].variants[hv]); });
  $("#heroName").addEventListener("click", e => { e.preventDefault(); quickView(HERO[hi].id, HERO[hi].variants[hv]); });

  // product lists
  $("#newCarousel").innerHTML = NEW_IDS.map(id => card(byId(id))).join("");
  $("#bestGrid").innerHTML = BEST_IDS.map(id => card(byId(id))).join("");
  const car = $("#newCarousel");
  const step = () => car.querySelector(".pcard").offsetWidth + 20;
  $("#newPrev").addEventListener("click", () => car.scrollBy({ left: -step(), behavior: "smooth" }));
  $("#newNext").addEventListener("click", () => car.scrollBy({ left: step(), behavior: "smooth" }));

  // collection tiles: hovered tile shows its label
  $$(".tile").forEach(t => t.addEventListener("mouseenter", () => { $$(".tile").forEach(x => x.classList.toggle("is-active", x === t)); }));

  renderCart();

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
  $("#mAdd").addEventListener("click", () => { addToCart(qv.id, qv.qty, qv.pal); closeModals(); });

  // cart + checkout
  $("#cartOpen").addEventListener("click", openDrawer);
  $("#checkout").addEventListener("click", () => {
    const lines = cartLines().map(l => `• ${l.p.name} (${COLOURS[l.pal]}) × ${l.q} = ${taka(l.p.price * l.q)}`);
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

  // mobile menu
  $("#menuBtn").addEventListener("click", () => { $("#mnav").classList.toggle("open"); $("#menuBtn").classList.toggle("open"); });
  $$("#mnav a").forEach(a => a.addEventListener("click", closeMenu));
  function closeMenu() { $("#mnav").classList.remove("open"); $("#menuBtn").classList.remove("open"); }
  window.__closeMenu = closeMenu;

  $("#year").textContent = new Date().getFullYear();
  if (/[?&]grid/.test(location.search)) document.body.insertAdjacentHTML("beforeend", `<div class="grid-guide" aria-hidden="true">${"<i></i>".repeat(12)}</div>`);
  $$(".tile, .pcard, .mosaic__img, .spec, .studio, .band").forEach(el => el.classList.add("reveal"));
  observe();
});
function closeMenu() { window.__closeMenu && window.__closeMenu(); }
