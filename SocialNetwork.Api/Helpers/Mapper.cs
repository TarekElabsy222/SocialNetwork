using SocialNetwork.Api.DTOs;
using SocialNetwork.Api.Models.Entities;

namespace SocialNetwork.Api.Helpers
{
    public static class Mapper
    {
        public static UserDto ToDto(User user) => new()
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Bio = user.Bio,
            ProfilePictureUrl = user.ProfilePictureUrl,
            CreatedAt = user.CreatedAt
        };

        public static PostDto ToDto(Post post, int currentUserId) => new()
        {
            Id = post.postId,
            Content = post.content,
            CreatedAt = post.CreatedAt,
            UpdatedAt = post.UpdatedAt,
            Author = ToDto(post.User),
            LikesCount = post.Likes.Count,
            CommentsCount = post.Comments.Count,
            IsLikedByMe = post.Likes.Any(l => l.UserId == currentUserId)
        };

        public static CommentDto ToDto(Comment comment) => new()
        {
            Id = comment.Id,
            Content = comment.Content,
            CreatedAt = comment.CreatedAt,
            Author = ToDto(comment.User)
        };

        public static FriendRequestDto ToDto(FriendRequest request) => new()
        {
            Id = request.Id,
            Sender = ToDto(request.Sender),
            Receiver = ToDto(request.Receiver),
            Status = request.Status.ToString(),
            CreatedAt = request.CreatedAt
        };

        public static NotificationDto ToDto(Notification notification) => new()
        {
            Id = notification.Id,
            Message = notification.Message,
            Type = notification.Type.ToString(),
            IsRead = notification.IsRead,
            CreatedAt = notification.CreatedAt,
            RelatedPostId = notification.RelatedPostId,
            RelatedUserId = notification.RelatedUserId
        };
    }
}
