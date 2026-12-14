namespace EMPLOYEE_API.Middleware
{
    //app.Use((HttpContext context,RequestDelegate next) => 
    //{
    //    string? UserName = context.Request.Headers["UserName"];
    //    if (UserName != "Admin")
    //    {
    //        context.Response.StatusCode = 401;
    //        return context.Response.WriteAsync("UnAuthenticated User");
    //    }
    //    else
        //{
        //    //context.Response.StatusCode = 200;
        //    //context.Response.WriteAsync("Authenticated User");
        //    return next(context);
        //}
        //});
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
                //context.Response.StatusCode = 200;
                //context.Response?.WriteAsync("Authenticated User");
                await _next(context);
            }
        }
    }
}
