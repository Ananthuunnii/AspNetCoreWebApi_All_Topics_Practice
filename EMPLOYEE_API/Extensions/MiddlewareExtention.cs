using EMPLOYEE.API;

namespace EMPLOYEE.API
{
    public static class MiddlewareExtention
    {
        public static IApplicationBuilder UseCustomeMiddleware(this IApplicationBuilder app)
        {
            //app.UseMiddleware<LoggingMiddleware>();
            //app.UseMiddleware<AuthenticationMiddleware>();
            //app.UseMiddleware<AutherizationMiddleware>();

            return app;
        }
    }
}
