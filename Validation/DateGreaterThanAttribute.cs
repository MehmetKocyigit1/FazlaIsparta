using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace FazlaISPARTA.Validation
{
    /// <summary>
    /// Bu tarih, adı verilen diğer tarihten SONRA olmalı. Örn: teslim bitişi > teslim başlangıcı.
    /// İstemci tarafındaki karşılığı validation.js içindeki "dategreaterthan" kuralıdır.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class DateGreaterThanAttribute : ValidationAttribute, IClientModelValidator
    {
        public string OtherProperty { get; }

        public DateGreaterThanAttribute(string otherProperty)
        {
            OtherProperty = otherProperty;
            ErrorMessage = "{0}, {1} tarihinden sonra olmalıdır.";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var otherInfo = validationContext.ObjectType.GetProperty(OtherProperty);
            if (otherInfo == null)
                return new ValidationResult($"{OtherProperty} alanı bulunamadı.");

            if (value is not DateTime date || otherInfo.GetValue(validationContext.ObjectInstance) is not DateTime other)
                return ValidationResult.Success;

            return date > other
                ? ValidationResult.Success
                : new ValidationResult(string.Format(ErrorMessageString, validationContext.DisplayName, GetOtherDisplayName(otherInfo)));
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            var otherDisplay = context.ModelMetadata.ContainerMetadata?.Properties
                .FirstOrDefault(p => p.PropertyName == OtherProperty)?.GetDisplayName() ?? OtherProperty;

            context.Attributes.TryAdd("data-val", "true");
            context.Attributes.TryAdd("data-val-dategreaterthan", string.Format(ErrorMessageString, context.ModelMetadata.GetDisplayName(), otherDisplay));
            context.Attributes.TryAdd("data-val-dategreaterthan-other", "*." + OtherProperty);
        }

        private static string GetOtherDisplayName(System.Reflection.PropertyInfo prop)
        {
            var display = prop.GetCustomAttributes(typeof(DisplayAttribute), true).FirstOrDefault() as DisplayAttribute;
            return display?.GetName() ?? prop.Name;
        }
    }
}
