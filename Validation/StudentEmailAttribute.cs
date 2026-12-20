using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace FazlaISPARTA.Validation
{
    /// <summary>
    /// E-posta bir üniversite (öğrenci) adresi olmalı: alan adı ".edu.tr" ile bitmeli. Örn: 2112xxxx@ogr.universite.edu.tr
    /// Sunucu tarafı IsValid ile, istemci tarafı validation.js içindeki "studentemail" kuralıyla kontrol edilir.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class StudentEmailAttribute : ValidationAttribute, IClientModelValidator
    {
        public const string RequiredSuffix = ".edu.tr";

        public StudentEmailAttribute()
        {
            ErrorMessage = "Üniversitenin verdiği .edu.tr uzantılı öğrenci e-postanızı girin.";
        }

        /// <summary>Kontrolün kendisi; servis de aynı metodu kullanır (tek yerde tanımlı).</summary>
        public static bool IsStudentEmail(string? email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            var at = email.Trim().LastIndexOf('@');
            if (at <= 0 || at == email.Trim().Length - 1) return false;
            var domain = email.Trim().Substring(at + 1).ToLowerInvariant();
            return domain.EndsWith(RequiredSuffix) && domain.Length > RequiredSuffix.Length;
        }

        public override bool IsValid(object? value) =>
            value == null || IsStudentEmail(value as string); // Boşluk kontrolü [Required]'ın işi.

        public void AddValidation(ClientModelValidationContext context)
        {
            if (!context.Attributes.ContainsKey("data-val")) context.Attributes.Add("data-val", "true");
            context.Attributes["data-val-studentemail"] = FormatErrorMessage(context.ModelMetadata.GetDisplayName());
        }
    }
}
