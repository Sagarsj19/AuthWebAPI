namespace AuthWebAPI.Models;

public class RefreshTokenReqDto
{
    public int UserId { get; set; }
    public required string RefreshToken { get; set; }
}