using FSTeam4_Johnrick.Commands.Response;

namespace FSTeam4_Johnrick.Repositories;

public interface IRepository<T> where T : class //Models....
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<string> AddNewName(string name);
    Task<CreateResponse> AddAsync(T model);
}

