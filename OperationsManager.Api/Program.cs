using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using OperationsManager.Api.Application.Interfaces.Repositoreis;
using OperationsManager.Api.Application.Interfaces.Services;
using OperationsManager.Api.Application.Services;
using OperationsManager.Api.Infrastructure.Repositories;
using OperationsManager.Api.Infrastructure.Services;
using OperationsManager.Api.Middlewares;
using OperationsManager.Api.Persistence;
using OperationsManager.Api.Persistence;
using OperationsManager.Api.Persistence.Repositories;
using Scalar.AspNetCore;
using System.Text;
using System.Threading.RateLimiting;

namespace OperationsManager.Api
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Database
            builder.Services.AddDbContext<AppDbContext>(options =>
     options.UseNpgsql(
         builder.Configuration.GetConnectionString("DefaultConnection")
     ));
            #endregion

            #region Controllers

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            #endregion

            #region AutoMapper

            builder.Services.AddAutoMapper(cfg => { }, typeof(Program).Assembly);

            #endregion

            #region Repositories

            builder.Services.AddScoped<IWorkTaskRepository, WorkTaskRepository>();
            builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
            builder.Services.AddScoped<IPositionRepository, PositionRepository>();
            builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
            builder.Services.AddScoped<ILeaveRequestRepository, LeaveRequestRepository>();
            builder.Services.AddScoped<IAttendanceRepository, AttendanceRepository>();
            builder.Services.AddScoped<ICompanyAssetRepository, CompanyAssetRepository>();
            builder.Services.AddScoped<IDocumentRepository, DocumentRepository>();
            builder.Services.AddScoped<IAnnouncementRepository, AnnouncementRepository>();
            builder.Services.AddScoped<IMeetingRepository, MeetingRepository>();
            builder.Services.AddScoped<IMeetingAttendeeRepository, MeetingAttendeeRepository>();
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();

            #endregion

            #region Services

            builder.Services.AddScoped<IWorkTaskService, WorkTaskService>();
            builder.Services.AddScoped<IEmployeeService, EmployeeService>();
            builder.Services.AddScoped<IDepartmentService, DepartmentService>();
            builder.Services.AddScoped<IPositionService, PositionService>();
            builder.Services.AddScoped<IProjectService, ProjectService>();
            builder.Services.AddScoped<ILeaveRequestService, LeaveRequestService>();
            builder.Services.AddScoped<IAttendanceService, AttendanceService>();
            builder.Services.AddScoped<ICompanyAssetService, CompanyAssetService>();
            builder.Services.AddScoped<IDocumentService, DocumentService>();
            builder.Services.AddScoped<IAnnouncementService, AnnouncementService>();
            builder.Services.AddScoped<IMeetingService, MeetingService>();
            builder.Services.AddScoped<IMeetingAttendeeService, MeetingAttendeeService>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
            builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();

            #endregion

            #region JWT Authentication

            var jwtKey = builder.Configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("JWT Key is missing.");

            builder.Services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme =
                        JwtBearerDefaults.AuthenticationScheme;

                    options.DefaultChallengeScheme =
                        JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = builder.Configuration["Jwt:Issuer"],

                        ValidateAudience = true,
                        ValidAudience = builder.Configuration["Jwt:Audience"],

                        ValidateLifetime = true,

                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(jwtKey)),

                        ClockSkew = TimeSpan.Zero,

                        RoleClaimType = System.Security.Claims.ClaimTypes.Role
                    };
                });

            builder.Services.AddAuthorization();

            #endregion

            #region Rate Limiting

            builder.Services.AddRateLimiter(options =>
            {
                options.GlobalLimiter =
                    PartitionedRateLimiter.Create<HttpContext, string>(
                        httpContext =>
                            RateLimitPartition.GetFixedWindowLimiter(
                                partitionKey:
                                    httpContext.Connection.RemoteIpAddress?.ToString()
                                    ?? "Unknown",

                                factory: _ => new FixedWindowRateLimiterOptions
                                {
                                    PermitLimit = 100,
                                    Window = TimeSpan.FromMinutes(1),
                                    QueueLimit = 0,
                                    AutoReplenishment = true
                                }));

                options.RejectionStatusCode =
                    StatusCodes.Status429TooManyRequests;
            });

            #endregion

            var app = builder.Build();

            #region Auto Migration

            using (var scope = app.Services.CreateScope())
            {
                var serviceProvider = scope.ServiceProvider;

                var dbContext = serviceProvider
                    .GetRequiredService<AppDbContext>();

                var passwordHasher = serviceProvider
                    .GetRequiredService<IPasswordHasher>();

                var logger = serviceProvider
                    .GetRequiredService<ILogger<Program>>();

                try
                {
                    await dbContext.Database.MigrateAsync();

                    await DataSeeder.SeedAsync(
                        dbContext,
                        passwordHasher,
                        builder.Configuration);

                    logger.LogInformation(
                        "Database migration and seeding completed successfully.");
                }
                catch (Exception ex)
                {
                    logger.LogCritical(
                        ex,
                        "Database migration or seeding failed. Application cannot start.");

                    throw;
                }
            }

            #endregion

            #region Middleware

            app.UseMiddleware<ExceptionHandlingMiddleware>();

            app.UseHttpsRedirection();

            app.UseAuthentication();

            app.UseAuthorization();

            app.UseRateLimiter();

            app.MapControllers();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference(options =>
                {
                    options
                        .WithTitle("OperationManager API")
                        .SortTagsAlphabetically()
                        .SortOperationsByMethod();
                });
            }
            if (!app.Environment.IsDevelopment())
            {
                var url = "https://localhost:7000/scalar/v1"; 
                try
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = url,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Could not open browser: {ex.Message}");
                }
            }

            app.Run();
            #endregion

            #region Database Connection Check
            try
            {
                using var scope = app.Services.CreateScope();

                var dbContext = scope.ServiceProvider
                    .GetRequiredService<AppDbContext>();

                await dbContext.Database.OpenConnectionAsync();

                await dbContext.Database.CloseConnectionAsync();

                app.Logger.LogInformation(
                    "Database connection established successfully.");
            }
            catch (Exception ex)
            {
                app.Logger.LogCritical(
                    ex,
                    "FATAL: Unable to connect to the database. Application startup aborted.");

                throw;
            }
            #endregion

            await app.RunAsync();
        }
    }
}
