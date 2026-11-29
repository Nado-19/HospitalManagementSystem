using System.Text;
using System.Threading.RateLimiting;
using HospitalManagementAPI.Areas.Auth.Models;
using HospitalManagementAPI.Data;
using HospitalManagementAPI.Exceptions;
using HospitalManagementAPI.Middleware;
using HospitalManagementAPI.Services.Interfaces;
using HospitalManagementAPI.Services.Implementations;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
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

// ASP.NET Core Identity
builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.Password.RequiredLength = 12;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = true;

    options.User.RequireUniqueEmail = true;

    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan =
        TimeSpan.FromMinutes(5);
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddSignInManager()
.AddDefaultTokenProviders();

// JWT Configuration
var jwtKey = builder.Configuration["Jwt:Key"];
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

if (string.IsNullOrWhiteSpace(jwtKey) ||
    Encoding.UTF8.GetByteCount(jwtKey) < 32 ||
    string.IsNullOrWhiteSpace(jwtIssuer) ||
    string.IsNullOrWhiteSpace(jwtAudience))
{
    throw new InvalidOperationException(
        "JWT configuration is missing or invalid.");
}

builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)

    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,

                ValidIssuer = jwtIssuer,
                ValidAudience = jwtAudience,

                IssuerSigningKey =
                    new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtKey)),

                ClockSkew = TimeSpan.Zero
            };
    });

// Authorization - Secure by Default
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy =
        new AuthorizationPolicyBuilder(
            JwtBearerDefaults.AuthenticationScheme)
        .RequireAuthenticatedUser()
        .RequireRole("Admin")
        .Build();
});

// Login Rate Limiting
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode =
        StatusCodes.Status429TooManyRequests;

    options.AddPolicy("login", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey:
                context.Connection.RemoteIpAddress?.ToString()
                ?? "unknown",

            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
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

builder.Services.AddScoped<
    IAuthService, AuthService>();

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

    options.AddSecurityDefinition(
        "Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter your JWT access token."
        });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [
                new OpenApiSecuritySchemeReference(
                    "Bearer", document)
            ] = new List<string>()
        });
});

builder.Services.AddScoped<IDoctorWorkspaceService, DoctorWorkspaceService>();

var app = builder.Build();

if (app.Configuration.GetValue<bool>("Database:ApplyMigrations")) { using var migrationScope = app.Services.CreateScope(); var database = migrationScope.ServiceProvider.GetRequiredService<ApplicationDbContext>(); await database.Database.MigrateAsync(); }

// Seed Identity Roles and Admin
using (var scope = app.Services.CreateScope())
{
    await IdentitySeeder.SeedAsync(
        scope.ServiceProvider,
        app.Configuration);
}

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

app.UseRouting();

app.UseRateLimiter();

// Authentication
app.UseAuthentication();

// Authorization
app.UseAuthorization();

// Map Controllers
app.MapControllers();
app.MapGet("/health", async (ApplicationDbContext db) => await db.Database.CanConnectAsync() ? Results.Ok(new { status = "Healthy" }) : Results.StatusCode(503)).AllowAnonymous();

// Run Application
app.Run();