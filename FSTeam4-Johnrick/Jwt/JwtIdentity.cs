using Microsoft.AspNetCore.Identity;

namespace FSTeam4_Johnrick.Database.config.jwt;

public class JwtIdentity : IdentityUser
{
    public string? RefreshToken { get; set; }
    public DateTime RefreshTokenExpiryTime { get; set; }
}