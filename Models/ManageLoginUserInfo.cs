
using WebApplication1.API_Request_Model;
using WebApplication1.Models;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;

namespace WebApplication1.Models
{
    public class ManageLoginUserInfo
    {
        public static void _SetCookiesSession(HttpContext httpContext, Employee employee, LoginRequest requests,string menus)
        {
            // Now you can use the passed httpContext
            httpContext.Session.SetInt32("EmpId", employee.EId);
            httpContext.Session.SetString("EmpCode", employee.ECode);
            httpContext.Session.SetString("EmpName", employee.EmpName);
            httpContext.Session.SetString("EmpEmail", employee.EEmail);
            httpContext.Session.SetString("PasswordHash", employee.e_password);
            httpContext.Session.SetInt32("UserType", employee.status);
            httpContext.Session.SetInt32("org_id", employee.org_id);
            httpContext.Session.SetString("Emp_Image", employee.EImage);
            httpContext.Session.SetString("Emp_Image", employee.EImage);
            httpContext.Session.SetString("RoleName", string.Join(", ", employee.ApplicationRoleName));
            httpContext.Session.SetString("menu", menus);

            if (requests.remeberMe == Convert.ToBoolean(1))
            {
                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Secure = httpContext.Request.IsHttps,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTime.UtcNow.AddDays(7)
                };
                string encryptedPassword = EncryptionHelper.Encrypt(requests.password);
                httpContext.Response.Cookies.Append("PasswordHash", encryptedPassword, cookieOptions);
                httpContext.Response.Cookies.Append("Email", employee.EEmail, cookieOptions);
                httpContext.Response.Cookies.Append("Remember", requests.remeberMe.ToString(), cookieOptions);
                httpContext.Response.Cookies.Append("Userid", employee.EId.ToString());
            }
            else
            {
                httpContext.Response.Cookies.Delete("PasswordHash");
                httpContext.Response.Cookies.Delete("Email");
                httpContext.Response.Cookies.Delete("Remember");
                httpContext.Response.Cookies.Delete("Userid");
            }
        }

        public static void _AddTokentoCookies(HttpContext httpContext, string token)
        {
            // Now you can use the passed httpContext
            httpContext.Session.SetString("accessToken", token);
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = httpContext.Request.IsHttps,
                SameSite = SameSiteMode.Strict,
                Expires = DateTime.UtcNow.AddDays(7)
            };

            httpContext.Response.Cookies.Append("accessToken", token, cookieOptions);
        }

    }
}
