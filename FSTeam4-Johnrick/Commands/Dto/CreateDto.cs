using FSTeam4_Johnrick.Model.Internal;

namespace FSTeam4_Johnrick.Commands.Dto;

public class CreateDto
{
    public string Firstname { get; set; }
    public string? Middlename  { get; set; }
    public string Lastname  { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
}
