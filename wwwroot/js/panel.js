// Fazla Isparta – Admin ve İşletme paneli ortak JavaScript'i

$(function () {
    // Kenar çubuğunda bulunulan sayfanın menü öğesini "active" yap.
    var path = window.location.pathname.toLowerCase().replace(/\/index$/, '').replace(/\/$/, '');
    $('.sidebar-menu a.nav-link').each(function () {
        var href = ($(this).attr('href') || '').toLowerCase().replace(/\/index$/, '').replace(/\/$/, '');
        if (href && (path === href || path.indexOf(href + '/') === 0)) {
            $(this).addClass('active');
        }
    });
    // Hiçbiri eşleşmediyse (ör. /Admin) ilk öğeyi (Dashboard) seç.
    if ($('.sidebar-menu a.nav-link.active').length === 0) {
        $('.sidebar-menu a.nav-link').first().addClass('active');
    }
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
