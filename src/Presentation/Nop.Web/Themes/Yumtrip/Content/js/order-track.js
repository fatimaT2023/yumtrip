/* Order page: while the order is on its way, look for news every 30 seconds (only when the page is in view) */
document.addEventListener('DOMContentLoaded', function () {
    'use strict';
    var last = Date.now(), busy = false;
    function box(page) { return page.querySelector('.yt-track--full[data-yt-track]'); }
    function look() {
        var now = box(document);
        if (!now || !now.dataset.live || busy || document.hidden || Date.now() - last < 25000) return;
        busy = true; last = Date.now();
        fetch(location.href, { credentials: 'same-origin' }).then(function (r) { return r.ok ? r.text() : ''; }).then(function (html) {
            var fresh = html && box(new DOMParser().parseFromString(html, 'text/html'));
            if (!fresh || fresh.outerHTML === now.outerHTML) return;
            // keep the live region itself, so a screen reader reads the change
            ['class', 'style', 'data-live'].forEach(function (a) { if (fresh.hasAttribute(a)) now.setAttribute(a, fresh.getAttribute(a)); else now.removeAttribute(a); });
            now.querySelector('.yt-track__now').innerHTML = fresh.querySelector('.yt-track__now').innerHTML;
            var from = fresh.querySelector('.yt-track__steps'), to = now.querySelector('.yt-track__steps');
            if (to && from) to.innerHTML = from.innerHTML; else if (to) to.remove();
        }).catch(function () { }).then(function () { busy = false; });
    }
    setInterval(look, 30000);
    document.addEventListener('visibilitychange', look);
});
