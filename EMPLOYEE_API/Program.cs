using EMPLOYEE_API.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.DIExtention();

var app = builder.Build();

app.UseHttpsRedirection();

app.UseCustomeMiddleware();

app.MapControllers();
    

app.Run();
