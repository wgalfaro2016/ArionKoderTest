using DocumentManagement.Application.Authentication;
using DocumentManagement.Application.Authentication.Commands;
using DocumentManagement.Application.Authentication.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace DocumentManagement.Api.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    public AuthController(IMediator mediator) => _mediator = mediator;

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request, CancellationToken ct) {
        try {
            var res = await _mediator.Send(new LoginCommand(request.Email, request.Password), ct);
            return Ok(res);
        }
        catch (UnauthorizedAccessException) {
            return Unauthorized();
        }
    }

    
    [HttpGet("me")]
    [Authorize] 
    public async Task<ActionResult<UserDto>> Me(CancellationToken ct) {
        var user = await _mediator.Send(new MeQuery(User), ct);
        return user is null ? Unauthorized() : Ok(user);
    }

    
    [HttpPost("logout")]
    [Authorize]
    public IActionResult Logout()
        => Ok(new { message = "Client should delete the token" });
}