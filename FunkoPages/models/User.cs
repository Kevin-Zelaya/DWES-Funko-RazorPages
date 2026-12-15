using System.ComponentModel.DataAnnotations;

using Microsoft.AspNetCore.Identity;

public class AppUser : IdentityUser<long>
{
    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? LastLoginAt { get; set; }

    public string? RefreshToken { get; set; }

    public DateTime? RefreshTokenExpiry { get; set; }
}