using Microsoft.AspNetCore.Identity;

namespace GlassV_2627.Models;

public class User : IdentityUser<int>
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int Age { get; set; }
}