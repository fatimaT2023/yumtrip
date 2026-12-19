/* Puts "Save my mix" beside a bundle (its products come from the theme, _BundleSection.cshtml) and beside the snack finder's suggestions. */
document.addEventListener('DOMContentLoaded', function () {
  'use strict';
  var tpl = document.getElementById('ym-link');
  if (!tpl) return;
  function link(items) {
    var a = tpl.content.firstElementChild.cloneNode(true);
    a.href += (a.href.indexOf('?') < 0 ? '?' : '&') + 'items=' + items;
    return a;
  }

  var data = document.getElementById('yt-bundle'), bundles = data && data.dataset.items ? JSON.parse(data.dataset.items) : {};
  document.querySelectorAll('.ns-add-bundle').forEach(function (b) {
    var items = bundles[b.dataset.bundleId];
    if (items) b.after(link(items));
  });

  var results = document.querySelector('.sf-results');
  function found() {
    var head = results.querySelector('.sf-results__head');
    if (!head || head.querySelector('.ym-link')) return;
    var ids = Array.from(results.querySelectorAll('.product-item[data-productid]'), function (p) { return p.dataset.productid + '-1'; });
    if (ids.length) head.append(link(ids.join(',')));
  }
  if (results) { found(); new MutationObserver(found).observe(results, { childList: true }); }
});
