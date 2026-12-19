/* Wishlist page: amounts save by themselves, a snack goes to the cart or leaves the list without a page reload.
   Everything is posted to nopCommerce's own wishlist actions; without this script the form still works with its Update button. */
document.addEventListener('DOMContentLoaded', function () {
    'use strict';
    var root = document.querySelector('[data-yt-wish]');
    if (!root || !window.fetch) return;
    var text = root.dataset, timer, queue = Promise.resolve();
    root.classList.add('is-live');

    function form() { return root.querySelector('#wishlist-form'); }
    function picks() { return Array.from(root.querySelectorAll('[name="addtocart"]')); }
    function chosen() { return picks().filter(function (p) { return p.checked; }).map(function (p) { return p.value; }); }
    function choose(ids) { picks().forEach(function (p) { p.checked = ids.indexOf(p.value) > -1; }); }
    function label() {
        var on = chosen().length, cta = root.querySelector('[data-yt-cta]');
        if (cta) cta.textContent = (on ? text.some : text.all) + ' (' + (on || picks().length) + ')';
        root.querySelectorAll('[data-yt-add]').forEach(function (b) { b.hidden = false; });
    }
    // take the new list and the header's numbers from a page the server sent
    function show(html) {
        var page = new DOMParser().parseFromString(html, 'text/html'), fresh = page.querySelector('[data-yt-wish]');
        ['.wishlist-qty', '.cart-qty', '#flyout-cart'].forEach(function (sel) {
            var from = page.querySelector(sel);
            if (from) document.querySelectorAll(sel).forEach(function (to) { to.innerHTML = from.innerHTML; });
        });
        if (!fresh) return false;
        var ids = chosen(), at = document.activeElement, card = at && root.contains(at) && at.closest('.yt-wish-card');
        var step = card && at.dataset.ytStep;
        root.innerHTML = fresh.innerHTML;
        choose(ids); label();
        if (card) {
            var again = root.querySelector('.yt-wish-card[data-id="' + card.dataset.id + '"]');
            var back = again ? (step && again.querySelector('[data-yt-step="' + step + '"]:not(:disabled)')) || again.querySelector('input[name^="itemquantity"]') || again.querySelector('h2 a')
                : root.querySelector('.yt-wish-card h2 a, .yt-wish__cta');
            if (back) back.focus({ preventScroll: true });
        }
        return true;
    }
    function post(fields) {
        var data = new FormData(form());
        data.delete('addtocart'); data.delete('removefromcart');
        Object.keys(fields).forEach(function (k) { data.set(k, fields[k]); });
        return fetch(form().action, { method: 'POST', body: data, credentials: 'same-origin' }).then(function (r) {
            if (!r.ok) throw r;
            return r.text();
        });
    }
    function send(ids) {
        var go = document.createElement('input');
        if (!form()) return;
        choose(ids);
        go.type = 'hidden'; go.name = 'addtocartbutton'; go.value = '1';
        form().append(go); form().submit();
    }
    // one request at a time, so a quick second press never works with old numbers
    function run(job) {
        root.setAttribute('aria-busy', 'true');
        queue = queue.then(job).catch(function () { location.reload(); }).then(function () { root.removeAttribute('aria-busy'); });
        return queue;
    }
    function changed() { return Array.from(root.querySelectorAll('[data-was]')).some(function (i) { return i.value !== i.dataset.was; }); }
    function save() {
        clearTimeout(timer);
        return run(function () { return changed() ? post({ updatecart: '1' }).then(show) : null; });
    }
    function tidy(input) {
        var n = parseInt(input.value, 10), less = input.parentNode.querySelector('[data-yt-step="-1"]');
        input.value = n > 0 ? n : input.dataset.was;
        if (less) less.disabled = input.value < 2;
    }

    root.addEventListener('click', function (e) {
        var el = e.target.closest('button, a'), card = el && el.closest('.yt-wish-card');
        if (!el) return;
        if (el.dataset.ytStep) {
            var input = el.parentNode.querySelector('input');
            input.value = Math.max(1, (parseInt(input.value, 10) || 1) + Number(el.dataset.ytStep));
            tidy(input); clearTimeout(timer); timer = setTimeout(save, 500);
        } else if ('ytRemove' in el.dataset) {
            e.preventDefault();
            card.classList.add('is-leaving');
            save();
            run(function () { return post({ updatecart: '1', removefromcart: card.dataset.id }).then(show); });
        } else if ('ytAdd' in el.dataset) {
            var name = card.querySelector('h2').textContent.trim();
            el.disabled = true;
            save(); // the server adds the saved amount
            run(function () {
                return post({ addtocartbutton: '1', addtocart: card.dataset.id }).then(function (html) {
                    // success answers with the cart page. The wishlist page means it was not added: ask again the normal way, so the reason is shown
                    if (show(html)) { send([card.dataset.id]); return; }
                    return fetch(form().action, { credentials: 'same-origin' }).then(function (r) { return r.text(); }).then(show).then(function () {
                        if (window.displayBarNotification) displayBarNotification(text.added + ': ' + $('<i>').text(name).html(), 'success', 3500);
                    });
                });
            });
        } else if ('ytCopy' in el.dataset && navigator.clipboard) {
            e.preventDefault();
            navigator.clipboard.writeText(el.href).then(function () {
                var old = el.dataset.old = el.dataset.old || el.textContent;
                el.textContent = text.copied;
                setTimeout(function () { el.textContent = old; }, 1800);
            }, function () { location.href = el.href; });
        } else if (el.name === 'addtocartbutton') {
            // nothing chosen means everything; amounts are saved first, then the normal form post opens the cart
            e.preventDefault();
            var ids = chosen();
            if (!ids.length) ids = picks().map(function (p) { return p.value; });
            save().then(function () { send(ids); });
        }
    });
    root.addEventListener('change', function (e) {
        if (e.target.name === 'addtocart') label();
        else if (e.target.dataset.was) { tidy(e.target); save(); }
        else if (/^itemquantity/.test(e.target.name)) run(function () { return post({ updatecart: '1' }).then(show); });
    });
    root.addEventListener('keydown', function (e) {
        if (e.key === 'Enter' && e.target.dataset.was) { e.preventDefault(); tidy(e.target); save(); }
    });
    label();
});
