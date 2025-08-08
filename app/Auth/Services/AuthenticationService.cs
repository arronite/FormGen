namespace Auth.Services;

using Microsoft.AspNetCore.Identity;
using Auth.Database;
using Auth.Dto;
using Auth.Interfaces;
using Auth.Models;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;

using System.Security.Claims;

public class AuthenticationService : IAuthentication
{
    private readonly IPasswordHasher<IdentityUser> _IPasswordHasher;
    private readonly UserManager<IdentityUser> _UserManager;
    private readonly SignInManager<IdentityUser> _SignInManager;
    private readonly AppDbContext _AppDbContext;
    private readonly IJwtService _JwtService;

    public AuthenticationService(
        IPasswordHasher<IdentityUser> passwordHasher,
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManger,
        AppDbContext appDbContext,
        IJwtService jwtService
    )
    {
        this._IPasswordHasher = passwordHasher;
        this._UserManager = userManager;
        this._SignInManager = signInManger;
        this._AppDbContext = appDbContext;
        this._JwtService = jwtService;
    }

    public async Task<IdentityResult> Signup(CreateUserDto createUserDto)
    {
        var recaptchaResponse = await _JwtService.ValidateCaptca(createUserDto.RecaptchaToken);
        if (!recaptchaResponse.Success)
        {
            return IdentityResult.Failed(new IdentityError { Description = "recaptcha validation failed." });
        }
        var isUserCreated = await _UserManager.FindByEmailAsync(createUserDto.Email);
        if (isUserCreated != null)
        {
            return IdentityResult.Failed(new IdentityError { Description = "user already exist" });
        }
        var (username, email, phonenumber, password) = createUserDto;

        var user = new IdentityUser
        {
            UserName = username,
            Email = email,
            PhoneNumber = phonenumber,
        };

        user.PasswordHash = _IPasswordHasher.HashPassword(user, password);
        var result = await _UserManager.CreateAsync(user);

        var key = await _UserManager.GenerateEmailConfirmationTokenAsync(user);
        var encodedKey = System.Net.WebUtility.UrlEncode(key);

        _JwtService.SendEmail(user.UserName, user.Email, encodedKey);

        return result;
    }

    public async Task<IdentityResult> ResendConfirmation(string email)
    {
        var userInfo = await _UserManager.FindByEmailAsync(email);
        if (userInfo == null)
        {
            return IdentityResult.Failed(
                new IdentityError { Description = "Email might be wrong" }
            );
        }

        var key = await _UserManager.GenerateEmailConfirmationTokenAsync(userInfo);
        var encodedKey = System.Net.WebUtility.UrlEncode(key);

        _JwtService.SendEmail(userInfo.UserName, userInfo.Email, encodedKey);

        return IdentityResult.Success;
    }


    public async Task<AuthTokenResponseDto> RefreshToken(string refreshToken)
    {
        var handler = new JwtSecurityTokenHandler();
        var jsonToken = handler.ReadToken(refreshToken);
        var token = jsonToken as JwtSecurityToken;
        var userId = token.Payload.First(t => t.Key == JwtRegisteredClaimNames.Sub).Value.ToString();
        var normalizedId = Guid.Parse(userId);

        var userToken = _AppDbContext.RefreshTokens.FirstOrDefault(r => r.PersonId == normalizedId);

        var now = DateTime.UtcNow;
        Console.WriteLine($"the values : {now} and {userToken.Expires}");

        if (userToken.Expires <= now)
        {
            return new AuthTokenResponseDto { Succeeded = false, Message = "Token expired" };
        }



        // Now it's safe to access
        userToken.IsRevoked = true;
        await _AppDbContext.SaveChangesAsync();

        var userEmail = token.Payload.First(t => t.Key == ClaimTypes.Email).Value.ToString();
        var userInfo = await _UserManager.FindByEmailAsync(userEmail);
        if (userInfo == null)
        {
            return new AuthTokenResponseDto { Succeeded = false, Message = "something went wrong" };

        }
        (var access_token, var refresh_token) = _JwtService.GenerateToken(userInfo.Id, userInfo.UserName, userInfo.Email, userInfo.PhoneNumber);



        return new AuthTokenResponseDto { Succeeded = true, AccessToken = access_token, RefreshToken = refresh_token, Message = "success" };




    }

    public async Task<AuthTokenResponseDto> Login(HttpResponse response, LoginDto loginDto)
    {
        var user = await _UserManager.FindByEmailAsync(loginDto.Email);

        if (user == null)
        {
            return new AuthTokenResponseDto { Succeeded = false, Message = "User not found" };
        }
        var IsUserVerified = user.EmailConfirmed;
        if (!IsUserVerified)
        {

            return new AuthTokenResponseDto { Succeeded = false, Message = $"Please check your email for verification: {user.Email}." };
        }

        var IsPasswordCorrect = await _UserManager.CheckPasswordAsync(user, loginDto.Password);
        if (!IsPasswordCorrect)
        {
            return new AuthTokenResponseDto { Succeeded = false, Message = "Password is Wrong." };
        }

        var (access_token, refresh_token) = _JwtService.GenerateToken(
            user.Id,
            user.UserName!,
            user.Email,
            user.PhoneNumber!
        );
        response.Cookies.Append(
            "access_token",
            access_token,
            new CookieOptions
            {
                HttpOnly = true,
                Expires = DateTime.UtcNow.AddMinutes(30),
                Secure = true,
            }
        );

        await _AppDbContext.RefreshTokens.AddAsync(
            new RefreshToken { PersonId = Guid.Parse(user.Id), Token = refresh_token, Expires = DateTime.UtcNow.AddDays(7) }
        );
        await _AppDbContext.SaveChangesAsync();

        return new AuthTokenResponseDto
        {
            Succeeded = true,
            AccessToken = access_token,
            RefreshToken = refresh_token,
        };
    }
    // public async Task<AuthTokenResponseDto> Refresh(string RefreshToken)
    // {
    //     // var user = _UserManager.Fin
    // }
    //
}
