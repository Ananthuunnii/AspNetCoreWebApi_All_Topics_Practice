namespace EMPLOYEE_API.Middleware
{
    //app.Use((HttpContext context,RequestDelegate next) => 
    //{
    //    string? UserName = context.Request.Headers["UserName"];
    //    Console.WriteLine($"UserName : {UserName}");
    //    return next(context);
    //});
    public class LoggingMiddleware
    {
        public readonly RequestDelegate _next;
        public LoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        // in the InvokeAsync() the asp.net core find in the middleware files 
        public async Task InvokeAsync(HttpContext context)
        {
            string? UserName = context.Request.Headers["UserName"];
            Console.WriteLine($"UserName of logged in Person : {UserName}");
            await _next(context);
        }

    }
}
