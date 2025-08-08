namespace Auth.Database;

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Auth.Models;

public class AppDbContext : IdentityDbContext
{
    public AppDbContext(DbContextOptions options)
        : base(options) { }

    public DbSet<RefreshToken> RefreshTokens { get; set; }
}
