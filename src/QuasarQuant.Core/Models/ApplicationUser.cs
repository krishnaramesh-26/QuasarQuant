using Microsoft.AspNetCore.Identity;

namespace QuasarQuant.Core.Models;

public class ApplicationUser : IdentityUser<Guid>
{
    public UserProfile? Profile { get; set; }
}