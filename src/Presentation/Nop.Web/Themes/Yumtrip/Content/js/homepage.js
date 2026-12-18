/* Yumtrip hero: the suitcase opens, light comes out, the snacks fly to their places.
   Only transform and opacity are animated. Coordinates are pixels of the original 1254px picture. */
(function () {
    'use strict';
    var stage = document.querySelector('[data-case]');
    if (!stage) return;
    var calm = matchMedia('(prefers-reduced-motion: reduce)').matches;
    if (calm || !stage.animate) { stage.classList.remove('is-closed'); return; }

    var $ = function (s) { return stage.querySelector(s); };
    var lid = $('[data-part="lid"]'), handle = $('[data-part="handle"]'), shell = $('[data-shell]');
    var light = $('[data-light]'), glow = $('.yt-case__glow'), rays = $('.yt-case__rays');
    var body = $('.yt-case__body'), plane = $('[data-plane]');
    var packs = stage.querySelectorAll('[data-pack]'), bits = stage.querySelectorAll('[data-bit]');
    var replay = document.querySelector('[data-replay]');

    /* --- the lid: a box turning around its back edge --- */
    var OPEN = 125, RAD = Math.PI / 180;
    var U = [692, -86];            // back edge, left to right
    var V = [222, 99];             // depth when closed
    var N = [0, -533];             // straight up, as long as the depth
    var THICK = 0.19, LAYERS = 16, BW = 692, BH = 505;
    function depthAt(a) { return [V[0] * Math.cos(a) + N[0] * Math.sin(a), V[1] * Math.cos(a) + N[1] * Math.sin(a)]; }
    var VO = depthAt(OPEN * RAD), DET = U[0] * VO[1] - U[1] * VO[0];
    var plates = [];
    for (var i = 0; i <= LAYERS; i++) {
        var p = document.createElement('i');
        if (i === 0) p.className = 'is-zip';
        else if (i === LAYERS) p.className = 'is-top';
        else if (i % 5 > 2) p.className = 'is-rib';
        shell.appendChild(p); plates.push(p);
    }
    function setLid(deg) {
        var a = deg * RAD, v = depthAt(a), s = stage.clientWidth / 1254;
        // photo of the open lid: U stays, VO goes to v
        var a11 = (U[0] * VO[1] - v[0] * U[1]) / DET, a12 = (v[0] * U[0] - U[0] * VO[0]) / DET;
        var a21 = (U[1] * VO[1] - v[1] * U[1]) / DET, a22 = (v[1] * U[0] - U[1] * VO[0]) / DET;
        lid.style.transform = 'matrix(' + [a11, a21, a12, a22, 0, 0].join(',') + ')';
        var inside = deg > 13;
        lid.style.opacity = inside ? 1 : 0;
        shell.classList.toggle('is-behind', inside);
        shell.style.opacity = deg > 100 ? Math.max(0, (118 - deg) / 18) : 1;
        var nx = THICK * (-V[0] * Math.sin(a) + N[0] * Math.cos(a)), ny = THICK * (-V[1] * Math.sin(a) + N[1] * Math.cos(a));
        for (var i = 0; i <= LAYERS; i++) {
            var k = i / LAYERS;
            plates[i].style.transform = 'matrix(' + [1.055 * U[0] / BW, 1.055 * U[1] / BW, 1.1 * v[0] / BH, 1.1 * v[1] / BH, nx * k * s, ny * k * s].join(',') + ')';
            plates[i].style.zIndex = inside ? LAYERS - i : i;
        }
    }
    function clearLid() { lid.style.transform = ''; lid.style.opacity = ''; shell.style.opacity = 0; }

    /* --- timeline --- */
    var running = [], raf = 0;
    function play(el, frames, opt) {
        opt.fill = 'both';
        var a = el.animate(frames, opt); running.push(a); return a;
    }
    function box(el) { return { x: parseFloat(el.style.left) * 12.54, y: parseFloat(el.style.top) * 12.54, w: +el.getAttribute('width'), h: +el.getAttribute('height') }; }
    function pct(v, size) { return (v / size * 100).toFixed(1) + '%'; }

    var T_OPEN = 620, OPEN_MS = 1050;
    function openCase() {
        running.forEach(function (a) { a.cancel(); }); running = [];
        cancelAnimationFrame(raf);
        stage.classList.add('is-closed'); stage.classList.remove('is-alive');
        if (replay) replay.hidden = true;
        setLid(0);

        // something inside wants out
        play(body, [
            { transform: 'none' }, { transform: 'rotate(-1.3deg) translateY(-.6%)' }, { transform: 'rotate(1.2deg)' },
            { transform: 'rotate(-.8deg) translateY(-.4%)' }, { transform: 'none' }
        ], { duration: 460, delay: 160, easing: 'ease-in-out' });

        play(glow, [{ opacity: 0, transform: 'scale(.35)' }, { opacity: 1, transform: 'scale(1.12)', offset: .55 }, { opacity: .9, transform: 'scale(1)' }],
            { duration: 1500, delay: T_OPEN + 60, easing: 'ease-out' });
        play(rays, [{ opacity: 0, transform: 'scale(.4)' }, { opacity: 1, transform: 'scale(1.05)', offset: .5 }, { opacity: .8, transform: 'scale(1)' }],
            { duration: 1900, delay: T_OPEN + 120, easing: 'ease-out' });
        play(light, [{ opacity: 0, transform: 'scaleY(.1)' }, { opacity: 1, transform: 'scaleY(1)', offset: .4 }, { opacity: .35, transform: 'scaleY(.9)' }],
            { duration: 2200, delay: T_OPEN + 80, easing: 'ease-out' });
        play(handle, [{ opacity: 0, transform: 'translate(13%, 48%)' }, { opacity: 1, transform: 'translate(12%, 44%)', offset: .12 }, { opacity: 1, transform: 'none' }],
            { duration: 620, delay: T_OPEN + OPEN_MS - 160, easing: 'cubic-bezier(.2,.9,.3,1.15)' });

        packs.forEach(function (el) {
            var b = box(el), dx = 650 - (b.x + b.w / 2), dy = 1010 - (b.y + b.h);
            play(el, [
                { opacity: 0, transform: 'translate(' + pct(dx, b.w) + ',' + pct(dy, b.h) + ') scale(.3)' },
                { opacity: 1, offset: .12 },
                { opacity: 1, transform: 'translate(0,-3%) scale(1.05)', offset: .68 },
                { opacity: 1, transform: 'none' }
            ], { duration: 900, delay: T_OPEN + 480 + +el.dataset.delay, easing: 'cubic-bezier(.2,.7,.25,1)' });
        });
        bits.forEach(function (el, n) {
            var b = box(el), dx = 650 - (b.x + b.w / 2), dy = 760 - (b.y + b.h / 2), spin = n % 2 ? 200 : -170;
            play(el, [
                { opacity: 0, transform: 'translate(' + pct(dx, b.w) + ',' + pct(dy, b.h) + ') rotate(' + spin + 'deg) scale(.2)' },
                { opacity: 1, offset: .15 },
                { opacity: 1, transform: 'translate(' + pct(-dx * .1, b.w) + ',' + pct(-70, b.h) + ') rotate(' + (-spin * .06) + 'deg) scale(1.1)', offset: .66 },
                { opacity: 1, transform: 'none' }
            ], { duration: 1150, delay: T_OPEN + 480 + +el.dataset.delay, easing: 'cubic-bezier(.2,.65,.3,1)' });
        });
        play(plane, [
            { opacity: 0, transform: 'translate(-210%, 210%) scale(.35) rotate(-14deg)' },
            { opacity: 1, offset: .2 },
            { opacity: 1, transform: 'translate(-60%, 25%) scale(.8) rotate(-6deg)', offset: .6 },
            { opacity: 1, transform: 'none' }
        ], { duration: 1900, delay: T_OPEN + 900, easing: 'cubic-bezier(.3,.5,.2,1)' });

        stage.classList.remove('is-closed');
        // one clock for the lid and every piece
        var t0 = document.timeline.currentTime + 40;
        running.forEach(function (a) { a.startTime = t0; });
        (function turn() {
            var t = Math.max(0, Math.min(1, (document.timeline.currentTime - t0 - T_OPEN) / OPEN_MS));
            var c = 1.15, q = t - 1, e = t === 0 ? 0 : 1 + (c + 1) * q * q * q + c * q * q; // swings a little past, then settles
            setLid(t === 0 ? 0 : Math.max(0, e) * OPEN);
            if (t < 1) raf = requestAnimationFrame(turn); else clearLid();
        })();

        running[running.length - 1].onfinish = function () {
            running.forEach(function (a) { if (a.effect.target !== glow && a.effect.target !== rays && a.effect.target !== light) a.cancel(); });
            stage.classList.add('is-alive');
            if (replay) replay.hidden = false;
        };
    }

    setLid(0);
    var ready = Promise.all(Array.prototype.map.call(stage.querySelectorAll('[data-part], [data-pack], [data-bit], [data-plane]'), function (im) { return im.complete ? 0 : new Promise(function (ok) { im.onload = im.onerror = ok; }); }));
    var started = false;
    function start() { if (!started) { started = true; openCase(); } }
    // two frames so the pieces are painted once (nearly invisible) before they move
    ready.then(function () { requestAnimationFrame(function () { requestAnimationFrame(start); }); }); setTimeout(start, 3500);
    if (replay) replay.addEventListener('click', openCase);

    if ('IntersectionObserver' in window) new IntersectionObserver(function (e) { stage.classList.toggle('is-paused', !e[0].isIntersecting); }).observe(stage);
})();
