using EMPLOYEE.APP;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace EMPLOYEE.API
{
public class AuthenticationMiddleware
{
        private readonly RequestDelegate _next;
        public AuthenticationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IAuthenticationCookiService _AuthCookService)
        {
            var user = context.User;
            string? Companyname = context.Request.Headers["Companyname"];

            var principal = _AuthCookService.UserAuthentication(Companyname);

            await context.SignInAsync(principal);

            context.User = principal;

            var isAuthAfter = context.User.Identity?.IsAuthenticated;

            await _next(context);
        }
    }
}
    