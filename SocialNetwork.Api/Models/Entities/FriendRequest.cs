namespace SocialNetwork.Api.Models.Entities
{
    public enum FriendRequestStatus
    {
        Pending,
        Accepted,
        Rejected
    }
    public class FriendRequest
    {
        public int Id { get; set; }
        public FriendRequestStatus Status { get; set; } = FriendRequestStatus.Pending;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public int SenderId { get; set; }
        public User Sender { get; set; } = null!;

        public int ReceiverId { get; set; }
        public User Receiver { get; set; } = null!;
    }
}
