using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace FazlaISPARTA.Validation
{
    /// <summary>
    /// Tarih geçmişte olamaz. Formdaki tarih Türkiye saatiyle girilir; karşılaştırma da Türkiye saatine göre yapılır.
    /// <see cref="ToleranceMinutes"/>: form doldurulurken geçen kısa süre için tolerans.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class NotInPastAttribute : ValidationAttribute, IClientModelValidator
    {
        public int ToleranceMinutes { get; set; } = 5;

        public NotInPastAttribute()
        {
            ErrorMessage = "{0} geçmiş bir zaman olamaz.";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is not DateTime date) return ValidationResult.Success;

            var time = validationContext.GetService(typeof(Services.Interfaces.ITimeService)) as Services.Interfaces.ITimeService;
            var nowLocal = time?.LocalNow ?? DateTime.Now;

            return date >= nowLocal.AddMinutes(-ToleranceMinutes)
                ? ValidationResult.Success
                : new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            context.Attributes.TryAdd("data-val", "true");
            context.Attributes.TryAdd("data-val-notinpast", FormatErrorMessage(context.ModelMetadata.GetDisplayName()));
            context.Attributes.TryAdd("data-val-notinpast-tolerance", ToleranceMinutes.ToString());
        }
    }
}
