using FSTeam4_Johnrick.Database.config.jwt;
using FSTeam4_Johnrick.Model;
using FSTeam4_Johnrick.Model.Internal;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FSTeam4_Johnrick.Database;

public class ApplicationDatabaseContext : IdentityDbContext<JwtIdentity>
{
    public ApplicationDatabaseContext(DbContextOptions<ApplicationDatabaseContext> options) : base(options) {}

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
    }

    //model registration
    public DbSet<TestModel> TestModels { get; set; }
    
    public DbSet<Users> Users { get; set; }
    public DbSet<UsersInformation> UsersInformation { get; set; }
    public DbSet<UsersCredentials> UsersCredentials { get; set; }
    
}