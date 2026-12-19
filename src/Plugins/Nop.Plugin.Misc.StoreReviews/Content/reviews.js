/* Reviews: the helpful button without leaving the page, and the letter count. The server decides who may like what. */
document.addEventListener('DOMContentLoaded', function () {
  var list = document.getElementById('yr-list');
  if (!list) return;

  list.addEventListener('submit', function (e) {
    var form = e.target.closest('.yr-like-form');
    if (!form) return;
    e.preventDefault();
    var button = form.querySelector('button'), error = form.querySelector('.yr-error');
    if (form.dataset.busy) return;
    var body = new FormData(form);
    body.set('on', button.value);
    form.dataset.busy = '1'; error.textContent = '';
    fetch(form.action, { method: 'POST', body: body, credentials: 'same-origin', headers: { 'X-Requested-With': 'XMLHttpRequest' } })
      .then(function (r) { return r.json().catch(function () { return {}; }).then(function (data) { if (!r.ok || !('count' in data)) throw data; return data; }); })
      .then(function (data) {
        button.setAttribute('aria-pressed', data.on);
        button.value = !data.on;
        button.querySelector('b').textContent = data.count;
      })
      .catch(function (data) { error.textContent = data && data.error || list.dataset.failed; })
      .finally(function () { delete form.dataset.busy; });
  });

  var form = document.getElementById('yr-form');
  if (!form) return;
  var text = document.getElementById('yr-text'), count = document.getElementById('yr-count'), send = form.querySelector('[type=submit]');
  var show = function () { count.textContent = text.value.length + ' / ' + text.maxLength; };
  text.addEventListener('input', show); show();
  // one press sends one review
  form.addEventListener('submit', function () { setTimeout(function () { send.disabled = true; }); });
  window.addEventListener('pageshow', function () { send.disabled = false; });
});
