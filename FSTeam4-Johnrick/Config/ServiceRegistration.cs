using FSTeam4_Johnrick.Commands.Handler;
using FSTeam4_Johnrick.Database;
using FSTeam4_Johnrick.Model;
using FSTeam4_Johnrick.Repositories;
using FSTeam4_Johnrick.Repositories.TestRepository;
using FSTeam4_Johnrick.Services;
using MediatR;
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
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddScoped(typeof(IRepository<TestModel>), typeof(TestRepositoryData));
        services.AddScoped<ITestServices,  TestService>();
        services.AddScoped<TestDataCommandHandler>();
        services.AddMediatR(typeof(Program).Assembly);
        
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