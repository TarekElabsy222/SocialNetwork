namespace SocialNetwork.Api.DTOs
{
    // ── Friend Request ────────────────────────────────────
    public class FriendRequestDto
    {
        public int Id { get; set; }
        public UserDto Sender { get; set; } = null!;
        public UserDto Receiver { get; set; } = null!;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
