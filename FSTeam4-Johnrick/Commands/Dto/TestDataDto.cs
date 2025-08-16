using FSTeam4_Johnrick.Commands.Response;
using MediatR;

namespace FSTeam4_Johnrick.Commands.Dto;

public class TestDataDto : IRequest<TestDataResponse>
{
    public string Name { get; set; }
}