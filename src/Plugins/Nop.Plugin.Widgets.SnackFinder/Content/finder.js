/* Shows the suggestions in place. Without this script the form opens the full page with the same answers. */
(function () {
  'use strict';
  var $ = window.jQuery, box = document.getElementById('snack-finder');
  if (!$ || !box) return;
  var form = box.querySelector('form'), results = box.querySelector('.sf-results'), asked = form.querySelector('[name=taste]:checked') ? $(form).serialize() : '';

  function load(page) {
    if (box.classList.contains('is-busy')) return;
    box.classList.add('is-busy');
    $.ajax({ url: form.action, data: asked + '&page=' + page, cache: false }).done(function (html) {
      results.innerHTML = html;
      results.focus({ preventScroll: true });
      results.scrollIntoView({ behavior: matchMedia('(prefers-reduced-motion: reduce)').matches ? 'auto' : 'smooth', block: 'start' });
    }).fail(function () {
      var p = document.createElement('p');
      p.className = 'sf-note'; p.textContent = box.dataset.failed;
      results.replaceChildren(p);
    }).always(function () { box.classList.remove('is-busy'); });
  }
  form.addEventListener('submit', function (e) { e.preventDefault(); asked = $(form).serialize(); load(0); });
  results.addEventListener('click', function (e) { var b = e.target.closest('.sf-more'); if (b) load(b.dataset.page); });
})();
