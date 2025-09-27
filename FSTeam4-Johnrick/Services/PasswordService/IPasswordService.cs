namespace FSTeam4_Johnrick.Services.PasswordService;

public interface IPasswordService
{
    string HashPassword(string password);
    
    bool VerifyPassword(string password, string hashedPassword);
}