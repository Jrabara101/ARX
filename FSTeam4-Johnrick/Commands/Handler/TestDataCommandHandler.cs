using FSTeam4_Johnrick.Commands.Dto;
using FSTeam4_Johnrick.Commands.Response;
using FSTeam4_Johnrick.Services;
using MediatR;

namespace FSTeam4_Johnrick.Commands.Handler;

public class TestDataCommandHandler : IRequestHandler<TestDataDto, TestDataResponse>
{
    private readonly ITestServices _services;

    public TestDataCommandHandler(ITestServices services)
    {
        _services = services;
    }
    
    public async Task<TestDataResponse> Handle(TestDataDto request, CancellationToken cancellationToken)
    {
        var execute  = await _services.AddNewName(request.Name);
        return new TestDataResponse {Message = execute};
    }
}