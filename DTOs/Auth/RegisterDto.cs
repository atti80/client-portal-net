// DTOs/Auth/RegisterDto.cs
namespace ClientFlow.Api.DTOs;

public class RegisterDto
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string OrgName { get; set; } = null!;  // creates the org on signup
}