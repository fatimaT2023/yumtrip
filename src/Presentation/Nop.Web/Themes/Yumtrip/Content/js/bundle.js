/* The "bought together" section of the Product Bundles plugin: an address to link to (#bundle-1), names in the store's language,
   and the store's own "in your cart" card in place of the bar at the top (cart.js). The bundle itself comes from the plugin. */
document.addEventListener('DOMContentLoaded', function () {
    'use strict';
    var data = document.getElementById('yt-bundle'), $ = window.jQuery;
    if (!data) return;
    var names = JSON.parse(data.dataset.names);
    document.querySelectorAll('.ns-bundle').forEach(function (box) {
        var add = box.querySelector('.ns-add-bundle');
        if (add) box.id = 'bundle-' + add.dataset.bundleId;
        box.querySelectorAll('.ns-bundle-card-name a').forEach(function (a) {
            var name = names[decodeURIComponent(a.pathname)];
            if (name) a.textContent = name;
        });
    });

    var target = /^#bundle-\d+$/.test(location.hash) && document.getElementById(location.hash.slice(1));
    if (target) {
        var go = function () { target.scrollIntoView({ block: 'center' }); };
        target.tabIndex = -1; target.focus({ preventScroll: true }); target.classList.add('is-target'); go();
        // the pictures above push it down while they load; leave it once the visitor moves
        var moved = false, stop = function () { moved = true; };
        ['wheel', 'touchstart', 'keydown', 'pointerdown'].forEach(function (n) { window.addEventListener(n, stop, { once: true, passive: true }); });
        window.addEventListener('load', function () { if (!moved) go(); });
    }

    if ($) $.ajaxPrefilter(function (options) {
        if (!/^\/productbundle(?:\/AddBundle|[?]|$)/i.test(options.url || '') || options.type !== 'POST' || typeof options.success !== 'function') return;
        var done = options.success;
        options.success = function (response) {
            if (!response || !response.success || response.redirect) return done.apply(this, arguments);
            var bar = window.displayBarNotification, box = document.querySelector('.ns-bundle');
            var id = (/bundleId=(\d+)/i.exec(String(options.data)) || [])[1];
            if (id && document.getElementById('bundle-' + id)) box = document.getElementById('bundle-' + id);
            window.displayBarNotification = function () { };
            try { done.apply(this, arguments); } finally { window.displayBarNotification = bar; }
            document.dispatchEvent(new CustomEvent('yt:added', { detail: {
                response: response, button: box.querySelector('.ns-add-bundle'),
                product: { img: box.querySelector('img'), name: box.querySelector('.ns-bundle-name').textContent.trim(), price: box.querySelector('.ns-bundle-total-label strong').textContent.trim(), qty: 1 }
            } }));
        };
    });
});
