using ChallengeBG.Shared.Common;

namespace ChallengeBG.Modules.Users.Domain.Entity;

public class User : BaseEntity
{
    public string Uuid { get; set; } = Guid.NewGuid().ToString();
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public bool? State { get; set; } = true;
    public string? Role { get; set; } = "User"; // Admin, User, etc.
}