using FSTeam4_Johnrick.Commands.Dto;
using FSTeam4_Johnrick.Model;
using FSTeam4_Johnrick.Services;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FSTeam4_Johnrick.Controllers;

[ApiController]
[Route("[controller]")]
public class TestDataController : ControllerBase //MVC, Mode, Controller
{
    private readonly ITestServices _services;
    private readonly IMediator _mediator;

    public TestDataController(ITestServices services, IMediator mediator)
    {
        _services = services;
    }

    [HttpGet]
    [Route("get-all-test-data")]
    public async Task<IActionResult> GetAllData()
    {
        var data = await _services.GetAllDataFromTestModel();
        return Ok(data);
    }

    [HttpGet]
    [Route("add-new-name")]
    public async Task<IActionResult> CreateNewName([FromBody] TestDataDto dto)
    {
        var result = await _mediator.Send(new TestDataDto { Name = dto.Name });
        return Ok(result);
    }
}