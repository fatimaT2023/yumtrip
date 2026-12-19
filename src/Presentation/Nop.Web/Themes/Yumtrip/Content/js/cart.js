/* Added to cart: the picture flies to the cart, the cart count pops, the button says so, and a card shows what went in. */
document.addEventListener('DOMContentLoaded', function () {
    'use strict';
    var $ = window.jQuery, tpl = document.getElementById('yt-cart-card');
    if (!$ || !window.AjaxCart || !tpl) return;
    var calm = matchMedia('(prefers-reduced-motion: reduce)'), card, timer, pressed;

    document.addEventListener('click', function (e) {
        var b = e.target.closest && e.target.closest('.product-box-add-to-cart-button, .add-to-cart-button');
        if (b) pressed = b;
    }, true);

    function text(root, sel) { var el = root && root.querySelector(sel); return el ? (el.value || el.textContent).trim() : ''; }
    function onScreen(el) { var r = el.getBoundingClientRect(); return r.width > 0 && r.bottom > 0 && r.top < innerHeight; }

    // what was added, read from the product card or product page that the button belongs to
    function product(id) {
        var item = '.product-item[data-productid="' + id + '"]';
        var box = (pressed && pressed.closest(item + ', .product-details-page')) || document.querySelector(item) || document.querySelector('.product-details-page');
        if (!box) return {};
        var full = !box.matches('.product-item');
        return {
            img: box.querySelector(full ? '.gallery .picture img' : '.picture img'),
            name: text(box, full ? '.product-name h1' : '.product-title'),
            price: text(box, full ? '.overview .product-price span' : '.actual-price'),
            qty: full ? parseInt(text(box, '.qty-input'), 10) || 1 : 1
        };
    }

    function pop() {
        var link = document.getElementById('topcartlink');
        if (!link) return;
        link.classList.remove('is-popping'); void link.offsetWidth; link.classList.add('is-popping');
    }
    function fly(img) {
        var cart = document.querySelector('#topcartlink a');
        if (calm.matches || !img || !cart || !onScreen(img) || !onScreen(cart) || !img.animate) { pop(); return; }
        var a = img.getBoundingClientRect(), b = cart.getBoundingClientRect(), size = Math.min(a.width, 150), ghost = img.cloneNode();
        var x = a.left + a.width / 2 - size / 2, y = a.top + a.height / 2 - size / 2;
        ghost.removeAttribute('id'); ghost.className = 'yt-fly'; ghost.alt = '';
        ghost.style.cssText = 'left:' + x + 'px;top:' + y + 'px;width:' + size + 'px;height:' + size + 'px';
        document.body.appendChild(ghost);
        var dx = b.left + b.width / 2 - x - size / 2, dy = b.top + b.height / 2 - y - size / 2;
        var run = ghost.animate([
            { transform: 'translate(0,0) scale(1)', opacity: 1 },
            { transform: 'translate(' + dx * .45 + 'px,' + (Math.min(dy * .45, 0) - 40) + 'px) scale(.72) rotate(-8deg)', opacity: 1, offset: .45 },
            { transform: 'translate(' + dx + 'px,' + dy + 'px) scale(.14) rotate(10deg)', opacity: .5 }
        ], { duration: 620, easing: 'cubic-bezier(.45,.05,.4,1)' });
        run.onfinish = run.oncancel = function () { ghost.remove(); pop(); };
    }

    function close() {
        clearTimeout(timer);
        if (!card) return;
        var old = card; card = null;
        old.classList.add('is-leaving');
        setTimeout(function () { old.remove(); }, calm.matches ? 0 : 200);
    }
    function wait(ms) { clearTimeout(timer); timer = setTimeout(close, ms); }
    // under the header, with the pointer on the cart button
    function place() {
        if (!card) return;
        var bar = document.querySelector('.yt-mainbar__inner'), cart = document.querySelector('#topcartlink a');
        var under = bar ? Math.max(0, bar.getBoundingClientRect().bottom) : 0;
        card.style.top = Math.round(under + (under ? 18 : 14)) + 'px';
        if (!cart) return;
        var c = cart.getBoundingClientRect(), mid = c.left + c.width / 2, w = card.offsetWidth, page = document.documentElement.clientWidth;
        var left = Math.min(Math.max(mid - (mid > page / 2 ? w - 46 : 46), 12), page - w - 12);
        card.style.left = Math.round(left) + 'px';
        card.style.setProperty('--point', Math.round(mid - left) + 'px');
        card.classList.toggle('has-point', under > 0 && onScreen(cart));
    }
    function show(p, response) {
        clearTimeout(timer);
        if (card) card.remove();
        card = tpl.content.firstElementChild.cloneNode(true);
        var pic = card.querySelector('.yt-added__pic');
        if (p.img) pic.src = p.img.currentSrc || p.img.src; else pic.remove();
        card.querySelector('.yt-added__name').textContent = p.name || '';
        card.querySelector('.yt-added__price').textContent = (p.qty > 1 ? p.qty + ' × ' : '') + (p.price || '');
        card.querySelector('.yt-added__count').textContent = (response.updatetopcartsectionhtml || '').replace(/[()\s]/g, '');
        var sum = text(new DOMParser().parseFromString(response.updateflyoutcartsectionhtml || '', 'text/html'), '.totals strong');
        if (sum) card.querySelector('.yt-added__sum').textContent = sum; else card.querySelector('.yt-added__total').remove();
        card.querySelector('.yt-added__close').addEventListener('click', close);
        card.querySelector('.yt-added__more').addEventListener('click', close);
        card.addEventListener('mouseenter', function () { clearTimeout(timer); });
        card.addEventListener('mouseleave', function () { wait(2500); });
        card.addEventListener('focusin', function () { clearTimeout(timer); });
        document.body.appendChild(card);
        place(); wait(6000);
        var say = document.getElementById('yt-cart-say');
        say.textContent = ''; setTimeout(function () { say.textContent = tpl.dataset.added + ' ' + (p.name || ''); }, 60);
    }
    function confirmOn(btn) {
        if (!btn || !btn.isConnected || btn.classList.contains('is-added')) return;
        var before = btn.textContent;
        btn.style.minWidth = btn.offsetWidth + 'px';
        btn.textContent = tpl.dataset.done; btn.classList.add('is-added');
        setTimeout(function () { btn.textContent = before; btn.classList.remove('is-added'); btn.style.minWidth = ''; }, 2200);
    }

    var process = AjaxCart.success_process;
    AjaxCart.success_process = function (response) {
        var m = /addproducttocart\/(?:catalog|details)\/(\d+)\/1(?:\/|\?|$)/i.exec((this && this.url) || '');
        var added = m && response && response.success === true && response.message && !response.redirect;
        if (added) response.message = '';
        var result = process.call(this, response);
        if (added) { var p = product(m[1]); fly(p.img); confirmOn(pressed); show(p, response); pressed = null; }
        return result;
    };
    // a whole bundle (bundle.js)
    document.addEventListener('yt:added', function (e) { var d = e.detail; fly(d.product.img); confirmOn(d.button); show(d.product, d.response); });
    document.addEventListener('keydown', function (e) { if (e.key === 'Escape') close(); });
    window.addEventListener('resize', place);
    window.addEventListener('scroll', place, { passive: true });
});
