using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Logix.Application.Validators
{
    /*public class CustomDecimalModelBinderProvider : IModelBinderProvider
    {
        public IModelBinder GetBinder(ModelBinderProviderContext context)
        {
            if (context.Metadata.ModelType == typeof(decimal))
            {
                return new BinderTypeModelBinder(typeof(CustomDecimalModelBinder));
            }

            return null;
        }
    }

    public class CustomDecimalModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            var modelName = bindingContext.ModelName;
            var valueProviderResult = bindingContext.ValueProvider.GetValue(modelName);
            var propertyName = "Credit"; // Replace with the actual property name
            if (bindingContext.ModelState.ContainsKey(propertyName))
            {
                var modelStateEntry = bindingContext.ModelState[propertyName];

                if (modelStateEntry.Errors != null)
                {
                    // The property has validation errors
                    var errors = modelStateEntry.Errors;

                    // Process the errors or take appropriate action
                    // ...
                }
            }
            if (valueProviderResult != ValueProviderResult.None)
            {
                var valueAsString = valueProviderResult.FirstValue;
                //valueAsString = valueAsString?.Replace("٬",".");
                var ch = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
                valueAsString = valueAsString?.Replace("٫", ".");

                if (decimal.TryParse(valueAsString, NumberStyles.Number, CultureInfo.InvariantCulture, out var originalValue))
                {
                    // Format the value based on the current culture
                    var formattedValue = originalValue.ToString("N", CultureInfo.CurrentCulture);

                    var formattedValueProviderResult = new ValueProviderResult(formattedValue, valueProviderResult.Culture);
                    bindingContext.ModelState.ClearValidationState(modelName);
                    //bindingContext.ValueProvider.SetValue(modelName, formattedValueProviderResult);
                    bindingContext.ModelState.SetModelValue(modelName, formattedValueProviderResult);
                    bindingContext.Result = ModelBindingResult.Success(formattedValue);


                    if (bindingContext.ModelState.ContainsKey(modelName))
                    {
                        var modelStateEntry = bindingContext.ModelState[modelName];

                        if (modelStateEntry.Errors != null)
                        {
                            // The property has validation errors
                            var errors = modelStateEntry.Errors;

                            // Process the errors or take appropriate action
                            // ...
                        }
                    }
                    return Task.CompletedTask;
                }


                
            }

            bindingContext.Result = ModelBindingResult.Failed();
            return Task.CompletedTask;
        }
    }*/
    public class CustomDecimalModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            var modelName = bindingContext.ModelName;
            var valueProviderResult = bindingContext.ValueProvider.GetValue(modelName);
            if (valueProviderResult != ValueProviderResult.None)
            {
                var valueAsString = valueProviderResult.FirstValue;
                valueAsString = valueAsString?.Replace("٫", ".");

                // Modify the input value format based on the current culture
                if (decimal.TryParse(valueAsString, NumberStyles.Number, CultureInfo.InvariantCulture, out var originalValue))
                {
                    // Format the value based on the current culture
                    var formattedValue = originalValue.ToString("N", CultureInfo.CurrentCulture);
                    var formattedValueProviderResult = new ValueProviderResult(formattedValue, valueProviderResult.Culture);
                    bindingContext.ModelState.ClearValidationState(modelName);
                    //bindingContext.ValueProvider.SetValue(modelName, formattedValueProviderResult);
                    bindingContext.ModelState.SetModelValue(modelName, formattedValueProviderResult);
                    bindingContext.Result = ModelBindingResult.Success(formattedValue);
                    return Task.CompletedTask;
                }
            }

            bindingContext.Result = ModelBindingResult.Failed();
            return Task.CompletedTask;
        }
    }
}
