namespace EMPLOYEE_API.Middleware
{
    //app.Use((HttpContext context, RequestDelegate next) =>
    //{
    //    string? UserName_e = context.Request.Headers["UserName"];
    //    string? APIKEY = context.Request.Headers["APIKEY"];
    //    if (UserName_e == "Spider" && APIKEY == "spider@123")
    //    {
    //            return next(context);
    //    }
    //        else
    //    {
    //        context.Response.StatusCode = 401;
    //        return context.Response.WriteAsync("UnAuthenticated User");
    //    }
    //});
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
            //Console.WriteLine($"I am inside Autherization middleware");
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
