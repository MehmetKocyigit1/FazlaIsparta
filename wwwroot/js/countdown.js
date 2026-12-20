// <countdown> Tag Helper'ının ürettiği <span class="fi-countdown" data-end="..."> etiketlerini her saniye günceller.
(function () {
    function pad(n) { return n < 10 ? '0' + n : '' + n; }

    function tick() {
        var now = Date.now();
        document.querySelectorAll('.fi-countdown[data-end]').forEach(function (el) {
            var end = new Date(el.getAttribute('data-end')).getTime();
            var diff = Math.floor((end - now) / 1000);
            if (diff <= 0) {
                el.textContent = el.getAttribute('data-expired-text') || 'Süre doldu';
                el.classList.add('is-expired');
                return;
            }
            var h = Math.floor(diff / 3600), m = Math.floor((diff % 3600) / 60), s = diff % 60;
            el.textContent = pad(h) + ':' + pad(m) + ':' + pad(s) + ' kaldı';
        });
    }

    tick();
    setInterval(tick, 1000);
})();
