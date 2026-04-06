using Microsoft.AspNetCore.Identity;

namespace AuthRole.Domain.Entities;

public class Role : IdentityRole<Guid>
{
    public string? Description { get; set; }
}
