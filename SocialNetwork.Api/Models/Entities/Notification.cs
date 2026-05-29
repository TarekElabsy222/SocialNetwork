namespace SocialNetwork.Api.Models.Entities
{
    public enum NotificationType
    {
        Like,
        Comment,
        FriendRequest,
        FriendRequestAccepted
    }
    public class Notification
    {
        public int Id { get; set; }
        public string Message { get; set; } = string.Empty;
        public NotificationType Type { get; set; }
        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Optional reference to related entity
        public int? RelatedPostId { get; set; }
        public int? RelatedUserId { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;
    }
}

