using Mathesis.Solver.Application.Interfaces;
using Mathesis.Solver.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddScoped<IDerivativeService, DerivativeService>();
builder.Services.AddScoped<IIntegralService, IntegralService>();
builder.Services.AddScoped<ILimitsService, LimitsService>();
var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();