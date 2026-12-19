(function () {
  var link = document.getElementById('yi-link'), button = document.getElementById('yi-copy');
  if (!link || !button) return;
  var text = button.querySelector('span'), normal = text.textContent, timer;
  function done() {
    text.textContent = button.dataset.done;
    button.classList.add('is-done');
    clearTimeout(timer);
    timer = setTimeout(function () { text.textContent = normal; button.classList.remove('is-done'); }, 2500);
  }
  function byHand() {
    link.focus();
    link.setSelectionRange(0, link.value.length);
    if (document.execCommand('copy')) done();
  }
  button.addEventListener('click', function () {
    if (navigator.clipboard && window.isSecureContext) navigator.clipboard.writeText(link.value).then(done, byHand);
    else byHand();
  });
  link.addEventListener('focus', function () { link.select(); });
})();
