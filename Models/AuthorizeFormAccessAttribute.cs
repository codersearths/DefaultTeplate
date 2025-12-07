using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Threading.Tasks;
using WebApplication1.Interfacess;

namespace WebApplication1.Models
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
    public class AuthorizeFormAccessAttribute : Attribute, IAsyncAuthorizationFilter
    {
        private readonly string? _formUrl;
        private readonly string? _permissionType;
        public AuthorizeFormAccessAttribute(string? formUrl = null, string? permissionType = null)
        {
            _formUrl = formUrl;
            _permissionType = permissionType;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var httpContext = context.HttpContext;
            var request = httpContext.Request;
            var headers = request.Headers;

            // 1️⃣ Get EmployeeId from header or session
            int? employeeId = null;
            if (headers.ContainsKey("EmployeeId") && int.TryParse(headers["EmpId"], out int emp))
                employeeId = emp;
            else
                employeeId = httpContext.Session.GetInt32("EmpId");

            int UserType = Convert.ToInt32(httpContext.Session.GetInt32("UserType") ?? 0);

            if (employeeId == null)
            {
                context.Result = new JsonResult(new { message = "Session expired or EmployeeId missing." })
                {
                    StatusCode = StatusCodes.Status401Unauthorized
                };
                return;
            }
            string referer = context.HttpContext.Request.Headers["Referer"].ToString();
            string url = "";
            if (!string.IsNullOrEmpty(referer))
            {
                var uri = new Uri(referer);
                url = uri.AbsolutePath.TrimStart('/');
            }

            // 2️⃣ Get FormUrl from header, attribute, or route
            string formUrl = headers.ContainsKey("FormUrl") ? url: _formUrl ?? url;

            if (string.IsNullOrEmpty(formUrl))
            {
                context.Result = new JsonResult(new { message = "FormUrl missing or cannot be resolved." })
                {
                    StatusCode = StatusCodes.Status400BadRequest
                };
                return;
            }

            // 3️⃣ Determine PermissionType
            string permissionType = headers.ContainsKey("PermissionType")
                ? headers["PermissionType"].ToString().ToLower()
                : _permissionType?.ToLower() ?? DetectPermissionType(request.Method, context);

            // Normalize for consistency
            permissionType = permissionType switch
            {
                "create" => "create",
                "update" => "update",
                "delete" => "delete",
                "search" or "view" or "read" => "read",
                "upload" => "upload",
                "download" => "download",
                _ => DetectPermissionType(request.Method, context)
            };
            var authorizationService = context.HttpContext.RequestServices.GetService<IUserAuthorizationService>();
            if (authorizationService == null)
            {
                context.Result = new JsonResult(new { message = "Authorization service unavailable." })
                {
                    StatusCode = StatusCodes.Status500InternalServerError
                };
                return;
            }
            // 4️⃣ Check permission in database
            bool hasAccess = await authorizationService.CheckPagePermission((int)employeeId, 4, formUrl, UserType, permissionType);

            if (!hasAccess)
            {
                context.Result = new JsonResult(new { message = $"Access denied: No {permissionType} rights." })
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
                return;
            }
        }

        private string DetectPermissionType(string httpMethod, AuthorizationFilterContext context)
        {
            var action = context.ActionDescriptor.RouteValues["action"]?.ToLower() ?? "";
            if (action.Contains("add") || action.Contains("create")) return "create";
            if (action.Contains("update")) return "update";
            if (action.Contains("delete")) return "delete";
            if (action.Contains("upload")) return "upload";
            if (action.Contains("download")) return "download";
            if (action.Contains("search") || action.Contains("get") || action.Contains("view") || httpMethod == "GET") return "read";

            return "read";
        }
    }
}
