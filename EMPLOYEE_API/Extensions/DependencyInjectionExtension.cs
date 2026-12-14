using Practice_EMP2.Interfaces;
using Practice_EMP2.Services;

namespace EMPLOYEE_API.Extensions
{
    public static class DependencyInjectionExtension
    {
        public static IServiceCollection DIExtention(this IServiceCollection Services)
        {

            Services.AddSingleton<IEmployeeService, EmployeeService>();
            return Services;
        }
    }
}
