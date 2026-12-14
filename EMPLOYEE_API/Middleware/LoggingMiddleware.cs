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
        // the requestdelegate is used to navigate request to next component
        public readonly RequestDelegate _next;
        public LoggingMiddleware(RequestDelegate next)      // instance will created by the Asp.net core
        {
            _next = next;
        }

        //The InvokeAsync() - asp.net core find in the middleware files 
        public async Task InvokeAsync(HttpContext context)
        {
            string? UserName = context.Request.Headers["UserName"];
            Console.WriteLine($"I am inside loggin middleware");
            Console.WriteLine($"UserName of logged in Person : {UserName}");
            await _next(context);
            
        }

    }
}
