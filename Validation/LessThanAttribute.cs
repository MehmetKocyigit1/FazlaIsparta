using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace FazlaISPARTA.Validation
{
    /// <summary>
    /// Bu alanın değeri, adı verilen diğer alandan KÜÇÜK olmalı. Örn: [LessThan(nameof(OriginalPrice))]
    /// Sunucu tarafı: IsValid metodu. İstemci tarafı: IClientModelValidator ile HTML'e data-val-lessthan-* attribute'ları
    /// yazılır; wwwroot/js/validation.js içindeki "lessthan" kuralı bunları okuyup tarayıcıda aynı kontrolü yapar.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class LessThanAttribute : ValidationAttribute, IClientModelValidator
    {
        public string OtherProperty { get; }

        public LessThanAttribute(string otherProperty)
        {
            OtherProperty = otherProperty;
            ErrorMessage = "{0}, {1} değerinden küçük olmalıdır.";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var otherInfo = validationContext.ObjectType.GetProperty(OtherProperty);
            if (otherInfo == null)
                return new ValidationResult($"{OtherProperty} alanı bulunamadı.");

            var otherValue = otherInfo.GetValue(validationContext.ObjectInstance);
            if (value == null || otherValue == null)
                return ValidationResult.Success; // Boşluk kontrolü [Required]'ın işi.

            if (value is IComparable comparable && comparable.CompareTo(otherValue) < 0)
                return ValidationResult.Success;

            return new ValidationResult(FormatErrorMessage(validationContext.DisplayName, GetOtherDisplayName(validationContext)));
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            var otherDisplay = context.ModelMetadata.ContainerMetadata?.Properties
                .FirstOrDefault(p => p.PropertyName == OtherProperty)?.GetDisplayName() ?? OtherProperty;

            MergeAttribute(context.Attributes, "data-val", "true");
            MergeAttribute(context.Attributes, "data-val-lessthan", FormatErrorMessage(context.ModelMetadata.GetDisplayName(), otherDisplay));
            MergeAttribute(context.Attributes, "data-val-lessthan-other", "*." + OtherProperty);
        }

        public string FormatErrorMessage(string name, string otherName) => string.Format(ErrorMessageString, name, otherName);

        private string GetOtherDisplayName(ValidationContext ctx)
        {
            var prop = ctx.ObjectType.GetProperty(OtherProperty);
            var display = prop?.GetCustomAttributes(typeof(DisplayAttribute), true).FirstOrDefault() as DisplayAttribute;
            return display?.GetName() ?? OtherProperty;
        }

        private static void MergeAttribute(IDictionary<string, string> attributes, string key, string value)
        {
            if (!attributes.ContainsKey(key)) attributes.Add(key, value);
        }
    }
}
