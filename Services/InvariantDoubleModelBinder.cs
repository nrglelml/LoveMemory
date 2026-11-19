using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace LoveMemory.Services;

/// <summary>
/// Form değerlerindeki double sayıları kültürden bağımsız (nokta ondalık ayırıcı) okur.
/// Sunucu tr-TR kültüründe çalışınca "36.92" değeri 3692 olarak okunuyordu;
/// tarayıcı (input type=number, gizli alanlar) her zaman nokta gönderir.
/// </summary>
public class InvariantDoubleModelBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var valueResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
        if (valueResult == ValueProviderResult.None)
        {
            return Task.CompletedTask;
        }

        bindingContext.ModelState.SetModelValue(bindingContext.ModelName, valueResult);

        var raw = valueResult.FirstValue?.Trim();
        if (string.IsNullOrEmpty(raw))
        {
            if (bindingContext.ModelMetadata.IsReferenceOrNullableType)
            {
                bindingContext.Result = ModelBindingResult.Success(null);
            }
            return Task.CompletedTask;
        }

        // Kullanıcı elle virgüllü yazarsa da kabul et ("36,92" → 36.92)
        var normalized = raw.Replace(',', '.');

        if (double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
        {
            bindingContext.Result = ModelBindingResult.Success(value);
        }
        else
        {
            bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, "Geçerli bir sayı gir.");
        }

        return Task.CompletedTask;
    }
}

public class InvariantDoubleModelBinderProvider : IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context)
    {
        var type = context.Metadata.UnderlyingOrModelType;
        return type == typeof(double) ? new InvariantDoubleModelBinder() : null;
    }
}
