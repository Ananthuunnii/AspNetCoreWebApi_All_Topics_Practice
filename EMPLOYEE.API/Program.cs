using EMPLOYEE.API;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

// this service for Cookies 
builder.Services.AddAuthentication().AddCookie();

builder.Services.DIExtention();



var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthentication();        // using Authentication to check the Authenticated or not

app.UseWhen((context) => context.User.Identity?.IsAuthenticated != true,
    app =>
    {
        app.UseCustomeMiddleware();
    });
app.UseCustomeMiddleware();

app.MapControllers();
    
app.Run();
