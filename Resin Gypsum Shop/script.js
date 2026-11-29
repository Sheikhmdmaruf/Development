/* ===========================================================
   Tide & Plaster — shop script
   Edit PRODUCTS, WHATSAPP_NUMBER and FREE_DELIVERY below.
   =========================================================== */

const WHATSAPP_NUMBER = "8801700000000"; // your WhatsApp number, country code first, no "+"
const FREE_DELIVERY = 3000;             // free delivery in Dhaka above this amount (৳)

const PRODUCTS = [
  { id: "ocean-tray", name: "Ocean Wave Tray", cat: "resin", gift: true, price: 2450, badge: "Best seller", art: "tray", pal: "ocean", colour: "Ocean blue",
    desc: "A serving tray with layered resin waves and a white foam edge, just like the sea at Cox's Bazar.",
    specs: { Size: "35 × 22 cm", Weight: "900 g", Material: "Epoxy resin", Finish: "High gloss" } },
  { id: "geode-coasters", name: "Geode Coaster Set", cat: "resin", gift: true, price: 1650, badge: "New", art: "coaster", pal: "amethyst", colour: "Amethyst & gold",
    desc: "Four geode-style coasters with crushed crystal centres and a hand-painted gold edge.",
    specs: { Size: "10 cm each", Pieces: "Set of 4", Material: "Epoxy resin, glass crystals", Finish: "Gloss, gold leaf" } },
  { id: "petal-frame", name: "Petal Keepsake Frame", cat: "resin", gift: true, price: 1950, art: "frame", pal: "rose", colour: "Blush",
    desc: "Real dried flowers set in a clear resin block. Send us your wedding flowers and we'll keep them forever.",
    specs: { Size: "15 × 20 cm", Weight: "650 g", Material: "Epoxy resin, dried flowers", Finish: "Crystal clear" } },
  { id: "river-clock", name: "River Wall Clock", cat: "resin", price: 3800, badge: "Best seller", art: "clock", pal: "ocean", colour: "Mango wood & teal",
    desc: "Mango wood split by a deep teal resin river, with a silent sweep movement.",
    specs: { Size: "30 cm round", Weight: "1.4 kg", Material: "Mango wood, epoxy resin", Movement: "Silent sweep" } },
  { id: "name-plate", name: "Custom Name Plate", cat: "resin", gift: true, price: 1450, art: "plate", pal: "rose", colour: "Your choice",
    desc: "Your name or family name in raised letters with flower details. Choose any colour you like.",
    specs: { Size: "30 × 12 cm", Lettering: "Up to 12 letters", Material: "Epoxy resin", Ready: "5 to 7 days" } },
  { id: "shell-keychain", name: "Shell Drop Keychain", cat: "resin", gift: true, price: 350, badge: "New", art: "keychain", pal: "ocean", colour: "Sea glass",
    desc: "A small resin drop holding a real seashell and a little gold flake. A sweet small gift.",
    specs: { Size: "5 cm drop", Ring: "Gold-tone steel", Material: "Epoxy resin, shell", Finish: "Gloss" } },
  { id: "ribbed-planter", name: "Ribbed Planter", cat: "gypsum", price: 950, art: "planter", pal: "chalk", colour: "Chalk white",
    desc: "A ribbed gypsum pot for succulents and small plants. Sealed inside, with a cork drip pad underneath.",
    specs: { Size: "12 cm tall", Weight: "700 g", Material: "Art-grade gypsum", Finish: "Matte, sealed" } },
  { id: "arch-candle", name: "Arch Candle Holder", cat: "gypsum", gift: true, price: 750, badge: "New", art: "arch", pal: "sand", colour: "Sand",
    desc: "A soft arch that frames a tea-light. Looks lovely in a row of three on a shelf.",
    specs: { Size: "14 × 10 cm", Weight: "450 g", Material: "Gypsum", Fits: "Standard tea-light" } },
  { id: "terrazzo-dish", name: "Terrazzo Trinket Dish", cat: "gypsum", gift: true, price: 650, was: 850, art: "dish", pal: "terrazzo", colour: "Terrazzo",
    desc: "A small dish with colourful terrazzo chips for rings, keys and earrings.",
    specs: { Size: "13 cm", Weight: "300 g", Material: "Gypsum, pigment chips", Finish: "Sanded, sealed" } },
  { id: "calm-bust", name: "Calm Face Sculpture", cat: "gypsum", price: 1850, badge: "Best seller", art: "bust", pal: "sand", colour: "Stone",
    desc: "A peaceful face with closed eyes, cast in gypsum and left with a soft stone texture.",
    specs: { Size: "20 cm tall", Weight: "1.1 kg", Material: "Gypsum", Finish: "Stone matte" } },
  { id: "aroma-stones", name: "Aroma Stone Set", cat: "gypsum", gift: true, price: 550, was: 700, art: "stones", pal: "sage", colour: "Sage",
    desc: "Three porous stones with dried flowers on top. Add a few drops of oil for a gentle scent.",
    specs: { Pieces: "Set of 3", Size: "6 cm each", Material: "Gypsum, dried flowers", Includes: "Bamboo tray" } },
  { id: "shore-tray", name: "Shoreline Duo Tray", cat: "gypsum", gift: true, price: 2150, art: "tray", pal: "shore", colour: "Chalk & sea",
    desc: "A gypsum tray with a glassy resin shore poured along one side. Both our materials in one piece.",
    specs: { Size: "28 × 18 cm", Weight: "1 kg", Material: "Gypsum, epoxy resin", Finish: "Matte & gloss" } },
];

const HERO_IDS = ["ocean-tray", "calm-bust", "geode-coasters", "arch-candle", "river-clock"];
const NEW_IDS = ["geode-coasters", "arch-candle", "shell-keychain", "terrazzo-dish", "aroma-stones", "shore-tray"];

/* ---------- Colour palettes for the drawings ---------- */
const PAL = {
  ocean:    { bg: "#e4eced", a: "#0f4c5c", b: "#2f8f9d", c: "#9fd3cf", d: "#f4f0ea", wood: "#8a5a36" },
  amethyst: { bg: "#ece6ef", a: "#3b2357", b: "#7a4f9a", c: "#d9b8f0", d: "#e6c27a" },
  rose:     { bg: "#f3e6e1", a: "#a24d5c", b: "#e39aa4", c: "#fbe3df", d: "#c9a27e" },
  chalk:    { bg: "#e6e0d6", a: "#c9c0b2", b: "#f7f4ee", c: "#ece6dc", d: "#7f9a6e" },
  sand:     { bg: "#ddd0bf", a: "#b7a189", b: "#efe5d7", c: "#e2d5c4", d: "#f2b14a" },
  terrazzo: { bg: "#efe1d4", a: "#c9b8a6", b: "#f6efe6", c: "#d97b5a", d: "#3f6f6b" },
  sage:     { bg: "#e1e6dc", a: "#a9b59e", b: "#eef0e8", c: "#d6dccd", d: "#c46b7a" },
  shore:    { bg: "#e6e2da", a: "#cfc6b8", b: "#f6f3ed", c: "#2f8f9d", d: "#0f4c5c" },
};

/* ---------- SVG drawings (no photos needed) ---------- */
let svgCount = 0;
function art(kind, palName) {
  const P = PAL[palName] || PAL.ocean;
  const u = "s" + (++svgCount);
  const defs = `
    <linearGradient id="${u}g" x1="0" y1="0" x2="1" y2="1">
      <stop offset="0" stop-color="${P.a}"/><stop offset=".55" stop-color="${P.b}"/><stop offset="1" stop-color="${P.c}"/>
    </linearGradient>
    <radialGradient id="${u}r" cx=".5" cy=".5" r=".6">
      <stop offset="0" stop-color="${P.c}"/><stop offset=".45" stop-color="${P.b}"/><stop offset="1" stop-color="${P.a}"/>
    </radialGradient>
    <filter id="${u}n" x="0" y="0" width="100%" height="100%">
      <feTurbulence type="fractalNoise" baseFrequency=".9" numOctaves="2" seed="${svgCount}" result="t"/>
      <feColorMatrix in="t" type="matrix" values="0 0 0 0 .35  0 0 0 0 .3  0 0 0 0 .25  0 0 0 .22 0" result="m"/>
      <feComposite in="m" in2="SourceGraphic" operator="in" result="c"/>
      <feMerge><feMergeNode in="SourceGraphic"/><feMergeNode in="c"/></feMerge>
    </filter>
    <filter id="${u}w" x="-10%" y="-10%" width="120%" height="120%">
      <feTurbulence type="fractalNoise" baseFrequency=".018" numOctaves="2" seed="${svgCount + 4}" result="t"/>
      <feDisplacementMap in="SourceGraphic" in2="t" scale="34"/>
    </filter>
    <filter id="${u}s" x="-30%" y="-30%" width="160%" height="160%"><feGaussianBlur stdDeviation="10"/></filter>`;
  const shadow = (cx, cy, rx, ry = 16) => `<ellipse cx="${cx}" cy="${cy}" rx="${rx}" ry="${ry}" fill="#000" opacity=".16" filter="url(#${u}s)"/>`;
  const gloss = (d) => `<path d="${d}" fill="#fff" opacity=".22"/>`;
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
        `<rect x="108" y="66" width="184" height="256" rx="12" fill="${P.c}" opacity=".75"/>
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
           <g stroke="#6b4226" stroke-width="2" fill="none" opacity=".5">${[0, 1, 2, 3, 4, 5, 6, 7].map(i => `<path d="M60 ${80 + i * 36} C140 ${70 + i * 36} 260 ${96 + i * 36} 340 ${82 + i * 36}"/>`).join("")}</g>
           <path d="M150 60 C120 140 200 180 170 250 C150 300 190 330 210 340 H280 C250 300 230 270 250 220 C270 160 210 120 230 60Z" fill="url(#${u}g)"/>
           <g filter="url(#${u}w)" stroke="#fff" fill="none" opacity=".55"><path d="M190 80 C170 150 230 180 205 250 C190 290 220 320 240 340" stroke-width="3"/></g>
         </g>
         <circle cx="200" cy="200" r="134" fill="none" stroke="#5a3a22" stroke-width="5"/>
         ${Array.from({ length: 12 }, (_, i) => { const t = i * Math.PI / 6; return `<circle cx="${200 + Math.sin(t) * 112}" cy="${200 - Math.cos(t) * 112}" r="${i % 3 ? 2.5 : 5}" fill="#f4e6c8"/>`; }).join("")}
         <line x1="200" y1="200" x2="200" y2="128" stroke="#f4e6c8" stroke-width="6" stroke-linecap="round"/>
         <line x1="200" y1="200" x2="256" y2="224" stroke="#f4e6c8" stroke-width="4" stroke-linecap="round"/>
         <circle cx="200" cy="200" r="8" fill="#f4e6c8"/>`;
      break;
    case "plate":
      body = shadow(200, 290, 140) +
        `<rect x="58" y="146" width="284" height="124" rx="62" fill="url(#${u}g)"/>
         <g filter="url(#${u}w)" fill="none" stroke="#fff" opacity=".35"><path d="M70 190 C140 170 220 220 330 186" stroke-width="5"/></g>
         <text x="200" y="226" text-anchor="middle" font-family="Fraunces, Georgia, serif" font-style="italic" font-size="54" fill="#fff">Ayaan</text>
         <g transform="translate(94 186)">${[0, 72, 144, 216, 288].map(r => `<ellipse rx="7" ry="13" cy="-10" fill="${P.c}" transform="rotate(${r})"/>`).join("")}<circle r="5" fill="${P.d}"/></g>
         <g transform="translate(312 236) scale(.7)">${[0, 72, 144, 216, 288].map(r => `<ellipse rx="7" ry="13" cy="-10" fill="${P.c}" transform="rotate(${r})"/>`).join("")}<circle r="5" fill="${P.d}"/></g>` +
        gloss("M100 156 h150 a4 4 0 0 1 0 6 h-150 a40 40 0 0 0 -30 14 a4 4 0 0 1 -6 -4 a46 46 0 0 1 36 -16Z");
      break;
    case "planter":
      body = shadow(200, 336, 100) +
        `<g fill="${P.d}"><path d="M200 172 C170 120 150 100 128 92 C140 120 160 150 200 172Z"/><path d="M204 172 C214 110 240 84 268 78 C256 110 236 150 204 172Z"/><path d="M198 170 C200 120 196 90 186 60 C214 92 214 140 198 170Z" opacity=".85"/><path d="M200 172 C240 140 280 140 300 150 C270 170 236 178 200 172Z" opacity=".75"/></g>
         <g filter="url(#${u}n)">
           <path d="M118 168 H282 L262 320 Q260 334 246 334 H154 Q140 334 138 320Z" fill="${P.b}"/>
           <g stroke="${P.a}" stroke-width="3" opacity=".55">${[0, 1, 2, 3, 4, 5, 6, 7, 8].map(i => { const x1 = 136 + i * 16, x2 = 150 + i * 12.5; return `<line x1="${x1}" y1="186" x2="${x2}" y2="326"/>`; }).join("")}</g>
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
        const x = 200 + Math.cos(ang) * rr * 104, y = 236 + Math.sin(ang) * rr * 44;
        const col = [P.c, P.d, "#e6c27a", P.a][Math.floor(rnd() * 4)];
        const s = 4 + rnd() * 7;
        return `<polygon points="${x},${y - s} ${x + s},${y + s * .4} ${x - s * .8},${y + s * .6}" fill="${col}" transform="rotate(${Math.floor(rnd() * 360)} ${x} ${y})"/>`;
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
         <g transform="translate(200 230)">${[0, 72, 144, 216, 288].map(r => `<ellipse rx="7" ry="12" cy="-9" fill="${P.d}" transform="rotate(${r})"/>`).join("")}<circle r="5" fill="#e6c27a"/></g>
         <path d="M112 240 l18 -8 M118 246 l20 -4" stroke="${P.a}" stroke-width="4" stroke-linecap="round"/>
         <circle cx="282" cy="240" r="6" fill="#d6b4e0"/><circle cx="292" cy="246" r="5" fill="#d6b4e0"/>`;
      break;
    case "keychain":
      body = shadow(200, 340, 70) +
        `<circle cx="200" cy="82" r="30" fill="none" stroke="#c9a24a" stroke-width="6"/>
         <g fill="none" stroke="#c9a24a" stroke-width="5"><ellipse cx="200" cy="124" rx="7" ry="11"/><ellipse cx="200" cy="146" rx="7" ry="11"/></g>
         <path d="M200 160 C150 230 140 270 150 296 A54 54 0 0 0 250 296 C260 270 250 230 200 160Z" fill="url(#${u}g)" opacity=".92"/>
         <g filter="url(#${u}w)" fill="none" stroke="#fff" opacity=".6"><path d="M160 260 C180 250 220 270 240 256" stroke-width="4"/></g>
         <path d="M200 272 l-22 -22 a30 30 0 0 1 44 0Z" fill="#f6e3cf"/><g stroke="#d7b392" stroke-width="2"><line x1="200" y1="272" x2="186" y2="248"/><line x1="200" y1="272" x2="200" y2="244"/><line x1="200" y1="272" x2="214" y2="248"/></g>
         <circle cx="222" cy="300" r="4" fill="#e6c27a"/><circle cx="176" cy="292" r="3" fill="#e6c27a"/>` +
        gloss("M182 200 C168 222 160 244 160 262 a4 4 0 0 1 -6 0 C156 240 166 220 178 198Z");
      break;
  }

  return `<svg viewBox="0 0 400 400" preserveAspectRatio="xMidYMid slice" xmlns="http://www.w3.org/2000/svg" role="img" aria-hidden="true">
    <defs>${defs}</defs>
    <rect width="400" height="400" fill="${P.bg}"/>
    <circle cx="320" cy="80" r="120" fill="#fff" opacity=".25"/>
    ${body}
  </svg>`;
}

/* ---------- Helpers ---------- */
const $ = (s, el = document) => el.querySelector(s);
const $$ = (s, el = document) => [...el.querySelectorAll(s)];
const taka = n => "৳" + n.toLocaleString("en-IN");
const byId = id => PRODUCTS.find(p => p.id === id);

function toast(msg) {
  const t = $("#toast");
  t.textContent = msg;
  t.classList.add("show");
  clearTimeout(toast.timer);
  toast.timer = setTimeout(() => t.classList.remove("show"), 2200);
}

/* ---------- Product cards ---------- */
function badgeHtml(p) {
  if (p.was) return `<span class="badge badge--sale">Sale</span>`;
  if (p.badge === "New") return `<span class="badge badge--new">New</span>`;
  if (p.badge) return `<span class="badge">${p.badge}</span>`;
  return "";
}
function cardHtml(p) {
  return `<article class="card reveal" data-id="${p.id}" tabindex="0" aria-label="${p.name}">
    <div class="card__img">${art(p.art, p.pal)}${badgeHtml(p)}<button class="card__add" data-add="${p.id}">Add +</button></div>
    <div class="card__info">
      <div><h3>${p.name}</h3><p>${p.colour}</p></div>
      <div class="price">${taka(p.price)}${p.was ? `<s>${taka(p.was)}</s>` : ""}</div>
    </div>
  </article>`;
}

function renderNew() {
  $("#newRail").innerHTML = NEW_IDS.map(id => cardHtml(byId(id))).join("");
}

let currentFilter = "all";
function renderShop() {
  const list = PRODUCTS.filter(p => currentFilter === "all" || (currentFilter === "gift" ? p.gift : p.cat === currentFilter));
  $("#shopGrid").innerHTML = list.map(cardHtml).join("");
  $("#shopCount").textContent = `${list.length} handmade piece${list.length === 1 ? "" : "s"}`;
  $$("#filters .chip").forEach(c => c.classList.toggle("is-active", c.dataset.filter === currentFilter));
  observeReveal();
}

/* ---------- Hero carousel ---------- */
let heroIndex = 0, heroTimer;
function renderHero() {
  const p = byId(HERO_IDS[heroIndex]);
  $("#heroArt").innerHTML = art(p.art, p.pal);
  $("#heroIndex").textContent = `${heroIndex + 1} / ${HERO_IDS.length}`;
  $("#heroTag").textContent = p.colour;
  $("#heroName").textContent = p.name;
  $("#heroDesc").textContent = p.desc;
  $("#heroPrice").textContent = taka(p.price);
  $$("#heroDots button").forEach((d, i) => d.classList.toggle("is-active", i === heroIndex));
}
function heroGo(i) {
  heroIndex = (i + HERO_IDS.length) % HERO_IDS.length;
  renderHero();
  clearInterval(heroTimer);
  heroTimer = setInterval(() => heroGo(heroIndex + 1), 6000);
}

/* ---------- Cart (saved in this browser) ---------- */
let cart = {};
try { cart = JSON.parse(localStorage.getItem("tp-cart")) || {}; } catch (e) { cart = {}; }
function saveCart() { try { localStorage.setItem("tp-cart", JSON.stringify(cart)); } catch (e) {} }

function addToCart(id, qty = 1) {
  cart[id] = (cart[id] || 0) + qty;
  saveCart();
  renderCart();
  const c = $("#cartCount");
  c.classList.remove("bump"); void c.offsetWidth; c.classList.add("bump");
  toast(`${byId(id).name} added to cart`);
}
function setQty(id, qty) {
  if (qty <= 0) delete cart[id]; else cart[id] = qty;
  saveCart();
  renderCart();
}
function cartTotal() {
  return Object.entries(cart).reduce((s, [id, q]) => s + (byId(id)?.price || 0) * q, 0);
}
function renderCart() {
  const entries = Object.entries(cart).filter(([id]) => byId(id));
  const count = entries.reduce((s, [, q]) => s + q, 0);
  const total = cartTotal();
  $("#cartCount").textContent = count;
  $("#cartTotal").textContent = taka(total);
  $("#cartItems").innerHTML = entries.length
    ? entries.map(([id, q]) => {
        const p = byId(id);
        return `<div class="citem">
          <div class="citem__img">${art(p.art, p.pal)}</div>
          <div><h4>${p.name}</h4><div class="qty"><button data-dec="${id}" aria-label="Less">−</button><span>${q}</span><button data-inc="${id}" aria-label="More">+</button></div><button class="citem__remove" data-rem="${id}">Remove</button></div>
          <strong>${taka(p.price * q)}</strong>
        </div>`;
      }).join("")
    : `<div class="empty">Your cart is empty.<br>Find something lovely below.</div>`;
  const left = FREE_DELIVERY - total;
  $("#shipMsg").textContent = left > 0 ? `Add ${taka(left)} more for free delivery in Dhaka` : "You've unlocked free delivery in Dhaka 🎉";
  $("#shipFill").style.width = Math.min(100, (total / FREE_DELIVERY) * 100) + "%";
  $("#checkout").disabled = !entries.length;
  $("#checkout").style.opacity = entries.length ? 1 : .5;
}

function openDrawer() { $("#drawer").classList.add("open"); $("#drawer").setAttribute("aria-hidden", "false"); document.body.classList.add("lock"); }
function closeDrawer() { $("#drawer").classList.remove("open"); $("#drawer").setAttribute("aria-hidden", "true"); document.body.classList.remove("lock"); }

function openWhatsApp(text) {
  window.open(`https://wa.me/${WHATSAPP_NUMBER}?text=${encodeURIComponent(text)}`, "_blank", "noopener");
}

/* ---------- Quick view ---------- */
let modalId = null, modalQty = 1;
function openModal(id) {
  const p = byId(id);
  if (!p) return;
  modalId = id; modalQty = 1;
  $("#mArt").innerHTML = art(p.art, p.pal);
  $("#mCat").textContent = p.cat === "resin" ? "Epoxy resin" : "Gypsum";
  $("#mName").textContent = p.name;
  $("#mPrice").innerHTML = taka(p.price) + (p.was ? `<s>${taka(p.was)}</s>` : "");
  $("#mDesc").textContent = p.desc;
  $("#mSpecs").innerHTML = Object.entries({ Colour: p.colour, ...p.specs }).map(([k, v]) => `<dt>${k}</dt><dd>${v}</dd>`).join("");
  $("#mQty").textContent = 1;
  $("#modal").classList.add("open");
  $("#modal").setAttribute("aria-hidden", "false");
  document.body.classList.add("lock");
}
function closeModal() {
  $("#modal").classList.remove("open");
  $("#modal").setAttribute("aria-hidden", "true");
  if (!$("#drawer").classList.contains("open")) document.body.classList.remove("lock");
}

/* ---------- Reveal on scroll ---------- */
const io = "IntersectionObserver" in window
  ? new IntersectionObserver(es => es.forEach(e => { if (e.isIntersecting) { e.target.classList.add("in"); io.unobserve(e.target); } }), { threshold: .12 })
  : null;
function observeReveal() {
  $$(".reveal:not(.in)").forEach(el => io ? io.observe(el) : el.classList.add("in"));
}

/* ---------- Wire everything up ---------- */
document.addEventListener("DOMContentLoaded", () => {
  // Static drawings
  $$("[data-art]").forEach(el => { el.innerHTML = art(el.dataset.art, el.dataset.pal); });
  $$(".collection, .feat, .feature__text, .story__text, .story__imgs figure, .custom > *").forEach(el => el.classList.add("reveal"));

  // Hero
  $("#heroDots").innerHTML = HERO_IDS.map((_, i) => `<button aria-label="Show item ${i + 1}"></button>`).join("");
  $$("#heroDots button").forEach((d, i) => d.addEventListener("click", () => heroGo(i)));
  $("#heroPrev").addEventListener("click", () => heroGo(heroIndex - 1));
  $("#heroNext").addEventListener("click", () => heroGo(heroIndex + 1));
  $("#heroBuy").addEventListener("click", () => addToCart(HERO_IDS[heroIndex]));
  $("#heroDetails").addEventListener("click", () => openModal(HERO_IDS[heroIndex]));
  heroGo(0);

  renderNew();
  renderShop();
  renderCart();

  // Clicks anywhere: add buttons, cards, filters
  document.addEventListener("click", e => {
    const add = e.target.closest("[data-add]");
    if (add) { e.stopPropagation(); addToCart(add.dataset.add); return; }
    const quick = e.target.closest("[data-quick]");
    if (quick) { openModal(quick.dataset.quick); return; }
    const card = e.target.closest(".card");
    if (card) { openModal(card.dataset.id); return; }
    const filt = e.target.closest("[data-filter]");
    if (filt) { currentFilter = filt.dataset.filter; renderShop(); closeMenu(); }
    const inc = e.target.closest("[data-inc]"); if (inc) setQty(inc.dataset.inc, cart[inc.dataset.inc] + 1);
    const dec = e.target.closest("[data-dec]"); if (dec) setQty(dec.dataset.dec, cart[dec.dataset.dec] - 1);
    const rem = e.target.closest("[data-rem]"); if (rem) setQty(rem.dataset.rem, 0);
    if (e.target.closest("[data-close]")) closeModal();
    if (e.target.closest("[data-dclose]")) closeDrawer();
  });
  document.addEventListener("keydown", e => {
    if (e.key === "Escape") { closeModal(); closeDrawer(); }
    if (e.key === "Enter" && e.target.classList.contains("card")) openModal(e.target.dataset.id);
  });

  // Modal qty + add
  $("#mPlus").addEventListener("click", () => { $("#mQty").textContent = ++modalQty; });
  $("#mMinus").addEventListener("click", () => { modalQty = Math.max(1, modalQty - 1); $("#mQty").textContent = modalQty; });
  $("#mAdd").addEventListener("click", () => { addToCart(modalId, modalQty); closeModal(); });

  // Cart drawer
  $("#cartOpen").addEventListener("click", openDrawer);
  $("#checkout").addEventListener("click", () => {
    const lines = Object.entries(cart).map(([id, q]) => `• ${byId(id).name} × ${q} = ${taka(byId(id).price * q)}`);
    openWhatsApp(`Hello Tide & Plaster! I'd like to order:\n${lines.join("\n")}\n\nSubtotal: ${taka(cartTotal())}\n\nName:\nAddress:\nPhone:`);
  });

  // Custom order form
  $("#customForm").addEventListener("submit", e => {
    e.preventDefault();
    const f = new FormData(e.target);
    openWhatsApp(`Hello Tide & Plaster! Custom order request:\nName: ${f.get("name")}\nPhone: ${f.get("phone")}\nItem: ${f.get("type")}\nDetails: ${f.get("notes") || "-"}`);
    toast("Opening WhatsApp…");
    e.target.reset();
  });

  // Footer help links open the matching FAQ
  $$(".faq-link").forEach(a => a.addEventListener("click", () => { const d = $(a.getAttribute("href")); if (d) d.open = true; }));

  // Mobile menu
  $("#menuBtn").addEventListener("click", () => { $("#nav").classList.toggle("open"); $("#menuBtn").classList.toggle("open"); });
  function closeMenu() { $("#nav").classList.remove("open"); $("#menuBtn").classList.remove("open"); }
  $$("#nav a").forEach(a => a.addEventListener("click", closeMenu));

  $("#year").textContent = new Date().getFullYear();
  observeReveal();
});
