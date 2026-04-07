namespace AuthRole.Domain.Entities;

public sealed class UserProfile
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? AvatarUrl { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}
