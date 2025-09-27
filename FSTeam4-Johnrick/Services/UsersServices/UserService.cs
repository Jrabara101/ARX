using FSTeam4_Johnrick.Commands.Dto;
using FSTeam4_Johnrick.Commands.Response;
using FSTeam4_Johnrick.Model.Internal;
using FSTeam4_Johnrick.Repositories;
using FSTeam4_Johnrick.Services.UsersServices;

namespace FSTeam4.Services.UserServices;

public class UserService : IUserService
{
    private readonly IRepository<Users> _repository;
    public UserService(IRepository<Users> repository)
    {
        _repository = repository;
    }
    public async Task<CreateResponse> CreateUser(CreateDto dto)
    {
        return await _repository.AddAsync(new Users
        {
            UsersInformation = new UsersInformation()
            {
                FirstName = dto.Firstname,
                 MiddleName = dto.Middlename,
                LastName = dto.Lastname
            },
            Credentials = new UsersCredentials()
            {
                Username = dto.Username,
                Password = dto.Password
            }
        });
    }
}