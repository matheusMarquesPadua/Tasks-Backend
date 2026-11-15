using Microsoft.AspNetCore.Identity;

namespace task.Src.Domain.Entities.Identity;

public class ApplicationUser : IdentityUser<int>
{
    // Additional properties or methods can be added here
    public string FullName { get; set; } = string.Empty;
}
