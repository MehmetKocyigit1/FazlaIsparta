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
