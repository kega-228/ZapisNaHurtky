using Microsoft.AspNetCore.Identity;

namespace ZapisNaHurtky.Models;

public class AppUser : IdentityUser
{
    public string StudentName { get; set; } = string.Empty;
}