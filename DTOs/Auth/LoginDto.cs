// DTOs/Auth/LoginDto.cs
namespace ClientFlow.Api.DTOs;

public class LoginDto
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}