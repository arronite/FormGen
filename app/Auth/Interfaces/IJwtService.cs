namespace Auth.Interfaces;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Auth.Dto;

public interface IJwtService
{
    (string access_token, string refresh_token) GenerateToken(
        string id,
        string username,
        string email,
        string phonenumber
    );
    void SendEmail(string username, string email, string key);

    Task<RecaptchaResponse> ValidateCaptca(string recaptchaToken);
}
