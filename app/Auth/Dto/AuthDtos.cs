namespace Auth.Dto;

using System.ComponentModel.DataAnnotations;

public record CreateUserDto
{
    [Required]
    public string Username { get; set; }

    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    [Phone]
    public string Phonenumber { get; set; }

    [Required]
    public string Password { get; set; }

    [Required]
    public string RecaptchaToken { get; set; }

    public void Deconstruct(
        out string username,
        out string email,
        out string phonenumber,
        out string password
    )
    {
        username = Username;
        email = Email;
        phonenumber = Phonenumber;
        password = Password;
        password = Password;
    }
}

public record LoginDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public string Password { get; set; }
}

public record AuthTokenResponseDto
{
    public bool Succeeded { get; set; }
    public string Message { get; set; }
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
}

public record RecaptchaResponse
{
    public bool Success { get; set; }
    public bool ErrorCodes { get; set; }
}
