using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace GencPusula.Web.Services;

public class TrDateModelBinderProvider : IModelBinderProvider
{
    public IModelBinder? GetBinder(ModelBinderProviderContext context) =>
        context.Metadata.ModelType == typeof(DateTime) || context.Metadata.ModelType == typeof(DateTime?)
            ? new TrDateModelBinder()
            : null;
}

public class TrDateModelBinder : IModelBinder
{
    private static readonly string[] Bicimler = { "dd.MM.yyyy", "d.M.yyyy", "yyyy-MM-dd" };

    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var degerSonucu = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);
        if (degerSonucu == ValueProviderResult.None)
            return Task.CompletedTask;

        bindingContext.ModelState.SetModelValue(bindingContext.ModelName, degerSonucu);
        var metin = degerSonucu.FirstValue?.Trim();

        if (string.IsNullOrWhiteSpace(metin))
        {
            if (bindingContext.ModelType == typeof(DateTime?))
                bindingContext.Result = ModelBindingResult.Success(null);
            return Task.CompletedTask;
        }

        if (DateTime.TryParseExact(metin, Bicimler, CultureInfo.InvariantCulture, DateTimeStyles.None, out var tarih)
            || DateTime.TryParse(metin, CultureInfo.GetCultureInfo("tr-TR"), DateTimeStyles.None, out tarih))
        {
            bindingContext.Result = ModelBindingResult.Success(tarih);
            return Task.CompletedTask;
        }

        bindingContext.ModelState.AddModelError(bindingContext.ModelName, "Geçerli bir tarih giriniz.");
        bindingContext.Result = ModelBindingResult.Failed();
        return Task.CompletedTask;
    }
}
