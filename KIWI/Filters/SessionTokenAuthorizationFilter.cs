using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using KIWI.Services;

namespace KIWI.Filters
{
    public class SessionTokenAuthorizationFilter : IAsyncActionFilter
    {
        private readonly ISessionTokenService _sessionTokenService;

        public SessionTokenAuthorizationFilter(ISessionTokenService sessionTokenService)
        {
            _sessionTokenService = sessionTokenService;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            string controller = Convert.ToString(context.RouteData.Values["controller"]) ?? string.Empty;
            string action = Convert.ToString(context.RouteData.Values["action"]) ?? string.Empty;
            if (controller.Equals("Account", StringComparison.OrdinalIgnoreCase) &&
                action.Equals("Login", StringComparison.OrdinalIgnoreCase))
            {
                await next();
                return;
            }
            if((controller == "TenantManagement" && action == "CreateSuperAdmin"))
            {
                await next();
            }

            int? userId = context.HttpContext.Session.GetInt32("UserId");
            string? token = context.HttpContext.Session.GetString("TokenNumber");
            if (userId is null || string.IsNullOrWhiteSpace(token) || !_sessionTokenService.IsCurrent(userId.Value, token))
            {
                context.HttpContext.Session.Clear();
                context.Result = new RedirectToActionResult("Login", "Account", null);
                return;
            }

            await next();
        }
    }
}
