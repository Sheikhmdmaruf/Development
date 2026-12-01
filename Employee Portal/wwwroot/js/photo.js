// Profile photo: pick any photo (a 10 MB phone picture is fine), see it at once, then save.
// The browser crops it to a square and shrinks it to 640 × 640 before uploading (about 100 KB),
// so uploads are quick and never too big for the server.
(function () {
  const form = document.querySelector('[data-photo-form]');
  if (!form) return;
  const input = form.querySelector('input[type=file]');
  const actions = form.querySelector('[data-photo-actions]');
  const pick = form.querySelector('[data-photo-pick]');
  const msg = form.querySelector('[data-photo-msg]');
  const avatar = document.querySelector('[data-photo-preview]');
  const original = avatar ? avatar.innerHTML : '';
  const SIZE = 640, MAX_RAW = 15 * 1024 * 1024;
  let blob = null;

  const say = (text, bad) => { msg.textContent = text; msg.style.color = bad ? 'var(--danger)' : ''; };
  const reset = () => {
    blob = null; input.value = ''; actions.hidden = true; pick.hidden = false;
    if (avatar) avatar.innerHTML = original;
  };

  function load(file) {
    return new Promise((resolve, reject) => {
      const url = URL.createObjectURL(file);
      const img = new Image();
      img.onload = () => { URL.revokeObjectURL(url); resolve(img); };
      img.onerror = () => { URL.revokeObjectURL(url); reject(new Error('decode')); };
      img.src = url;
    });
  }

  input.addEventListener('change', async () => {
    const file = input.files && input.files[0];
    if (!file) return;
    say('Preparing your photo…');
    try {
      const img = await load(file);
      // Centre square crop ("cover"), then shrink.
      const side = Math.min(img.naturalWidth, img.naturalHeight);
      const sx = (img.naturalWidth - side) / 2, sy = (img.naturalHeight - side) / 2;
      const out = Math.min(SIZE, side);
      const canvas = document.createElement('canvas');
      canvas.width = canvas.height = out;
      const ctx = canvas.getContext('2d');
      ctx.fillStyle = '#fff'; ctx.fillRect(0, 0, out, out); // transparent PNGs get a white background
      ctx.imageSmoothingQuality = 'high';
      ctx.drawImage(img, sx, sy, side, side, 0, 0, out, out);
      blob = await new Promise(r => canvas.toBlob(r, 'image/jpeg', 0.9));
      if (!blob) throw new Error('encode');
      if (avatar) avatar.innerHTML = '<span class="emp-av lg"><img alt="New photo preview" src="' + canvas.toDataURL('image/jpeg', 0.8) + '"></span>';
      actions.hidden = false; pick.hidden = true;
      say('This is how it will look. Click Save photo to keep it.');
    } catch {
      // The browser can't open this file (for example an iPhone HEIC photo on Windows).
      blob = null;
      if (/\.(jpe?g|jfif|png|webp)$/i.test(file.name) && file.size <= MAX_RAW) {
        actions.hidden = false; pick.hidden = true;
        say('Preview not available for this file, but you can still save it.');
      } else {
        reset();
        say(/\.hei[cf]$/i.test(file.name)
          ? 'iPhone HEIC photos can\'t be opened here. On the iPhone, choose "Most Compatible" in Settings → Camera → Formats, or send the photo to yourself as JPG first.'
          : 'This file can\'t be used. Please choose a JPG, PNG or WebP photo.', true);
      }
    }
  });

  form.querySelector('[data-photo-cancel]').addEventListener('click', () => { reset(); say(''); });

  form.addEventListener('submit', async e => {
    if (!blob) {
      // No resized copy (preview failed): send the original file the normal way.
      const f = input.files && input.files[0];
      if (f && f.size > MAX_RAW) { e.preventDefault(); say('That photo is too big (over 15 MB). Please choose a smaller one.', true); }
      return;
    }
    e.preventDefault();
    const save = form.querySelector('[data-photo-save]');
    save.disabled = true; save.textContent = 'Saving…';
    const body = new FormData();
    body.append('__RequestVerificationToken', form.querySelector('input[name="__RequestVerificationToken"]').value);
    body.append('photo', blob, 'photo.jpg');
    try {
      // redirect: 'manual' so the "Photo updated" message is still there when the page reloads below.
      const res = await fetch(form.action, { method: 'POST', body, credentials: 'same-origin', redirect: 'manual' });
      if (!(res.ok || res.type === 'opaqueredirect')) throw new Error(res.status);
      window.location.href = '/profile'; // shows the saved photo and the "Photo updated" message
    } catch {
      save.disabled = false; save.textContent = 'Save photo';
      say('The photo couldn\'t be saved. Check your connection and try again.', true);
    }
  });
})();
