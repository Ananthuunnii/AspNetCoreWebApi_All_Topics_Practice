using EMPLOYEE_API.Middleware;
using Practice_EMP2.Interfaces;
using Practice_EMP2.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSingleton<IEmployeeService, EmployeeService>();

var app = builder.Build();

// custome middleware / component
app.UseHttpsRedirection();


//First middleware / component 
//Login
//app.Use((HttpContext context,RequestDelegate next) => 
//{
//    string? UserName = context.Request.Headers["UserName"];
//    Console.WriteLine($"UserName : {UserName}");
//    return next(context);
//});

app.UseMiddleware<LoggingMiddleware>();

//Second middleware / component 
//Authentication
/*
app.Use((HttpContext context,RequestDelegate next) => 
{
    string? UserName = context.Request.Headers["UserName"];
    if (UserName != "Admin")
    {
        context.Response.StatusCode = 401;
        return context.Response.WriteAsync("UnAuthenticated User");
    }
    else
    {
        //context.Response.StatusCode = 200;
        //context.Response.WriteAsync("Authenticated User");
        return next(context);
    }
});
*/
app.UseMiddleware<AuthenticationMiddleware>();
/*
//Third middleware / component 
//Authrization
app.Use((HttpContext context, RequestDelegate next) =>
{
    string? UserName_e = context.Request.Headers["UserName"];
    string? APIKEY = context.Request.Headers["APIKEY"];
    if (UserName_e == "Spider" && APIKEY == "spider@123")
    {
        return next(context);
    }
    else
    {
        context.Response.StatusCode = 401;
        return context.Response.WriteAsync("UnAuthenticated User");
    }
});
*/
app.UseMiddleware<AutherizationMiddleware>();

app.MapControllers();


app.Run();
