namespace Auth.Models;

using Microsoft.AspNetCore.Identity;

public class RefreshToken
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Token { get; set; }
    public Guid PersonId { get; set; }
    public DateTime Expires { get; set; } = DateTime.UtcNow;
    public bool IsRevoked { get; set; } = false;
    public bool IsUsed { get; set; } = false;
}
