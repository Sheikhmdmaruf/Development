// Task board: drag a card to another column to change its status (saved straight away).
(function () {
  const board = document.querySelector('[data-board]');
  if (!board) return;
  const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value || '';
  let dragged = null;

  function refreshColumn(col) {
    const n = col.querySelectorAll('.task-card').length;
    col.querySelector('.col-head .n').textContent = n;
    const empty = col.querySelector('.col-empty');
    if (empty) empty.hidden = n > 0;
  }
  function toast(text, ok) {
    const box = document.querySelector('.toasts'); if (!box || !text) return;
    const t = document.createElement('div');
    t.className = 'toast ' + (ok ? 'ok' : 'err'); t.setAttribute('role', ok ? 'status' : 'alert');
    const span = document.createElement('span'); span.textContent = text; t.appendChild(span);
    box.appendChild(t); setTimeout(() => t.remove(), 3500);
  }

  board.addEventListener('dragstart', e => {
    const card = e.target.closest('.task-card'); if (!card) return;
    dragged = card; card.classList.add('dragging');
    e.dataTransfer.effectAllowed = 'move';
    e.dataTransfer.setData('text/plain', card.dataset.task);
  });
  board.addEventListener('dragend', () => {
    dragged?.classList.remove('dragging'); dragged = null;
    board.querySelectorAll('.col.drop').forEach(c => c.classList.remove('drop'));
  });
  board.addEventListener('dragover', e => {
    const col = e.target.closest('.col'); if (!col || !dragged) return;
    e.preventDefault();
    board.querySelectorAll('.col.drop').forEach(c => c !== col && c.classList.remove('drop'));
    col.classList.add('drop');
  });
  board.addEventListener('dragleave', e => {
    const col = e.target.closest('.col');
    if (col && !col.contains(e.relatedTarget)) col.classList.remove('drop');
  });
  board.addEventListener('drop', async e => {
    const col = e.target.closest('.col'); if (!col || !dragged) return;
    e.preventDefault(); col.classList.remove('drop');
    const card = dragged, from = card.closest('.col');
    if (from === col) return;
    // Move it now, undo if the server says no.
    col.insertBefore(card, col.querySelector('.col-empty'));
    refreshColumn(from); refreshColumn(col);
    const body = new FormData();
    body.append('status', col.dataset.status);
    body.append('__RequestVerificationToken', token);
    try {
      const res = await fetch('/tasks/status/' + card.dataset.task, { method: 'POST', body, headers: { Accept: 'application/json' } });
      if (!res.ok) throw new Error();
      const data = await res.json();
      toast(data.message, true);
    } catch {
      from.insertBefore(card, from.querySelector('.col-empty'));
      refreshColumn(from); refreshColumn(col);
      toast("Couldn't move the task. Please try again.", false);
    }
  });
})();
