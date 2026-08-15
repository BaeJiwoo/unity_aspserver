namespace CasualRpgServer.DTOs;

public class RegisterResponse
{
    public int UserId { get; set; }

    public string Email { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
