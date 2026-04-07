namespace AuthRole.Application.Interfaces;

public interface IUserContext
{
    Guid? UserId { get; }
    string? IpAddress { get; set; }
    string? UserAgent { get; set; }
}
