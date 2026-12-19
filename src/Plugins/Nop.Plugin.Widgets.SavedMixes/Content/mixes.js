/* My mixes: choosing snacks and quantities in place. The server has the last word on prices, stock and what is saved. */
document.addEventListener('DOMContentLoaded', function () {
  'use strict';
  function $(sel, root) { return (root || document).querySelector(sel); }
  function all(sel, root) { return Array.from((root || document).querySelectorAll(sel)); }
  function ajax(url, options) {
    return fetch(url, Object.assign({ headers: { 'X-Requested-With': 'XMLHttpRequest' }, credentials: 'same-origin' }, options))
      .then(function (r) { if (!r.ok) throw r; return r; });
  }

  // ---- add to cart, from a saved mix or the one on screen
  function addToCart(form, button, box, name) {
    if (button.disabled) return;
    var result = $('.ym-result', box), failed = $('[data-failed]').dataset.failed;
    button.disabled = true; result.replaceChildren();
    ajax(button.getAttribute('formaction') || form.action, { method: 'POST', body: new FormData(form) }).then(function (r) { return r.json(); }).then(function (data) {
      button.disabled = false;
      if (data.notes.length) {
        var p = document.createElement('p'), ul = document.createElement('ul');
        p.textContent = result.dataset.title;
        data.notes.forEach(function (note) { var li = document.createElement('li'); li.textContent = note; ul.append(li); });
        result.append(p, ul);
      }
      if (!data.success) return;
      var cart = window.AjaxCart, jq = window.jQuery;
      if (cart && jq) {
        jq(cart.topcartselector).html(data.updatetopcartsectionhtml);
        if (data.updateflyoutcartsectionhtml) jq(cart.flyoutcartselector).replaceWith(data.updateflyoutcartsectionhtml);
      }
      document.dispatchEvent(new CustomEvent('yt:added', { detail: {
        response: data, button: button,
        product: { img: $('.ym-row:not(.is-off) img, .ym-thumbs span:not(.is-off) img', box), name: name, price: data.total, qty: 1 }
      } }));
    }).catch(function () { button.disabled = false; result.textContent = failed; });
  }

  all('.ym-saved').forEach(function (card) {
    $('.ym-add-form', card).addEventListener('submit', function (e) { e.preventDefault(); addToCart(this, $('.ym-cart', card), card, $('h2', card).textContent.trim()); });
    var ask = $('.ym-delete', card);
    $('.ym-no', ask).addEventListener('click', function () { ask.open = false; $('summary', ask).focus(); });
  });

  // ---- one mix
  var form = document.getElementById('ym-form');
  if (!form) return;
  var rows = $('.ym-rows', form), name = $('#ym-name'), error = $('#ym-error'), dialog = $('.ym-dialog', form), timer, asked = 0;

  function items() { return all('.ym-row', rows).map(function (r) { return r.dataset.id + '-' + (parseInt($('.ym-qty', r).value, 10) || 1); }).join(','); }
  function mark() {
    var ids = all('.ym-row', rows).map(function (r) { return r.dataset.id; });
    all('.ym-card').forEach(function (c) { c.classList.toggle('is-in', ids.indexOf(c.dataset.id) >= 0); });
    $('.ym-empty', form).hidden = ids.length > 0;
    $('.ym-cart', form).disabled = !$('.ym-row:not(.is-off)', rows);
  }
  // the address always holds the choices, so a refresh or the back button keeps them
  function remember() {
    var q = new URLSearchParams({ items: items() });
    if (name.value.trim()) q.set('name', name.value.trim());
    history.replaceState(null, '', form.dataset.here + '?' + q);
  }
  function changed() {
    mark(); remember(); error.textContent = '';
    clearTimeout(timer);
    timer = setTimeout(function () {
      var n = ++asked;
      ajax(form.dataset.total + '?items=' + items()).then(function (r) { return r.json(); }).then(function (data) {
        if (n !== asked) return;
        $('.ym-total strong', form).textContent = data.total;
        all('.ym-row:not(.is-off)', rows).forEach(function (r) { $('.ym-note--stock', r).textContent = data.limited[r.dataset.id] || ''; });
      }).catch(function () { if (n === asked) error.textContent = form.dataset.failed; });
    }, 250);
  }

  rows.addEventListener('click', function (e) {
    var row = e.target.closest('.ym-row'), step = e.target.closest('[data-step]');
    if (step) {
      var q = $('.ym-qty', row);
      q.value = Math.min(Math.max((parseInt(q.value, 10) || 1) + Number(step.dataset.step), 1), Number(q.max)); changed();
    } else if (e.target.closest('.ym-remove')) {
      var next = row.nextElementSibling || row.previousElementSibling;
      row.remove(); changed(); (next ? $('.ym-remove', next) : $('.ym-search')).focus();
    }
  });
  rows.addEventListener('change', function (e) {
    if (!e.target.matches('.ym-qty')) return;
    e.target.value = Math.min(Math.max(parseInt(e.target.value, 10) || 1, 1), Number(e.target.max)); changed();
  });
  name.addEventListener('input', function () { error.textContent = ''; name.removeAttribute('aria-invalid'); });
  name.addEventListener('change', remember);

  form.addEventListener('submit', function (e) {
    var by = e.submitter;
    if (by && by.matches('.ym-cart')) { e.preventDefault(); addToCart(form, by, form, name.value.trim() || $('.page-title h1').textContent.trim()); return; }
    var problem = !name.value.trim() ? form.dataset.nameNeeded : !rows.children.length ? form.dataset.itemsNeeded : '';
    if (problem) {
      e.preventDefault();
      if (dialog && dialog.open) dialog.close();
      error.textContent = problem;
      if (!name.value.trim()) { name.setAttribute('aria-invalid', 'true'); name.focus(); }
    } else if (dialog && !(by && by.name === 'go')) { e.preventDefault(); dialog.showModal(); }
  });
  if (dialog) dialog.addEventListener('click', function (e) { if (e.target === dialog || e.target.closest('.ym-dialog__close')) dialog.close(); });

  // ---- the list to pick from
  var pick = $('.ym-pick'), cards = $('.ym-cards', pick), search = $('.ym-search', pick), region = 0, find = 0, typing;
  function load(page) {
    var n = ++find;
    pick.classList.add('is-busy');
    ajax(pick.dataset.find + '?' + new URLSearchParams({ q: search.value.trim(), region: region, page: page })).then(function (r) { return r.text(); }).then(function (html) {
      if (n !== find) return;
      var more = $('.ym-more', cards), from = cards.children.length;
      if (page) { more.remove(); cards.insertAdjacentHTML('beforeend', html); var first = cards.children[from - 1]; if (first && $('.ym-add', first)) $('.ym-add', first).focus(); }
      else cards.innerHTML = html;
      mark();
    }).catch(function () { if (n === find) error.textContent = form.dataset.failed; }).finally(function () { if (n === find) pick.classList.remove('is-busy'); });
  }
  search.addEventListener('input', function () { clearTimeout(typing); typing = setTimeout(function () { load(0); }, 300); });
  pick.addEventListener('click', function (e) {
    var b = e.target.closest('button'), card = e.target.closest('.ym-card');
    if (!b) return;
    if (b.matches('.ym-more')) load(Number(b.dataset.page));
    else if (b.dataset.region) {
      region = b.dataset.region;
      all('[data-region]', pick).forEach(function (r) { r.setAttribute('aria-pressed', r === b); });
      load(0);
    } else if (b.matches('.ym-add')) {
      var row = $('.ym-row[data-id="' + card.dataset.id + '"]', rows);
      if (row) { var q = $('.ym-qty', row); if (q.type === 'number') q.value = Math.min(Number(q.value) + 1, Number(q.max)); }
      else {
        if (rows.children.length >= Number(form.dataset.max)) return;
        rows.append($('template', card).content.cloneNode(true)); row = rows.lastElementChild;
      }
      row.classList.remove('is-fresh'); void row.offsetWidth; row.classList.add('is-fresh');
      changed();
    }
  });
  mark();
});
