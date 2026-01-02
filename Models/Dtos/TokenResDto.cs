namespace AuthWebAPI.Models;

public class TokenResDto
{
    public required string AccessToken { get; set; }
    public required string RefreshToken { get; set; }
}