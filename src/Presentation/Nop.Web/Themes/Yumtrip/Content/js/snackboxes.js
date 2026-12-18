/* Region boxes: when a box scrolls into view its snacks fall in from above and fill it. Motion is in tactile.css. */
(function () {
    'use strict';
    var boxes = Array.prototype.slice.call(document.querySelectorAll('[data-snackbox]'));
    if (!boxes.length || !('IntersectionObserver' in window) || matchMedia('(prefers-reduced-motion: reduce)').matches) return;

    function set(box, state) { box.classList.remove('is-empty', 'is-filling', 'is-full'); box.classList.add(state); }
    function fill(box) {
        var pics = Array.prototype.slice.call(box.querySelectorAll('img'));
        box.busy = true;
        var loaded = Promise.all(pics.map(function (im) { im.loading = 'eager'; return im.decode ? im.decode().catch(function () { }) : 0; }));
        Promise.race([loaded, new Promise(function (ok) { setTimeout(ok, 4000); })]).then(function () { if (box.busy) set(box, 'is-filling'); });
    }
    boxes.forEach(function (box, i) {
        box.style.setProperty('--box', i);
        set(box, 'is-empty');
        var last = box.querySelectorAll('.is-snack'); last = last[last.length - 1];
        last.addEventListener('animationend', function (e) { if (e.animationName === 'sb-fall') { box.busy = false; set(box, 'is-full'); } });
    });
    // fill when a good part is visible; empty again only after it has left the screen completely
    var seen = new IntersectionObserver(function (es) {
        es.forEach(function (e) {
            var box = e.target;
            if (e.intersectionRatio >= .45 && box.classList.contains('is-empty') && !box.busy) fill(box);
            else if (!e.isIntersecting) { box.busy = false; set(box, 'is-empty'); }
        });
    }, { threshold: [0, .45] });
    boxes.forEach(function (box) { seen.observe(box); });
})();
