using FSTeam4_Johnrick.Commands.Dto;
using FSTeam4_Johnrick.Commands.Handler;
using FSTeam4_Johnrick.Database;
using FSTeam4_Johnrick.Database.config.jwt;
using FSTeam4_Johnrick.Model;
using FSTeam4_Johnrick.Model.Internal;
using FSTeam4_Johnrick.Repositories;
using FSTeam4_Johnrick.Repositories.TestRepository;
using FSTeam4_Johnrick.Repositories.UsersRepository;
using FSTeam4_Johnrick.Services;
using FSTeam4_Johnrick.Services.PasswordService;
using FSTeam4_Johnrick.Services.Tokenization;
using FSTeam4_Johnrick.Services.UsersServices;
using FSTeam4.Services.UserServices;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

namespace FSTeam4_Johnrick.Config;

public class ServiceRegistration
{
    public void OnLoad(IServiceCollection services, IConfiguration configuration)
    {
        AddLocalDatabase(services, configuration);
        ServiceOnLoad(services);
        SwaggerOnLoad(services);
    }

    public static void AddLocalDatabase(IServiceCollection services, IConfiguration configuration)
    {
        var Local_Server = Environment.GetEnvironmentVariable("Local_Server");
        var UserId = Environment.GetEnvironmentVariable("UserId");

        if (string.IsNullOrEmpty(Local_Server) || string.IsNullOrEmpty(UserId))
        {
            throw new InvalidOperationException("Local_Server or UserId are required");
        }
        
        var connectionString = configuration["connectionStrings:local_db"]
            .Replace("{UserId}", UserId)
            .Replace("{Local_Server}", Local_Server);
        
        services.AddDbContext<ApplicationDatabaseContext>(options =>
            options.UseSqlServer(connectionString,
                    provider => provider.EnableRetryOnFailure())
                .LogTo(Console.WriteLine, LogLevel.Information));
    }

    private void ServiceOnLoad(IServiceCollection services)
    {
        
        services.AddIdentity<JwtIdentity, IdentityRole>(options =>
        {
            options.Password.RequireDigit = false;
            options.Password.RequiredLength = 6;
            options.Password.RequireLowercase = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireNonAlphanumeric = false;
        })
        .AddEntityFrameworkStores<ApplicationDatabaseContext>()
        .AddDefaultTokenProviders();
        
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddScoped(typeof(IRepository<Users>), typeof(UsersRepository));
        services.AddScoped(typeof(IRepository<TestModel>), typeof(TestRepositoryData));
        services.AddScoped<IPasswordService, PasswordService>();
        services.AddScoped<ITestServices,  TestService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<TestDataCommandHandler>();
        services.AddMediatR(typeof(Program).Assembly);
        services.AddScoped<ITokenService, TokenService>();
    }

    private void SwaggerOnLoad(IServiceCollection services)
    {
        services.AddSwaggerGen(c =>
        {
            c.AddSecurityDefinition(name: "APIKey", new OpenApiSecurityScheme
            {
                Description = "The API key to access API",
                Type = SecuritySchemeType.ApiKey,
                Name = "x-api-key",
                In = ParameterLocation.Header,
                Scheme = "ApiKeyScheme"
            });
            var scheme = new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "APIKey"
                },
                In = ParameterLocation.Header
            };
            var requirement = new OpenApiSecurityRequirement
            {
                { scheme, new List<string>() }
            };
            c.AddSecurityRequirement(requirement);
        });
    }
}