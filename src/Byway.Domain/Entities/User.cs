 using Microsoft.AspNetCore.Identity;

namespace Byway.Domain.Entities
{
    public class ApplicationUser : IdentityUser
    {
        // Custom fields لو محتاج
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; } 
    public string Role { get; set; } 
    public DateTime CreatedAt { get; set; }

    }
}
