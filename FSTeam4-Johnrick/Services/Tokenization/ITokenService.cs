using System.Security.Claims;
using FSTeam4_Johnrick.Model.Internal;


namespace FSTeam4_Johnrick.Services.Tokenization;

public interface ITokenService
{
    string GenerateAccessToken(Users users);
    string GenerateRefreshToken(Users users);
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}