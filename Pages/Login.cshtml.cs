using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Models;

namespace WebApplication1.Pages
{
    public class LoginModel : PageModel
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool RememberMe { get; set; }
        public void OnGet()
        {
            var email = Request.Cookies["Email"];
            var encryptedPassword = Request.Cookies["PasswordHash"];
            var remember = Request.Cookies["Remember"];

            if (!string.IsNullOrEmpty(email))
                Email = email;

            if (!string.IsNullOrEmpty(encryptedPassword))
                Password = EncryptionHelper.Decrypt(encryptedPassword);

            if (!string.IsNullOrEmpty(remember))
                RememberMe = bool.TryParse(remember, out bool rememberValue) && rememberValue;
        }
    }
}
