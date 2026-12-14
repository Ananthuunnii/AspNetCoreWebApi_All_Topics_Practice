namespace EMPLOYEE_API.Middleware
{
    public class LoggingMiddleware
    {
        public readonly RequestDelegate _next;
        public LoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            string? UserName = context.Request.Headers["UserName"];
            Console.WriteLine($"I am inside loggin middleware");
            Console.WriteLine($"UserName of logged in Person : {UserName}");
            await _next(context);
            
        }

    }
}
