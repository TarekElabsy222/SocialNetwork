namespace SocialNetwork.Api.Models.Entities
{
    public class Post
    {
        public int postId { get; set; }
        public string content { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; }

        // navigation property
        public int UserId { get; set; }
        public  User User { get; set; }

        public ICollection<Comment> Comments { get; set; }

        public ICollection<Like> Likes { get; set; }

    }
    
}

