using HospitalManagementAPI.Data;
using HospitalManagementAPI.Exceptions;
using HospitalManagementAPI.Middleware;
using HospitalManagementAPI.Services.Interfaces;
using HospitalManagementAPI.Services.Implementations;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Serilog Configuration
builder.Logging.ClearProviders();

builder.Host.UseSerilog(
    (context, services, configuration) =>
    {
        configuration
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext();
    });

// Add Controllers
builder.Services.AddControllers();

// Database Configuration and Seed Data
builder.Services.AddDbContext<ApplicationDbContext>(
    options =>
    {
        options.UseSqlServer(
            builder.Configuration.GetConnectionString(
                "DefaultConnection"))

            .UseSeeding((context, _) =>
            {
                DbSeeder.Seed(
                    (ApplicationDbContext)context);
            })

            .UseAsyncSeeding(
                async (context, _, cancellationToken) =>
                {
                    await DbSeeder.SeedAsync(
                        (ApplicationDbContext)context,
                        cancellationToken);
                });
    });

// Register Services
builder.Services.AddScoped<
    IDepartmentService, DepartmentService>();

builder.Services.AddScoped<
    IDoctorService, DoctorService>();

builder.Services.AddScoped<
    IPatientService, PatientService>();

builder.Services.AddScoped<
    IAppointmentService, AppointmentService>();

builder.Services.AddScoped<
    IDashboardService, DashboardService>();

builder.Services.AddScoped<
    IReportService, ReportService>();

builder.Services.AddScoped<
    IPrescriptionService, PrescriptionService>();

// Global Exception Handling
builder.Services.AddProblemDetails();

builder.Services.AddExceptionHandler<
    GlobalExceptionHandler>();

// Swagger Configuration
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Hospital Management API",
        Version = "v1",
        Description = "REST API for Hospital Management System"
    });
});

var app = builder.Build();

// Request Logging Middleware
app.UseMiddleware<RequestLoggingMiddleware>();

// Global Exception Handling Middleware
app.UseExceptionHandler();

app.UseStatusCodePages();

// HTTPS Redirection
app.UseHttpsRedirection();

// Swagger Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "Hospital Management API v1");
    });
}

// Authorization
app.UseAuthorization();

// Map Controllers
app.MapControllers();

// Run Application
app.Run();