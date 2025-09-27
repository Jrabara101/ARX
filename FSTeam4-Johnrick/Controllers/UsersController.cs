using FSTeam4_Johnrick.Commands.Dto;
using FSTeam4_Johnrick.Commands.Response;
using FSTeam4_Johnrick.Services.UsersServices;
using Microsoft.AspNetCore.Mvc;

namespace FSTeam4_Johnrick.Controllers;


[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    
    private readonly IUserService _userService;

    public UsersController(IUserService service)
    {
        _userService = service;
    }

    [HttpPost("create-user")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CreateResponse))]
    public async Task<IActionResult> CreateUser([FromBody] CreateDto dto)
    {
        var result = await _userService.CreateUser(dto);
        return Ok(result);
    }
    
    
}