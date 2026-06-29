using System.ComponentModel.DataAnnotations;
using Logix.Application.Common;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.Extensions.DependencyInjection;

namespace Logix.Application.Validators
{
    /*public class CustomDateRequiredAttribute : ValidationAttribute
    {
        private readonly string msg;
        private ILocalizationService localization;

        public CustomDateRequiredAttribute(string msg = "")
        {
            this.msg = msg;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var serviceProvider = validationContext.GetService(typeof(IServiceProvider)) as IServiceProvider;
            localization = serviceProvider.GetRequiredService<ILocalizationService>();

            if (value != null)
            {

                DateTime dateValue;
                if (DateTime.TryParseExact(value.ToString(), "yyyy/MM/dd", null, System.Globalization.DateTimeStyles.None, out dateValue)) 
                {
                    return ValidationResult.Success;
                }
                else
                {
                    if (string.IsNullOrEmpty(msg))
                    {
                        return new ValidationResult(ErrorMessage ?? validationContext.DisplayName);
                    }

                    return new ValidationResult(ErrorMessage ?? validationContext.DisplayName + " - " + localization.GetMessagesResource(msg));
                }

            }

            return new ValidationResult(ErrorMessage ?? validationContext.DisplayName);


        }
    }*/


    public class CustomDateRequiredAttribute : ValidationAttribute, IClientModelValidator
    {
        private readonly string msg;
        private ILocalizationService localization;

        public CustomDateRequiredAttribute(string msg = "")
        {
            this.msg = msg;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var serviceProvider = validationContext.GetService(typeof(IServiceProvider)) as IServiceProvider;
            localization = serviceProvider.GetRequiredService<ILocalizationService>();

            if (value != null)
            {
                DateTime dateValue;
                if (DateTime.TryParseExact(value.ToString(), "yyyy/MM/dd", null, System.Globalization.DateTimeStyles.None, out dateValue))
                {
                    return ValidationResult.Success;
                }
                else
                {
                    if (string.IsNullOrEmpty(msg))
                    {
                        return new ValidationResult(ErrorMessage ?? validationContext.DisplayName);
                    }

                    return new ValidationResult(ErrorMessage ?? validationContext.DisplayName + " - " + localization.GetMessagesResource(msg));
                }
            }

            return new ValidationResult(ErrorMessage ?? validationContext.DisplayName);
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            var errorMessage = GetErrorMessage(context);
            context.Attributes.Add("data-val", "true");
            context.Attributes.Add("data-val-customdaterequired", errorMessage);
        }

        private string GetErrorMessage(ClientModelValidationContext context)
        {
            if (string.IsNullOrEmpty(msg))
            {
                return ErrorMessage ?? context.ModelMetadata.GetDisplayName();
            }

            return ErrorMessage ?? context.ModelMetadata.GetDisplayName() + " - " + localization.GetMessagesResource(msg);
        }
    }
}
