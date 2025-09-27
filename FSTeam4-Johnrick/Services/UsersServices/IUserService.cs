using FSTeam4_Johnrick.Commands.Dto;
using FSTeam4_Johnrick.Commands.Response;
using FSTeam4_Johnrick.Model;

namespace FSTeam4_Johnrick.Services.UsersServices;

public interface IUserService
{
    Task<CreateResponse> CreateUser(CreateDto dto);
}