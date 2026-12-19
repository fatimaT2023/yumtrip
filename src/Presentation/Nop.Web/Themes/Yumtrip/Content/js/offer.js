/* The welcome discount pop-up (_WelcomeOffer.cshtml). The server decides who gets it; this opens it once, after a short wait. */
document.addEventListener('DOMContentLoaded', function () {
    'use strict';
    var box = document.getElementById('yt-offer');
    if (!box || !box.showModal) return;

    // not over something the visitor is in the middle of: typing, an open card or menu, the chat
    function busy() {
        var at = document.activeElement, host = document.querySelector('[id^="asyntai-widget-host"]');
        return document.hidden || (at && at.matches('input, textarea, select, [contenteditable]')) || document.querySelector('.yt-added, dialog[open], [aria-expanded="true"]') ||
            (host && host.shadowRoot && host.shadowRoot.querySelector('.mccs-chat-container.mccs-active'));
    }
    function seen() { return document.cookie.split('; ').indexOf(box.dataset.cookie + '=' + box.dataset.campaign) >= 0; }
    function show() {
        if (seen()) return;
        if (busy()) { setTimeout(show, 2000); return; }
        document.cookie = box.dataset.cookie + '=' + box.dataset.campaign + '; path=/; max-age=31536000; samesite=lax' + (location.protocol === 'https:' ? '; secure' : '');
        box.showModal();
    }
    function close() {
        if (!box.open || box.classList.contains('is-leaving')) return;
        box.classList.add('is-leaving');
        setTimeout(function () { box.close(); box.classList.remove('is-leaving'); }, matchMedia('(prefers-reduced-motion: reduce)').matches ? 0 : 180);
    }

    box.querySelector('.yt-offer__close').addEventListener('click', close);
    box.querySelector('.yt-offer__go').addEventListener('click', function () { box.close(); });
    box.addEventListener('cancel', function (e) { e.preventDefault(); close(); });
    box.addEventListener('click', function (e) { if (e.target === box) close(); });
    setTimeout(show, 3500);
});
