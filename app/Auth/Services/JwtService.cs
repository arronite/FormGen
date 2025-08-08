namespace Auth.Services;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;
using System.Text;
using MailKit.Net.Smtp;
using Microsoft.IdentityModel.Tokens;
using MimeKit;
using Auth.Interfaces;
using Auth.Dto;

public class JwtService : IJwtService
{
    private readonly IConfiguration _IConfiguration;

    public JwtService(IConfiguration iConfiguration)
    {
        this._IConfiguration = iConfiguration;
    }

    public (string access_token, string refresh_token) GenerateToken(

        string id,
        string username,
        string email,
        string phonenumber
    )
    {
        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_IConfiguration["Jwt:Key"]!)
        );
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub ,id),
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.MobilePhone, phonenumber),
        };

        var access_token_config = new JwtSecurityToken(
            _IConfiguration["Jwt:Issuer"],
            _IConfiguration["Jwt:Audience"],
            claims,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: credentials
        );
        var refresh_token_config = new JwtSecurityToken(
            _IConfiguration["Jwt:Issuer"],
            _IConfiguration["Jwt:Audience"],
            claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: credentials
        );
        var access_token = new JwtSecurityTokenHandler().WriteToken(access_token_config);
        var refresh_token = new JwtSecurityTokenHandler().WriteToken(refresh_token_config);

        return (access_token, refresh_token);
    }

    public void SendEmail(string username, string email, string key)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress("aryaShirazi", "ary45hira2i@gmail.com"));
        message.To.Add(new MailboxAddress(username, email));
        message.Subject = "How you doin'?";

        message.Body = new TextPart("plain")
        {
            Text =
                $@"Hey {username},

I just wanted to let you know that Monica and I were going to go play some paintball, you in?
http://localhost:5114/api/v1/authentication/verify?email={email}&token={key}

-- Joey",
        };

        using (var client = new SmtpClient())
        {
            client.Connect("smtp.gmail.com", 587, false);

            // Note: only needed if the SMTP server requires authentication
            client.Authenticate("ary45hira2i@gmail.com", "ggen miqr sdhf xsnn");

            client.Send(message);
            client.Disconnect(true);
        }
    }
    public async Task<RecaptchaResponse> ValidateCaptca(string recaptchaToken)
    {
        var parameters = new Dictionary<string, string>
        {
            { "secret", "6LdJgpgrAAAAAL4lIX0HM1u4Aa4D6wKCCduWPo_v" },
            { "response", recaptchaToken}
        };
        var content = new FormUrlEncodedContent(parameters);
        using var httpHandler = new HttpClient();
        HttpResponseMessage response = await httpHandler.PostAsync("https://www.google.com/recaptcha/api/siteverify", content);
        response.EnsureSuccessStatusCode();

        string responseBody = await response.Content.ReadAsStringAsync();
        RecaptchaResponse recaptchaResponse = JsonSerializer.Deserialize<RecaptchaResponse>(responseBody);

        return recaptchaResponse;



    }
}
