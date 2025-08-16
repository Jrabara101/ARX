using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using FSTeam4_Johnrick.Model.Internal;
using Microsoft.IdentityModel.Tokens;

namespace FSTeam4_Johnrick.Services.Tokenization;

public class TokenService : ITokenService
{
    private readonly IConfiguration _configuration;

    public TokenService(IConfiguration configuration)
    {
        _configuration = configuration;
        if (string.IsNullOrEmpty(_configuration["JWT:Secret"]))
        {
            throw new ArgumentNullException("JWT:Secret",
                "JWT secret key is not configured in appsettings.json");
        }
    }

    public string GenerateAccessToken(Users users)
    {
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Secret"]));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, users.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Name, users.Credentials.Username),
            new Claim(ClaimTypes.Role, users.UsersInformation.Level.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["JWT:ValidIssuer"],
            audience: _configuration["JWT:ValidAudience"],
            claims: claims,
            notBefore: DateTime.UtcNow.AddMinutes(_configuration.GetValue<int>("JWT:TokenValidityInMinutes")),
            signingCredentials: credentials
        );
        
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshToken(Users users)
    {
        var randomNumber = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

    public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
    {
        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateAudience = _configuration.GetValue<bool>("JWT:ValidateAudience"),
            ValidateIssuer = _configuration.GetValue<bool>("JWT:ValidateIssuer"),
            ValidateIssuerSigningKey = _configuration.GetValue<bool>("JWT:ValidateIssuerSigningKey"),
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Secret"]!)),
            ValidateLifetime = _configuration.GetValue<bool>("JWT:ValidateLifetime"),
        };
        
        var tokenHandler = new JwtSecurityTokenHandler();
        var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out SecurityToken securityToken);
        
        if (securityToken is not JwtSecurityToken jwtSecurityToken
            || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256,
            StringComparison.InvariantCultureIgnoreCase))
            throw new SecurityTokenException("Invalid JWT token");
            return principal;
    }
}