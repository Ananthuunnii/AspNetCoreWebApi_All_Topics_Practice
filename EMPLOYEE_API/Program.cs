using EMPLOYEE_API.Extensions;
using Practice_EMP2.Interfaces;
using Practice_EMP2.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.DIExtention();     // this logic i the extention folder

var app = builder.Build();


app.UseHttpsRedirection();
app.UseCustomeMiddleware();         // this logic i the extention folder
app.MapControllers();
    

app.Run();
