using EMPLOYEE.APP;
using EMPLOYEE.INFRA;

namespace EMPLOYEE.API
{
    public static class DependencyInjectionExtension
    {
        public static IServiceCollection DIExtention(this IServiceCollection Services)
        {

            Services.AddScoped<IEmployeeService, EmployeeService>();
            Services.AddScoped<IEmployeeRepo, EmployeeRepo>();
            return Services;
        }
    }
}
