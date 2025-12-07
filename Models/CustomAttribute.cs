
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Data.SqlClient;
using System.Data;
using System.IO;
using System.Threading.Tasks;
using WebApplication1.Interfacess;

namespace WebApplication1.Models
{
    public class CustomAttribute
    {
    }
    public class SessionCheck : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var session = context.HttpContext.Session;
            if (session.GetInt32("EmpId") == null)
            {
                var request = context.HttpContext.Request;
                bool isApiCall = request.Path.StartsWithSegments("/api")|| request!.Path!.Value!.Contains("/api/", StringComparison.OrdinalIgnoreCase);
                bool isAjax = request.Headers["X-Requested-With"] == "XMLHttpRequest";
                bool acceptsJson = request.Headers["Accept"].ToString().Contains("application/json");
                if (isApiCall || isAjax || acceptsJson)
                {
                    context.Result = new RedirectResult("/Login");                    
                }
                else
                {
                    context.Result = new RedirectResult("/Login");
                }
                return;
            }
            base.OnActionExecuting(context);
        }
    }

    public class RightsCheckAttribute : ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var session = context.HttpContext.Session;
            var empIdValue = session.GetInt32("EmpId").ToString();
            var UserType = session.GetInt32("UserType").ToString();
            if (string.IsNullOrEmpty(empIdValue))
            {
                HandleUnauthorized(context);
                return;
            }
            int empId = Convert.ToInt32(empIdValue);
            int Type = Convert.ToInt32(UserType);
            var request = context.HttpContext.Request;
            string referer = context.HttpContext.Request.Headers["Referer"].ToString();
            string url = "";
            if (!string.IsNullOrEmpty(referer))
            {
                var uri = new Uri(referer);
                url = uri.AbsolutePath.TrimStart('/');
            }
            var authorizationService = context.HttpContext.RequestServices.GetService<IUserAuthorizationService>();
            if (authorizationService == null || !await authorizationService.AdminRightsCheck(empId, 3, url, Type))
            {
                HandleUnauthorized(context);
                return;
            }
            await next();
        }

        private void HandleUnauthorized(ActionExecutingContext context)
        {
            if (IsApiRequest(context))
            {
                context.Result = new RedirectToPageResult("/Unauthorise");
            }
            else
            {
                context.Result = new RedirectResult("/Login");
            }
        }

        private bool IsApiRequest(ActionExecutingContext context)
        {
            var request = context.HttpContext.Request;
            bool isApiPath = request.Path.StartsWithSegments("/api")|| request!.Path!.Value!.Contains("/api/", StringComparison.OrdinalIgnoreCase);
            bool isAjax = request.Headers["X-Requested-With"] == "XMLHttpRequest";
            bool acceptsJson = request.Headers["Accept"].ToString().Contains("application/json");
            return isApiPath || isAjax || acceptsJson;
        }
    }

    public class SessionOutAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            context.HttpContext.Session.Clear();
            base.OnActionExecuting(context);
        }
    }

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class CheckSessionOutAttributes : Attribute, IAsyncPageFilter
    {
        public async Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
        {
            try
            {
                var httpContext = context.HttpContext;
                httpContext.Session.Clear();
            }
            catch (Exception ex)
            {
                var logger = context.HttpContext.RequestServices.GetService(typeof(ILogger<SessionOutAttribute>)) as ILogger;
                logger?.LogError(ex, "Error while clearing session in SessionOutAttribute");
            }
            await next();
        }

        public Task OnPageHandlerSelectionAsync(PageHandlerSelectedContext context)
        {
            // not used
            return Task.CompletedTask;
        }
    }

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class CheckSessionForPageAttributes : Attribute, IAsyncPageFilter
    {
        public async Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
        {
            var httpContext = context.HttpContext;
            var logger = httpContext.RequestServices.GetService(typeof(ILogger<CheckSessionOutAttributes>)) as ILogger;

            try
            {
                if (httpContext.Session == null)
                {
                    logger?.LogWarning("Session is NULL. Redirecting to Login.");
                    context.Result = new RedirectToPageResult("/Login");
                    return; // stop pipeline
                }
                if (!httpContext.Session.IsAvailable)
                {
                    logger?.LogWarning("Session NOT available. Redirecting to Login.");
                    context.Result = new RedirectToPageResult("/Login");
                    return;
                }
                string? userId = httpContext.Session.GetInt32("EmpId").ToString();
                if (string.IsNullOrEmpty(userId))
                {
                    logger?.LogWarning("Session expired or missing UserId. Redirecting to Login.");
                    context.Result = new RedirectToPageResult("/Login");
                    return;
                }
            }
            catch (Exception ex)
            {
                logger?.LogError(ex, "Error in CheckSessionOutAttributes filter");
                context.Result = new RedirectToPageResult("/Login");
                return;
            }
            await next();
        }

        public Task OnPageHandlerSelectionAsync(PageHandlerSelectedContext context)
        {
            return Task.CompletedTask;
        }
    }

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class RightsCheckForPagesAttribute : Attribute, IAsyncPageFilter
    {
        public async Task OnPageHandlerExecutionAsync(PageHandlerExecutingContext context, PageHandlerExecutionDelegate next)
        {
            var session = context.HttpContext.Session;

            var empIdValue = session.GetInt32("EmpId");
            var userTypeValue = session.GetInt32("UserType");

            if (empIdValue == null || userTypeValue == null)
            {
                context.Result = new RedirectToPageResult("/Login");
                return;
            }
            int empId = empIdValue.Value;
            int userType = userTypeValue.Value;
            string fullUrl = context.HttpContext.Request.Path.Value?.TrimStart('/') ?? "";
            string module = fullUrl.Split('/', StringSplitOptions.RemoveEmptyEntries)
                                   .FirstOrDefault() ?? "";
            var authorizationService =
                context.HttpContext.RequestServices.GetService<IUserAuthorizationService>();
            if (authorizationService == null)
            {
                context.Result = new RedirectToPageResult("/Unauthorise");
                return;
            }
            bool hasRights = await authorizationService.AdminRightsCheck(empId, 3, module, userType);
            if (!hasRights)
            {
                context.Result = new RedirectToPageResult("/Unauthorise");
                return;
            }
            await next();
        }

        public Task OnPageHandlerSelectionAsync(PageHandlerSelectedContext context)
        {
            return Task.CompletedTask;
        }
    }


}
