using System.Text.Json;
using Banco.Api.Filters;
using Banco.Api.Helpers;
using Banco.Application.Extensions;
using Banco.Infrastructure.Extensions;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);

// Serilog: consola + archivo rolling (consigna §1).
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
        path: "logs/banco-.log",
        rollingInterval: RollingInterval.Day,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] [{CorrelationId}] [{ControllerName}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddHttpContextAccessor();

// Composition roots (nada suelto acá).
builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

builder.Services.AddControllers(options =>
{
    options.Filters.Add(typeof(ExceptionFilter));
});

// Hace que el 400 de validación automática ([Cuit], etc.) salga con el mismo
// formato { mensajeError: { error, trackingNumber } } del ExceptionFilter.
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var mensaje = string.Join(" ", context.ModelState
            .Where(e => e.Value?.Errors.Count > 0)
            .SelectMany(e => e.Value!.Errors.Select(err => err.ErrorMessage))
            .Where(m => !string.IsNullOrWhiteSpace(m)));

        if (string.IsNullOrWhiteSpace(mensaje))
            mensaje = "La solicitud contiene datos inválidos.";

        var trackingNumber = "No se pudo asignar una id";
        if (context.HttpContext.Items.TryGetValue("x-correlation-id", out var coId)
            && !string.IsNullOrEmpty(coId?.ToString()))
        {
            trackingNumber = coId!.ToString()!;
        }

        return new BadRequestObjectResult(new
        {
            mensajeError = new { error = mensaje, trackingNumber }
        });
    };
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<ControllerLoggingMiddleware>();

app.MapHealthChecks("health", new HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(JsonSerializer.Serialize(new
        {
            status = report.Status.ToString(),
            servicios = report.Entries.Select(e => new
            {
                servicio = e.Key,
                estado = e.Value.Status.ToString(),
                detalle = e.Value.Description
            })
        }));
    }
});
app.MapControllers();

app.Run();
