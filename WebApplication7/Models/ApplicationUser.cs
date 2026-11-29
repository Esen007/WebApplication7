using Microsoft.AspNetCore.Identity;

namespace WebApplication7.Models;

public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;
}
