/* Asks before signing out (_LogoutConfirm.cshtml). Covers every log out link on the page except the one inside the question. */
document.addEventListener('DOMContentLoaded', function () {
    'use strict';
    var box = document.getElementById('yt-leave');
    if (!box || !box.showModal) return;
    var out = box.querySelector('a');

    document.addEventListener('click', function (e) {
        var link = e.target.closest('a[href]');
        if (!link || box.contains(link) || link.pathname !== out.pathname || link.matches('.finish-impersonation')) return;
        e.preventDefault();
        if (!box.open) box.showModal();
    });
    box.querySelector('button').addEventListener('click', function () { box.close(); });
    box.addEventListener('click', function (e) { if (e.target === box) box.close(); });
});
