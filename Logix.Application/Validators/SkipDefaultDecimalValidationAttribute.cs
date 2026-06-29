using System.ComponentModel.DataAnnotations;

namespace Logix.Application.Validators
{
    public class SkipDefaultDecimalValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            // Skip the default validation for decimal properties
            var val = value;
            if (val != null)
            {
                Console.WriteLine($"--- val: {val}");
            }
            if (validationContext.ObjectType.GetProperty(validationContext.MemberName)?.PropertyType == typeof(decimal))
            {
                return ValidationResult.Success;
            }

            return base.IsValid(value, validationContext);
        }
    }
}
