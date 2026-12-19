using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace EMPLOYEE_API.Middleware
{
public class AuthenticationMiddleware
{
        private readonly RequestDelegate _next;
        public AuthenticationMiddleware(RequestDelegate next){
            _next = next;
        }
        //public async Task InvokeAsync(HttpContext context)    
        //{
        //    string? UserName = context.Request.Headers["UserName"];
        //    Console.WriteLine($"I am inside authentication middleware");
        //    if (UserName != "Yash")
        //    {
        //        context.Response.StatusCode = 401;
        //        await context.Response.WriteAsync("UnAuthenticated User___________");
        //        return;
        //    }
        //    else
        //    {
        //        await _next(context);
        //    }
        //}
        // step - 2
        public async Task InvokeAsync(HttpContext context)
        {
            //var username = context.Request.Headers["Username"];
            var Companyname = context.Request.Headers["Companyname"];

            var isAuthBefore = context.User.Identity?.IsAuthenticated;
            if (Companyname == "jio")
            {
                var claims = new List<Claim>()
                {
                    new Claim(ClaimTypes.Name, Companyname),
                    new Claim(ClaimTypes.HomePhone,"9148365745"),
                    new Claim(ClaimTypes.Email,"madan@gmail.com"),
                    new Claim(ClaimTypes.Country,"India")
                };
                var identity = new ClaimsIdentity(claims, "customeAuthentication");
                var principal = new ClaimsPrincipal(identity);
                context.User = principal;
                //await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,principal);
                await context.SignInAsync(principal);
            }           

            var isAuthAfter = context.User.Identity?.IsAuthenticated;
            await _next(context);
        }
    }
}
    