using Microsoft.AspNetCore.Identity;

namespace ClientFlow.Api.Models;

public class AppUser : IdentityUser<Guid>
{
    // Auth only — profile data lives in public.users (UserProfile)
}