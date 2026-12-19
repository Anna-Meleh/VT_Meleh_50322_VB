using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Meleh.UI.Areas.Admin.Pages;

// HTML input type=number отправляет дробную часть через точку независимо от языка Windows.
public class FormDecimalModelBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext context)
    {
        var value = context.ValueProvider.GetValue(context.ModelName);
        context.ModelState.SetModelValue(context.ModelName, value);
        var text = value.FirstValue?.Trim().Replace(',', '.');
        if (decimal.TryParse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out var number))
            context.Result = ModelBindingResult.Success(number);
        else
            context.ModelState.TryAddModelError(context.ModelName, "Введите корректную цену, например 1234.56.");
        return Task.CompletedTask;
    }
}
