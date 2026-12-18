/* Red hearts: a product in the wishlist shows a full red heart, and pressing it again takes the product out. */
document.addEventListener('DOMContentLoaded', function () {
    'use strict';
    var head = document.querySelector('[data-yt-header]'), $ = window.jQuery;
    if (!head || !$ || !window.AjaxCart) return;
    var saved, busy = false;

    function read(text) {
        saved = {};
        (text || '').split(',').forEach(function (pair) { var p = pair.split(':'); if (p[1]) (saved[p[0]] = saved[p[0]] || []).push(p[1]); });
    }
    function idOf(btn) {
        var m = /addproducttocart\/catalog\/(\d+)\/2\//i.exec(btn.getAttribute('onclick') || '');
        return btn.dataset.productid || (m && m[1]);
    }
    function paint(popId) {
        document.querySelectorAll('.add-to-wishlist-button').forEach(function (btn) {
            var id = idOf(btn), on = !!saved[id];
            if (!id || on === btn.classList.contains('is-saved')) return;
            if (!btn.dataset.text) { btn.dataset.text = btn.textContent; btn.dataset.tip = btn.title; }
            btn.classList.toggle('is-saved', on);
            btn.setAttribute('aria-pressed', on);
            btn.textContent = on ? head.dataset.savedLabel : btn.dataset.text;
            btn.title = on ? head.dataset.unsaveLabel : btn.dataset.tip;
            btn.classList.toggle('just-saved', on && id === popId);
        });
    }
    function takeOut(id) {
        if (busy) return;
        busy = true;
        var url = head.dataset.savedUrl;
        // the wishlist page always holds the current item numbers
        $.get({ url: url, cache: false }).then(function (html) {
            read(new DOMParser().parseFromString(html, 'text/html').querySelector('[data-yt-header]').dataset.saved);
            if (!saved[id]) return html;
            var data = { updatecart: 'x', removefromcart: saved[id].join(',') };
            addAntiForgeryToken(data);
            return $.post(url, data);
        }).then(function (html) {
            var page = new DOMParser().parseFromString(html, 'text/html'), qty = page.querySelector('.wishlist-qty');
            read(page.querySelector('[data-yt-header]').dataset.saved);
            if (qty) $(AjaxCart.topwishlistselector).html(qty.innerHTML);
            paint();
        }).fail(function () { AjaxCart.ajaxFailure(); }).always(function () { busy = false; });
    }

    // the red heart is the confirmation, so a wishlist add shows no message; errors still do
    var process = AjaxCart.success_process;
    AjaxCart.success_process = function (response) {
        if (response && response.success === true && response.updatetopwishlistsectionhtml) response.message = '';
        return process.call(this, response);
    };
    $(document).on('ajaxSuccess', function (e, xhr, settings, response) {
        var m = /addproducttocart\/(?:catalog|details)\/(\d+)\/2(?:\/|\?|$)/i.exec(settings.url || '');
        if (m && response && response.success === true) { saved[m[1]] = saved[m[1]] || ['0']; paint(m[1]); }
    }).on('ajaxComplete', function () { paint(); });
    document.addEventListener('click', function (e) {
        var btn = e.target.closest && e.target.closest('.add-to-wishlist-button.is-saved');
        if (!btn) return;
        e.preventDefault(); e.stopImmediatePropagation();
        takeOut(idOf(btn));
    }, true);
    read(head.dataset.saved); paint();
});
