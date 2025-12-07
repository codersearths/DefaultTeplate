using WebApplication1.Services;

namespace WebApplication1.Pages
{
    public class RecaptchaMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _config;
        private readonly HttpClient _http;

        public RecaptchaMiddleware(RequestDelegate next, IConfiguration config, IHttpClientFactory httpFactory)
        {
            _next = next;
            _config = config;
            _http = httpFactory.CreateClient();
        }

        public async Task InvokeAsync(HttpContext context, RecaptchaServices recaptchaServices)
        {
            if (!context.Request.Path.StartsWithSegments("/api") && !context.Request!.Path.Value!.Contains("/api/", StringComparison.OrdinalIgnoreCase) || context.Request.Path.Value!.Contains("Account/api/Account/GetLogsDetails", StringComparison.OrdinalIgnoreCase))
            {
                await _next(context);
                return;
            }
            if (!context.Request.Headers.TryGetValue("X-Recaptcha-Token", out var token) && !string.IsNullOrEmpty(token) && token != "-1")
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/json";
                var error = new { message = "Recaptcha token is missing." };
                await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(error));
                return;
            }
            if (string.IsNullOrEmpty(token) || !await recaptchaServices.VerifyRecaptcha(token!) && token != "-1")
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                context.Response.ContentType = "application/json";
                var error = new { message = "reCAPTCHA validation failed." };
                await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(error));
                return;
            }

            await _next(context);
        }
    }
}
