namespace Auth.Interfaces;

using Microsoft.AspNetCore.Identity;
using Auth.Dto;
using System.IdentityModel.Tokens.Jwt;

public interface IAuthentication
{
    Task<IdentityResult> Signup(CreateUserDto createUserDto);
    Task<IdentityResult> ResendConfirmation(string email);
    Task<AuthTokenResponseDto> RefreshToken(string refreshToken);
    Task<AuthTokenResponseDto> Login(HttpResponse response, LoginDto loginDto);
}
