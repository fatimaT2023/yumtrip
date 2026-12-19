/* Yumtrip look for the Asyntai chat button. The widget draws itself in an open shadow root, so page styles can't reach it:
   the styles and the "snack buddy" note (template #yt-chat-look in _Header.cshtml) are put inside it. The conversation itself is untouched. */
(function () {
    'use strict';
    var KEY = 'yt-chat-note-closed';
    function remembered() { try { return sessionStorage.getItem(KEY); } catch (e) { return null; } }

    // Our name and words, only in place of Asyntai's defaults: a name or greeting set in the Asyntai account stays as it is
    function speak(say, root, chat) {
        var name = root.getElementById('mccs-ai-name'), list = root.querySelector('.mccs-chat-messages'), box = root.querySelector('.mccs-chat-input textarea');
        function rename() { if (name && /^(AI Assistant|AI Support|المساعد الذكي)$/.test(name.textContent.trim())) name.textContent = say.name; }
        rename();
        if (name) new MutationObserver(rename).observe(name, { childList: true, characterData: true, subtree: true });
        // the widget draws these two again when a new chat starts
        function greet() {
            var hello = list.querySelector('[data-mccs-greeting]'), ai = list.querySelector('.mccs-ai-disclosure span');
            if (hello && /^Hi, how can I help you\?/.test(hello.textContent.trim())) hello.textContent = say.greeting;
            if (ai && ai.textContent !== say.ai) ai.textContent = say.ai;
        }
        // in Arabic the widget takes "1.80 (1.28" for a phone number and turns it round, so the dollar sign lands on the dinar price
        function prices() {
            list.querySelectorAll('.mccs-message span[style*="isolate"]').forEach(function (s) {
                if (/^\d+[.,]\d{1,2}\s*[(\/-]\s*\d+[.,]\d{1,2}\)?$/.test(s.textContent.trim())) s.removeAttribute('style');
            });
        }
        if (list) {
            greet(); prices();
            new MutationObserver(function () { greet(); prices(); }).observe(list, { childList: true, subtree: true });
        }
        if (box) { box.placeholder = say.write; box.setAttribute('aria-label', say.write); }
        chat.dir = say.rtl ? 'rtl' : 'ltr';
        chat.style.setProperty('direction', chat.dir, 'important');
    }

    function dress() {
        var look = document.getElementById('yt-chat-look'), host = document.querySelector('[id^="asyntai-widget-host"]');
        var root = host && host.shadowRoot, button = root && root.querySelector('.mccs-chat-trigger'), chat = root && root.querySelector('.mccs-chat-container');
        if (!look || !button || !chat) return false;
        if (root.querySelector('.yt-note')) return true;
        root.appendChild(look.content.cloneNode(true));
        var note = root.querySelector('.yt-note'), closed = remembered();
        function update() { note.classList.toggle('is-shown', !closed && !chat.classList.contains('mccs-active')); }
        function open() { closed = true; update(); button.click(); }
        note.querySelector('.yt-note__open').addEventListener('click', open);
        note.querySelector('.yt-note__close').addEventListener('click', function () {
            closed = true; update();
            try { sessionStorage.setItem(KEY, '1'); } catch (e) { }
        });
        new MutationObserver(function () { if (chat.classList.contains('mccs-active')) closed = true; update(); }).observe(chat, { attributes: true, attributeFilter: ['class'] });
        speak(look.dataset, root, chat);
        setTimeout(update, 900);
        // on a phone the note would cover the products, so it leaves by itself
        if (matchMedia('(max-width: 768px)').matches) setTimeout(function () { closed = true; update(); }, 8000);
        return true;
    }

    window.addEventListener('asyntai:ready', dress);
    var tries = 0, timer = setInterval(function () { if (dress() || ++tries > 240) clearInterval(timer); }, 250);
})();
