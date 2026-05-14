using System.Globalization;
using VendingNetwork.Web.Services;

namespace VendingNetwork.Web.Middleware
{
    /// <summary>
    /// Middleware для переключения языка интерфейса.
    /// Поддерживает: QueryString (?lang=en), Cookie, fallback = ru.
    /// </summary>
    public class LanguageMiddleware
    {
        private readonly RequestDelegate _next;

        public LanguageMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext context, LocalizationService loc)
        {
            // 1. Сначала смотрим QueryString
            var lang = context.Request.Query["lang"].FirstOrDefault();

            // 2. Потом Cookie
            if (string.IsNullOrEmpty(lang))
                lang = context.Request.Cookies["app_lang"];

            // 3. Если не нашли — русский по умолчанию
            if (string.IsNullOrEmpty(lang) || (lang != "ru" && lang != "en"))
                lang = "ru";

            // Устанавливаем культуру (для форматов дат/чисел)
            var culture = new CultureInfo(lang == "en" ? "en-US" : "ru-RU");
            CultureInfo.CurrentCulture = culture;
            CultureInfo.CurrentUICulture = culture;

            // Передаём язык в сервис локализации
            loc.SetLanguage(lang);

            // Запоминаем выбор в Cookie на 30 дней
            context.Response.Cookies.Append("app_lang", lang, new CookieOptions
            {
                MaxAge = TimeSpan.FromDays(30),
                HttpOnly = false
            });

            await _next(context);
        }
    }
}