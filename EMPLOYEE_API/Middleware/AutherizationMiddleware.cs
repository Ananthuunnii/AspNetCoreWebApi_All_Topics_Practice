namespace EMPLOYEE_API.Middleware
{
    public class AutherizationMiddleware
    {
        private readonly RequestDelegate _next;
        public AutherizationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            string? UserName_e = context.Request.Headers["UserName"];
            string? APIKEY = context.Request.Headers["APIKEY"];
            Console.WriteLine($"I am inside Autherization middleware");
            if (UserName_e == "Yash" && APIKEY == "spider@123")
            {
                await _next(context);
            }
            else
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("UnAuthenticated User");
                return;
            }
        }
    }
}
