using EMPLOYEE.API;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// this service for Cookies 
builder.Services.AddAuthentication().AddCookie();

builder.Services.DIExtention();

// TO Solve the Core issue
//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("mypolicy", policy =>
//    {
//        policy.AllowAnyOrigin() //.WithOrigins("http://127.0.0.1:5500")
//        .AllowAnyMethod()       //.WithMethods( "PUT","DELETE");
//        .AllowAnyHeader();
//    });
//});

var app = builder.Build();

app.UseHttpsRedirection();
app.UseAuthentication();        // using Authentication to check the Authenticated or not

app.UseWhen((context) => context.User.Identity?.IsAuthenticated != true,
    app =>
    {
        app.UseCustomeMiddleware();
    });
//app.UseAuthorization();
//app.UseCors("mypolicy");        // Solving Core Isuue
app.MapControllers();
    
app.Run();
