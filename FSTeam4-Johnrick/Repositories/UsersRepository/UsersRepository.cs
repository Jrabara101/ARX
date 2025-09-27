using FSTeam4_Johnrick.Commands.Dto;
using FSTeam4_Johnrick.Commands.Response;
using FSTeam4_Johnrick.Database;
using FSTeam4_Johnrick.Database.config.jwt;
using FSTeam4_Johnrick.Model.Internal;
using FSTeam4_Johnrick.Services.PasswordService;
using FSTeam4_Johnrick.Services.UsersServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FSTeam4_Johnrick.Repositories.UsersRepository;

public class UsersRepository : IRepository<Users> 

{
    private readonly ApplicationDatabaseContext _context;
    private readonly IPasswordService _passwordService;
    private readonly UserManager<JwtIdentity> _userManager;
    
    public UsersRepository(ApplicationDatabaseContext context, IPasswordService  passwordService, 
        UserManager<JwtIdentity> userManager)
    {
        _context = context;
        _passwordService = passwordService;
        _userManager = userManager;
    }

    public Task<IEnumerable<Users>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<string> AddNewName(string name)
    {
        throw new NotImplementedException();
    }

    public async Task<string> CreateUserManager(Users model)
    {
        var accountExists = await _userManager.FindByNameAsync(model.Credentials.Username);
        if (accountExists != null)
            return "User already exists";
        JwtIdentity user = new()
        {
            UserName = model.Credentials.Username,
            SecurityStamp = Guid.NewGuid().ToString(),
        };
        var result = await _userManager.CreateAsync(user, model.Credentials.Password);
        if (!result.Succeeded)
            return "Error";
        return "Success";
    }

    public async Task<CreateResponse> AddAsync(Users model)
    {
        try
        {
            var result = await CreateUserManager(model);
            if (result == "Success")
            {
                return await CreateUser(model);
            }

            return new CreateResponse() { Message = "Error", Code = 500 };
        }
        catch
        {
            return new CreateResponse() { Message = "Error", Code = 500 };
        }
    }

    private async Task<CreateResponse> CreateUser(Users model)
    {
         
        bool IsExists = await _context.UsersInformation.
            AnyAsync(x => x
                .Level == UserLevel.ADMINIMISTRATOR);
        var userInformation = new UsersInformation
        {
            Id = Guid.NewGuid(),
            FirstName = model.UsersInformation.FirstName,
            MiddleName = model.UsersInformation.MiddleName,
            LastName = model.UsersInformation.LastName,
            Level = IsExists ? UserLevel.USER : UserLevel.ADMINIMISTRATOR,
            Status = IsExists ? Status.INACTIVE : Status.ACTIVE,
            CreatedDate = DateTime.UtcNow,
            UpdateDate = DateTime.UtcNow
        };
        var userCredentials = new UsersCredentials
        {
            UserId = Guid.NewGuid(),
            Username = model.Credentials.Username,
            Password = _passwordService.HashPassword(model.Credentials.Password),
            CreatedDate = DateTime.UtcNow,
            UpdatedDate = DateTime.UtcNow
        };
        var users = new Users()
        {
            Id = Guid.NewGuid(),
            UserId = userInformation.Id,
            CredentialId = userCredentials.UserId,
            CreatedDate = DateTime.UtcNow,
            UpdatedDate = DateTime.UtcNow
        };
        
        await _context.UsersInformation.AddAsync(userInformation);
        await _context.UsersCredentials.AddAsync(userCredentials);
        await _context.Users.AddAsync(users);
        await _context.SaveChangesAsync();
        return new CreateResponse { Message = "Success" };
    }
}