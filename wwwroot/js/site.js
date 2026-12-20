// Fazla Isparta – ortak JavaScript
// Tüm sayfalarda yüklenir (jQuery + SweetAlert2 bu dosyadan önce yüklenir).

$(function () {
    // AJAX POST isteklerinde AntiForgery token'ı otomatik olarak header'a ekle.
    // Token, sayfadaki herhangi bir formun içindeki gizli alandan okunur
    // ([ValidateAntiForgeryToken] ile korunan action'lar bu header'ı kabul eder).
    $.ajaxSetup({
        beforeSend: function (xhr, settings) {
            if (settings.type && settings.type.toUpperCase() !== 'GET') {
                var token = $('input[name="__RequestVerificationToken"]').first().val();
                if (token) {
                    xhr.setRequestHeader('RequestVerificationToken', token);
                }
            }
        }
    });

    // Sunucudan TempData ile gelen bilgi mesajını SweetAlert2 ile göster.
    var $flash = $('#fi-flash');
    if ($flash.length) {
        Swal.fire({
            icon: $flash.data('type') || 'success',
            title: $flash.data('title') || '',
            text: $flash.data('message'),
            confirmButtonText: 'Tamam'
        });
    }
});

// =====================================================================
// Public site AJAX işlemleri (jQuery + SweetAlert2)
// =====================================================================

// Sunucuya ulaşılamazsa gösterilecek ortak mesaj
function fiAjaxError() {
    Swal.fire({ icon: 'error', title: 'Bağlantı hatası', text: 'İşlem tamamlanamadı. Lütfen tekrar deneyin.', confirmButtonText: 'Tamam' });
}

// ---- Rezerve et: SweetAlert onayı → POST /Reservations/Create → JSON { success, message, pickupCode, remaining } ----
$(document).on('click', '.js-reserve', function () {
    var $btn = $(this);
    Swal.fire({
        icon: 'question',
        title: 'Paketi rezerve et',
        html: '<strong>' + $('<div>').text($btn.data('title')).html() + '</strong><br>' +
              'Teslim: ' + $('<div>').text($btn.data('pickup')).html() + '<br>' +
              'Ödeme teslimde: <strong>' + $('<div>').text($btn.data('price')).html() + '</strong>',
        showCancelButton: true,
        confirmButtonText: 'Evet, rezerve et',
        cancelButtonText: 'Vazgeç'
    }).then(function (choice) {
        if (!choice.isConfirmed) return;
        $btn.prop('disabled', true);

        $.post('/Reservations/Create', { packageId: $btn.data('package-id') })
            .done(function (res) {
                if (res.success) {
                    Swal.fire({
                        icon: 'success',
                        title: 'Rezervasyon alındı!',
                        html: res.message + '<div class="fi-code-box mt-3"><span>Teslim kodun</span><strong>' + res.pickupCode + '</strong></div>',
                        confirmButtonText: 'Rezervasyonlarıma git',
                        showCancelButton: true,
                        cancelButtonText: 'Kapat'
                    }).then(function (r) {
                        if (r.isConfirmed) window.location.href = '/Reservations';
                        else window.location.reload();
                    });
                } else {
                    Swal.fire({ icon: 'warning', title: 'Rezerve edilemedi', text: res.message, confirmButtonText: 'Tamam' });
                    $btn.prop('disabled', false);
                }
            })
            .fail(function () { fiAjaxError(); $btn.prop('disabled', false); });
    });
});

// ---- Rezervasyon iptali ----
$(document).on('click', '.js-cancel', function () {
    var $btn = $(this);
    Swal.fire({
        icon: 'warning',
        title: 'Rezervasyonu iptal et?',
        text: $btn.data('title') + ' rezervasyonun iptal edilecek ve paket tekrar satışa açılacak.',
        showCancelButton: true,
        confirmButtonText: 'Evet, iptal et',
        cancelButtonText: 'Vazgeç'
    }).then(function (choice) {
        if (!choice.isConfirmed) return;
        $.post('/Reservations/Cancel', { id: $btn.data('id') })
            .done(function (res) {
                Swal.fire({ icon: res.success ? 'success' : 'error', title: res.success ? 'İptal edildi' : 'İptal edilemedi', text: res.message, confirmButtonText: 'Tamam' })
                    .then(function () { if (res.success) window.location.reload(); });
            })
            .fail(fiAjaxError);
    });
});

// ---- Favori ekle / çıkar ----
$(document).on('click', '.js-favorite', function () {
    var $btn = $(this);
    $btn.prop('disabled', true);
    $.post('/Favorites/Toggle', { businessId: $btn.data('business-id') })
        .done(function (res) {
            if (!res.success) {
                Swal.fire({ icon: 'error', title: 'Hata', text: res.message, confirmButtonText: 'Tamam' });
                return;
            }
            $btn.toggleClass('btn-rose', res.isFavorite).toggleClass('btn-outline-secondary', !res.isFavorite)
                .attr('aria-pressed', res.isFavorite ? 'true' : 'false');
            $btn.find('i').attr('class', 'bi ' + (res.isFavorite ? 'bi-heart-fill' : 'bi-heart'));
            $btn.find('span').text(res.isFavorite ? 'Favorilerde' : 'Favorilere ekle');
            Swal.fire({ toast: true, position: 'top-end', icon: 'success', title: res.message, showConfirmButton: false, timer: 3000 });
        })
        .fail(fiAjaxError)
        .always(function () { $btn.prop('disabled', false); });
});
