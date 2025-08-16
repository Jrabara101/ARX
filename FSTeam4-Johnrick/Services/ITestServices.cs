using FSTeam4_Johnrick.Model;

namespace FSTeam4_Johnrick.Services;

public interface ITestServices
{
    Task<List<TestModel>> GetAllDataFromTestModel();
    Task<string> AddNewName(string name);
}