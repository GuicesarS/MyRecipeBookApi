using MyRecipeBook.Domain.Extensions;
using System.Globalization;
namespace MyRecipeBook.API.Middleware;
public class CultureMiddleware
{
    private readonly RequestDelegate _next;
    public CultureMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    public async Task Invoke(HttpContext context)
    {
        // Get all supported cultures (languages and formats)
        var supportedCultures = CultureInfo.GetCultures(CultureTypes.AllCultures).ToList();

        // Get the preferred language from the user's browser request
        var requestedCulture = context.Request.Headers.AcceptLanguage.FirstOrDefault();

        // Set default culture
        var cultureInfo = new CultureInfo("en");

        // Check if a valid culture was requested and if it's supported
        if (requestedCulture.NotEmpty()
            && supportedCultures.Exists(c => c.Name.Equals(requestedCulture)))
        {
            // Use the requested culture instead of default
            cultureInfo = new CultureInfo(requestedCulture);
        }

        // Apply selected culture to number, date formats and interface (UI)
        CultureInfo.CurrentCulture = cultureInfo;
        CultureInfo.CurrentUICulture = cultureInfo;

        await _next(context); // Call the next middleware or go to controller
    }
}