# Tide & Plaster: Resin and Gypsum Shop

An online shop website for handmade epoxy resin and gypsum showpieces. It is plain HTML, CSS and JavaScript, so you don't need to build anything first.

## Open it
Double-click `index.html`, or upload the folder to any static host (Netlify, Vercel, GitHub Pages).

## Features
- Full-screen hero: giant product word, product tabs, tick-mark arc, size ruler and colour swatches
- Two-tone headings, white product cards with a price tab, New arrivals slider, Best sellers grid
- Collection tiles, a coloured feature panel between scenes, a "Craft you can feel" spec box, moving text bands, studio story, dark footer with newsletter
- "All pieces" panel with filters (Resin, Gypsum, Gifts), search, quick-view popup, sale and new badges
- Cart drawer with a free delivery bar (saved in the browser)
- Checkout and custom order form send the order to WhatsApp
- Product pictures are drawn in code (SVG), so you can swap in real photos later
- Works on phone, tablet and desktop

## Edit
In `script.js`:
- `WHATSAPP_NUMBER`: your WhatsApp number (for example `8801XXXXXXXXX`)
- `FREE_DELIVERY`: the order amount for free delivery
- `PRODUCTS`: names, prices, descriptions and details

Phone, email and social links are in the footer of `index.html`.

## Grid
Same grid system as amble.framer.media: 12 columns, 16px gap, no max width. Side margin 36px on desktop (1200px+), 20px on tablet (810-1199px), 16px on phone. Every section uses the same left and right edges as the top menu bar. Add `?grid` to the end of the page address to see the columns.

## Photos
The photos in `images/` are free stock photos from Pexels (pexels.com), used under the Pexels License (free for commercial use, no credit required). Each file is named by its Pexels photo id, so `images/7256634.jpg` is https://www.pexels.com/photo/7256634/.

These photos show other makers' work. Before you start selling, replace them with photos of your own pieces: save your photo into `images/` and change the `img` and `gallery` ids in `PRODUCTS` in `script.js`.
