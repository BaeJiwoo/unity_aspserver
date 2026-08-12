namespace CasualRpgServer.DTOs;

public class UserDto
{
    public int UserId { get; set; }
    public string Username { get; set; } = "";
    public string Nickname { get; set; } = "";
    public int Level { get; set; }
}