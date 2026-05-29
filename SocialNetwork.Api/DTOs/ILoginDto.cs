namespace SocialNetwork.Api.DTOs
{
    public interface ILoginDto
    {
        string Email { get; set; }
        string Password { get; set; }
    }
}