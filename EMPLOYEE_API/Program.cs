using EMPLOYEE_API.Middleware;
using Practice_EMP2.Interfaces;
using Practice_EMP2.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSingleton<IEmployeeService, EmployeeService>();

var app = builder.Build();


app.UseHttpsRedirection();
app.UseMiddleware<LoggingMiddleware>();
app.UseMiddleware<AuthenticationMiddleware>();
app.UseMiddleware<AutherizationMiddleware>();
app.MapControllers();
    

app.Run();
