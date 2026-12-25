using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace EMPLOYEE.APP
{
    public interface IAuthenticationCookiService
    {
        ClaimsPrincipal? UserAuthentication(string? CompanyName);
    }
}
