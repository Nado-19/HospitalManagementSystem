using HospitalManagementAPI.Data;
using HospitalManagementAPI.Exceptions;
using HospitalManagementAPI.Middleware;
using HospitalManagementAPI.Services.Interfaces;
using HospitalManagementAPI.Services.Implementations;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Database Connection and Seed Data
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DefaultConnection"));

    // Synchronous Seed Data
    options.UseSeeding((context, _) =>
    {
        DbSeeder.Seed(
            (ApplicationDbContext)context);
    });

    // Asynchronous Seed Data
    options.UseAsyncSeeding(async (
        context,
        _,
        cancellationToken) =>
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

// Global Exception Handling
builder.Services.AddProblemDetails();

builder.Services.AddExceptionHandler<
    GlobalExceptionHandler>();

// Logging
builder.Logging.ClearProviders();

builder.Logging.AddConsole();

builder.Logging.AddDebug();

// Swagger
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Hospital Management API",
        Version = "v1",
        Description =
            "API for managing departments, doctors, patients and appointments."
    });
});

var app = builder.Build();

// Request Logging
app.UseMiddleware<RequestLoggingMiddleware>();

// Global Exception Handling
app.UseExceptionHandler();

app.UseStatusCodePages();

app.UseHttpsRedirection();

// Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "Hospital Management API v1");

        options.DocumentTitle =
            "Hospital Management API";
    });
}

app.UseAuthorization();

app.MapControllers();

app.Run();