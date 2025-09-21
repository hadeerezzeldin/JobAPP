using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Newtonsoft.Json;

namespace JopApp.Infrastructure.Helper
{
    public class JsonFormDataBinder<T> : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
          if(bindingContext == null)
                throw new ArgumentException(nameof(bindingContext));
            var modelName = bindingContext.ModelName;
            var valueProviderResult = bindingContext.ValueProvider.GetValue(modelName);
            if (valueProviderResult == ValueProviderResult.None)
            {
                bindingContext.Result = ModelBindingResult.Success(new List<T>());
                return Task.CompletedTask;
            }

            var value = valueProviderResult.FirstValue;

            if (String.IsNullOrEmpty(value))
            {
                bindingContext.Result = ModelBindingResult.Success(new List<T>());
                return Task.CompletedTask;
            }

            try
            {
                var trimmed = value.Trim();
                List<T>? result;
                if (trimmed.StartsWith("["))
                {
                    result = JsonConvert.DeserializeObject<List<T>>(value);

                }else if (trimmed.StartsWith("{"))
                {
                    var single = JsonConvert.DeserializeObject<T>(value);
                    result = new List<T> { single };
                } else
                {
                    result = JsonConvert.DeserializeObject<List<T>>(value);

                }
                bindingContext.Result = ModelBindingResult.Success(result);
            }
            catch (Exception ex)
            {
                bindingContext.ModelState.TryAddModelError("Inavalid ModelName:", $"{modelName}, {ex.Message}");
                bindingContext.Result = ModelBindingResult.Failed();


            }
            return Task.CompletedTask;
        }
    }
}
