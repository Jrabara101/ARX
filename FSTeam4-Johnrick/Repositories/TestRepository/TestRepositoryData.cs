using FSTeam4_Johnrick.Commands.Response;
using FSTeam4_Johnrick.Database;
using FSTeam4_Johnrick.Model;
using Microsoft.EntityFrameworkCore;

namespace FSTeam4_Johnrick.Repositories.TestRepository;

public class TestRepositoryData : IRepository<TestModel>
{
    private readonly ApplicationDatabaseContext _context;

    public TestRepositoryData(ApplicationDatabaseContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TestModel>> GetAllAsync()
    {
        return await _context.TestModels.ToListAsync();
    }

    public async Task<string> AddNewName(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return "Name is empty";
        }

        var testModel = new TestModel
        {
            Id = Guid.NewGuid(),
            Name = name
        };
        await _context.TestModels.AddAsync(testModel);
        await _context.SaveChangesAsync();
        return "Success";
    }

    public Task<CreateResponse> AddAsync(TestModel model)
    {
        throw new NotImplementedException();
    }
}