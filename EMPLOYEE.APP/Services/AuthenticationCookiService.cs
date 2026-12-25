using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace EMPLOYEE.APP.Services
{
    public class AuthenticationCookiService : IAuthenticationCookiService
    {
        public ClaimsPrincipal? UserAuthentication(string? CompanyName)
        {
            if (CompanyName != "jio")
            {
                return null;
            }
            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Name, CompanyName),
                new Claim(ClaimTypes.HomePhone,"9148365745"),
                new Claim(ClaimTypes.Email,"madan@gmail.com"),
                new Claim(ClaimTypes.Country,"India")
            };
            var identity = new ClaimsIdentity(claims, "customeAuthentication");
            /*ClaimsPrincipal or */  var principal = new ClaimsPrincipal(identity);
            return principal;
        }
    }
}
