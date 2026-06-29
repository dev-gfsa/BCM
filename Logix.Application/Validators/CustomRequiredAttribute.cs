using System.ComponentModel.DataAnnotations;
using Logix.Application.Common;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.Extensions.DependencyInjection;
namespace Logix.Application.Validators
{
    /* public class CustomRequiredAttribute : ValidationAttribute
     {
         private readonly string msg;
         private ILocalizationService localization;

         public CustomRequiredAttribute(string msg ="")
         {
             this.msg = msg;
         }

         protected override ValidationResult IsValid(object value, ValidationContext validationContext)
         {
             var serviceProvider = validationContext.GetService(typeof(IServiceProvider)) as IServiceProvider;
              localization = serviceProvider.GetRequiredService<ILocalizationService>();

             if (value == null)
             {
                 if (string.IsNullOrEmpty(msg))
                 {
                     return new ValidationResult(ErrorMessage ?? validationContext.DisplayName);
                 }

                 return new ValidationResult(ErrorMessage ?? validationContext.DisplayName + " - " + localization.GetMessagesResource(msg));
             }

             return ValidationResult.Success;
         }
     }*/



    public class CustomRequiredAttribute : ValidationAttribute, IClientModelValidator
    {
        private readonly string msg;
        private ILocalizationService localization;

        public CustomRequiredAttribute(string msg = "")
        {
            this.msg = msg;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var serviceProvider = validationContext.GetService(typeof(IServiceProvider)) as IServiceProvider;
            localization = serviceProvider.GetRequiredService<ILocalizationService>();

            if (value == null)
            {
                if (string.IsNullOrEmpty(msg))
                {
                    return new ValidationResult(ErrorMessage ?? validationContext.DisplayName);
                }

                return new ValidationResult(ErrorMessage ?? validationContext.DisplayName + " - " + localization.GetMessagesResource(msg));
            }

            return ValidationResult.Success;
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            MergeAttribute(context.Attributes, "data-val", "true");
            MergeAttribute(context.Attributes, "data-val-customrequired", GetErrorMessage(context));
        }

        private string GetErrorMessage(ClientModelValidationContext context)
        {
            var displayName = context.ModelMetadata.GetDisplayName();
            if (string.IsNullOrEmpty(msg))
            {
                return ErrorMessage ?? displayName;
            }

            // You may need to adjust this code based on how you handle localization on the client-side
            return ErrorMessage ?? displayName + " - " + localization.GetMessagesResource(msg);
        }

        private bool MergeAttribute(IDictionary<string, string> attributes, string key, string value)
        {
            if (attributes.ContainsKey(key))
            {
                return false;
            }

            attributes.Add(key, value);
            return true;
        }
    }
}
