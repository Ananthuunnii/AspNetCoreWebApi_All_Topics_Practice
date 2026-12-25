using EMPLOYEE.APP;
using EMPLOYEE.APP.Services;
using EMPLOYEE.INFRA;

namespace EMPLOYEE.API
{
    public static class DependencyInjectionExtension
    {
        public static IServiceCollection DIExtention(this IServiceCollection Services)
        {

            Services.AddScoped<ITestService, TestService>();
            Services.AddScoped<IEmployeeService, EmployeeService>();
            Services.AddScoped<IEmployeeRepo, EmployeeRepo>();
            Services.AddScoped<IEmployRecordFethingService, EmployRecordFethingService>();
            Services.AddScoped<IAuthenticationCookiService, AuthenticationCookiService>();
            return Services;
        }
    }
}
 