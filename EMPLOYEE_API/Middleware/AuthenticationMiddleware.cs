namespace EMPLOYEE_API.Middleware
{
public class AuthenticationMiddleware
{
        private readonly RequestDelegate _next;
        public AuthenticationMiddleware(RequestDelegate next){
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)    
        {
            string? UserName = context.Request.Headers["UserName"];
            Console.WriteLine($"I am inside authentication middleware");
            if (UserName != "Yash")
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("UnAuthenticated User___________");
                return;
            }
            else
            {
                await _next(context);
            }
        }
    }
}
