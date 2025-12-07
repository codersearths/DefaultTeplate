using WebApplication1.Models;

namespace WebApplication1.Services
{
    public class RecaptchaServices
    {
        private readonly IConfiguration _config;
        private readonly HttpClient _http;

        public RecaptchaServices(IConfiguration config, HttpClient http)
        {
            _config = config;
            _http = http;
        }

        public async Task<bool> VerifyRecaptcha(string token)
        {
            try
            {
                var secret = _config["GoogleReCaptcha:SecreateKey"];
                var expectedActions = _config.GetSection("GoogleReCaptcha:ExpectedAction").Get<string[]>();
                var values = new Dictionary<string, string>
                {
                      { "secret", secret! },
                      { "response", token }
                };
                var content = new FormUrlEncodedContent(values);
                var response = await _http.PostAsync("https://www.google.com/recaptcha/api/siteverify", content);
                if (!response.IsSuccessStatusCode)
                    return false;
                var json = await response.Content.ReadAsStringAsync();
                var result = Newtonsoft.Json.JsonConvert.DeserializeObject<RecaptchaResponse>(json);
                if (result == null)
                    return false;
                if (!result.success || result.score < 0.5)
                    return false;
                if (expectedActions != null && expectedActions.Length > 0)
                {
                    string action = (string)result.action;
                    bool isActionValid = Array.Exists(expectedActions, a => string.Equals(a, action, StringComparison.OrdinalIgnoreCase));
                    if (!isActionValid) return false;
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}

