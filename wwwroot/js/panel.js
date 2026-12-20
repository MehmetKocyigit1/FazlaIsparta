// Fazla Isparta – Admin ve İşletme paneli ortak JavaScript'i

$(function () {
    // Kenar çubuğunda bulunulan sayfanın menü öğesini "active" yap.
    // En uzun eşleşen bağlantı seçilir; böylece /Isletme (dashboard) her sayfada seçili görünmez.
    var path = window.location.pathname.toLowerCase().replace(/\/index$/, '').replace(/\/$/, '');
    var best = null, bestLen = -1;
    $('.sidebar-menu a.nav-link').each(function () {
        var href = ($(this).attr('href') || '').toLowerCase().replace(/\/index$/, '').replace(/\/$/, '');
        if (href && (path === href || path.indexOf(href + '/') === 0) && href.length > bestLen) {
            best = this; bestLen = href.length;
        }
    });
    $(best || $('.sidebar-menu a.nav-link').first()).addClass('active');
});

// DataTables için Türkçe dil ayarları. Tablolar oluşturulurken: language: fiDataTablesTr
window.fiDataTablesTr = {
    emptyTable: 'Kayıt bulunamadı',
    info: '_TOTAL_ kayıttan _START_ - _END_ arası gösteriliyor',
    infoEmpty: 'Kayıt yok',
    infoFiltered: '(_MAX_ kayıt içinden filtrelendi)',
    lengthMenu: 'Sayfada _MENU_ kayıt göster',
    loadingRecords: 'Yükleniyor...',
    processing: 'İşleniyor...',
    search: 'Ara:',
    zeroRecords: 'Eşleşen kayıt bulunamadı',
    paginate: { first: 'İlk', last: 'Son', next: 'Sonraki', previous: 'Önceki' }
};

// AntiForgery token'ı (layout'taki gizli formdan)
function fiToken() {
    return $('input[name="__RequestVerificationToken"]').first().val();
}

/**
 * Sunucu taraflı (serverSide: true) DataTables kurulumu. Tüm panel tabloları bunu kullanır.
 * DataTables her sayfa/arama/sıralama değişiminde url'ye POST ile JSON gönderir
 * (draw, start, length, search, order, columns); sunucu { draw, recordsTotal, recordsFiltered, data } döner.
 */
function fiDataTable(selector, url, columns, options) {
    return new DataTable(selector, $.extend({
        serverSide: true,
        processing: true,
        responsive: true,
        pageLength: 10,
        lengthMenu: [10, 25, 50],
        language: window.fiDataTablesTr,
        order: [],
        ajax: {
            url: url,
            type: 'POST',
            contentType: 'application/json',
            headers: { 'RequestVerificationToken': fiToken() },
            data: function (d) { return JSON.stringify(d); },
            error: function () {
                Swal.fire({ icon: 'error', title: 'Tablo yüklenemedi', text: 'Lütfen sayfayı yenileyin.', confirmButtonText: 'Tamam' });
            }
        },
        columns: columns
    }, options || {}));
}

/**
 * SweetAlert onayı + AJAX POST + sonuç mesajı. Silme, onaylama gibi tüm panel işlemleri bunu kullanır.
 * onSuccess: işlem başarılıysa çağrılır (ör. tabloyu yenilemek için).
 */
function fiConfirmPost(opts, onSuccess) {
    Swal.fire({
        icon: opts.icon || 'warning',
        title: opts.title,
        text: opts.text,
        showCancelButton: true,
        confirmButtonText: opts.confirmText || 'Evet',
        cancelButtonText: 'Vazgeç',
        confirmButtonColor: opts.danger ? '#C2335C' : undefined
    }).then(function (choice) {
        if (!choice.isConfirmed) return;
        $.post(opts.url, opts.data || {})
            .done(function (res) {
                Swal.fire({
                    icon: res.success ? 'success' : 'error',
                    title: res.success ? 'Tamamlandı' : 'İşlem yapılamadı',
                    text: res.message,
                    confirmButtonText: 'Tamam'
                });
                if (res.success && onSuccess) onSuccess(res);
            })
            .fail(function () {
                Swal.fire({ icon: 'error', title: 'Bağlantı hatası', text: 'İşlem tamamlanamadı. Lütfen tekrar deneyin.', confirmButtonText: 'Tamam' });
            });
    });
}

// HTML'e yazarken güvenli metin (XSS'e karşı)
function fiEsc(text) {
    return $('<div>').text(text == null ? '' : text).html();
}

// Rezervasyon durumuna göre rozet (StatusBadge Html Helper'ın JS karşılığı; DataTables satırları JS ile çizildiği için)
function fiStatusBadge(status, text) {
    var css = { Pending: 'text-bg-warning', Completed: 'text-bg-success', Cancelled: 'text-bg-secondary', NoShow: 'text-bg-danger',
                Active: 'text-bg-success', SoldOut: 'text-bg-warning', Closed: 'text-bg-secondary' }[status] || 'text-bg-light';
    return '<span class="badge rounded-pill ' + css + '">' + fiEsc(text) + '</span>';
}

// Rezervasyon tutarı hücresi: öğrenci fiyatı uygulandıysa küçük rozet ekler.
function fiPriceCell(price, type, row) {
    return fiEsc(price) + (row.isStudentPrice ? ' <span class="badge fi-student-badge"><i class="bi bi-mortarboard-fill"></i> öğrenci</span>' : '');
}
