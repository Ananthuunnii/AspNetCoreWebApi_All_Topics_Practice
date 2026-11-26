using Practice_EMP2.Interfaces;
using Practice_EMP2.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddTransient<IEmployeeService, EmployeeService>();

var app = builder.Build();

app.MapControllers();

app.Run();
