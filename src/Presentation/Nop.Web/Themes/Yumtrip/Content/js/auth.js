/* Log in and register pages: show or hide the password, log in by phone (when it is on), open the optional part when it has an error */
document.addEventListener('DOMContentLoaded', function () {
    'use strict';
    var form = document.querySelector('form[data-yt-auth]');
    if (!form) return;

    form.querySelectorAll('[data-yt-eye]').forEach(function (eye) {
        var field = eye.parentNode.querySelector('input');
        eye.hidden = false;
        eye.addEventListener('click', function () {
            var show = field.type === 'password';
            field.type = show ? 'text' : 'password';
            eye.setAttribute('aria-pressed', show);
        });
        // browsers save the password only from a password field
        form.addEventListener('submit', function () { field.type = 'password'; eye.setAttribute('aria-pressed', false); });
    });

    var more = form.querySelector('.yt-auth__more');
    if (more && more.querySelector('.field-validation-error')) more.open = true;

    var modes = form.querySelector('[data-mode-root]');
    if (!modes) return;
    var tick = form.querySelector('#LoginByPhone');
    function apply(focus) {
        var mode = tick.checked ? 'phone' : 'email';
        form.querySelectorAll('[data-mode]').forEach(function (e) { e.hidden = e.dataset.mode !== mode; });
        modes.querySelectorAll('[data-set-mode]').forEach(function (b) { b.hidden = b.dataset.setMode === mode; });
        if (focus) form.querySelector('[data-mode="' + mode + '"] input').focus();
    }
    modes.addEventListener('click', function (e) {
        var b = e.target.closest('[data-set-mode]');
        if (!b) return;
        tick.checked = b.dataset.setMode === 'phone';
        apply(true);
    });
    apply(false);
});
