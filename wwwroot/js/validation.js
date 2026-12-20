// Custom validation attribute'larının İSTEMCİ tarafı karşılıkları.
// Sunucudaki her attribute HTML'e data-val-<kural> yazar; burada aynı adla bir jQuery Validation kuralı tanımlayıp
// unobtrusive adapter ile bağlıyoruz. Böylece form gönderilmeden tarayıcıda aynı kontrol yapılır.
(function ($) {
    if (!$.validator || !$.validator.unobtrusive) return;

    // "*.OriginalPrice" → aynı formdaki OriginalPrice alanını bul
    function findOther(element, other) {
        var name = other.replace('*.', '');
        var prefix = element.name.substr(0, element.name.lastIndexOf('.') + 1);
        return $(element.form).find(':input[name="' + prefix + name + '"]');
    }

    // ---- LessThan: bu değer < diğer alan ----
    $.validator.addMethod('lessthan', function (value, element, params) {
        if (!value) return true;
        var otherVal = findOther(element, params.other).val();
        if (!otherVal) return true;
        return parseFloat(value.replace(',', '.')) < parseFloat(otherVal.replace(',', '.'));
    });
    $.validator.unobtrusive.adapters.add('lessthan', ['other'], function (options) {
        options.rules.lessthan = { other: options.params.other };
        options.messages.lessthan = options.message;
    });

    // ---- DateGreaterThan: bu tarih > diğer tarih ----
    $.validator.addMethod('dategreaterthan', function (value, element, params) {
        if (!value) return true;
        var otherVal = findOther(element, params.other).val();
        if (!otherVal) return true;
        return new Date(value) > new Date(otherVal);
    });
    $.validator.unobtrusive.adapters.add('dategreaterthan', ['other'], function (options) {
        options.rules.dategreaterthan = { other: options.params.other };
        options.messages.dategreaterthan = options.message;
    });

    // ---- NotInPast: tarih şu andan önce olamaz ----
    $.validator.addMethod('notinpast', function (value, element, params) {
        if (!value) return true;
        var tolerance = parseInt(params.tolerance || '0', 10) * 60 * 1000;
        return new Date(value).getTime() >= Date.now() - tolerance;
    });
    $.validator.unobtrusive.adapters.add('notinpast', ['tolerance'], function (options) {
        options.rules.notinpast = { tolerance: options.params.tolerance };
        options.messages.notinpast = options.message;
    });

    // ---- MustBeTrue: onay kutusu işaretli olmalı ----
    $.validator.addMethod('mustbetrue', function (value, element) {
        return element.checked;
    });
    $.validator.unobtrusive.adapters.addBool('mustbetrue');

    // ---- StudentEmail: alan adı .edu.tr ile bitmeli ----
    $.validator.addMethod('studentemail', function (value) {
        if (!value) return true;
        var at = value.lastIndexOf('@');
        if (at <= 0) return false;
        var domain = value.substr(at + 1).trim().toLowerCase();
        return domain.length > 7 && domain.slice(-7) === '.edu.tr';
    });
    $.validator.unobtrusive.adapters.addBool('studentemail');

    // Bağımlı alan değişince diğer alanı yeniden doğrula (ör. normal fiyat değişince indirimli fiyat kontrolü güncellensin)
    $(document).on('change', 'input', function () {
        var $form = $(this.form);
        if (!$form.length || !$form.data('validator')) return;
        $form.find('[data-val-lessthan-other], [data-val-dategreaterthan-other]').each(function () {
            if ($(this).val()) $(this).valid();
        });
    });
})(jQuery);
