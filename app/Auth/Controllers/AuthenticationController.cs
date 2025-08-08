using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Auth.Dto;
using Auth.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;


[ApiController]
[Route("api/v1/[controller]")]
public class AuthenticationController : ControllerBase
{
    private readonly IAuthentication _IAuthentication;

    public AuthenticationController(IAuthentication iAuthentication)
    {
        this._IAuthentication = iAuthentication;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto loginDto)
    {
        var result = await _IAuthentication.Login(Response, loginDto);
        if (!result.Succeeded)
        {
            return BadRequest(result.Message);
        }
        return Ok(result);
    }

    [HttpPost("signup")]
    public async Task<IActionResult> Signup(CreateUserDto createUserDto)
    {
        var result = await _IAuthentication.Signup(createUserDto);

        if (result.Succeeded)
            return Ok("Done");

        return BadRequest(result.Errors);
    }

    [HttpPost("resend")]
    public async Task<IActionResult> ResendConfirmation([FromBody] string email)
    {
        var result = await _IAuthentication.ResendConfirmation(email);

        if (result.Succeeded)
            return Ok("Done");

        return BadRequest(result.Errors);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> VerifyConfirmation([FromBody] string refreshToken)
    {
        var result = await _IAuthentication.RefreshToken(refreshToken);

        if (!result.Succeeded)
        {
            return BadRequest(result.Message);

        }

        return Ok(result);
    }

    [Authorize]
    [HttpPost("protected")]
    public async Task<IActionResult> Protected()
    {
        return Ok("access granted");
    }
    // [HttpPost("refresh")]
    // public async Task<IActionResult> Refresh(string RefreshToken)
    // {
    //     var result = await _IAuthentication.Login(RefreshToken);
    //     if (!result.Succeeded)
    //     {
    //         return BadRequest(result.Message);
    //     }
    //     return Ok(result);
    // }
}
