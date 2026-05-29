using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialNetwork.Api.Models.Entities;
using SocialNetwork.Api.Repositories.Interfaces;
using System.Security.Claims;

namespace SocialNetwork.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LikesController : ControllerBase
    {
        private readonly ILikeRepository _likeRepo;
        private readonly IPostRepository _postRepo;
        private readonly INotificationRepository _notifRepo;
        private readonly IUserRepository _userRepo;

        public LikesController(
            ILikeRepository likeRepo,
            IPostRepository postRepo,
            INotificationRepository notifRepo,
            IUserRepository userRepo)
        {
            _likeRepo = likeRepo;
            _postRepo = postRepo;
            _notifRepo = notifRepo;
            _userRepo = userRepo;
        }

        private int CurrentUserId =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // POST /api/posts/{postId}/likes  → toggle like
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> ToggleLike(int postId)
        {
            var post = await _postRepo.GetByIdAsync(postId);
            if (post is null) return NotFound(new { message = "Post not found." });

            var existing = await _likeRepo.GetAsync(CurrentUserId, postId);

            if (existing is not null)
            {
                await _likeRepo.DeleteAsync(existing);
                return Ok(new { liked = false, likesCount = post.Likes.Count - 1 });
            }

            await _likeRepo.CreateAsync(new Like { UserId = CurrentUserId, PostId = postId });

            // Notify post owner (not yourself)
            if (post.UserId != CurrentUserId)
            {
                var liker = await _userRepo.GetByIdAsync(CurrentUserId);
                await _notifRepo.CreateAsync(new Notification
                {
                    UserId = post.UserId,
                    Type = NotificationType.Like,
                    Message = $"{liker!.Username} liked your post.",
                    RelatedPostId = postId,
                    RelatedUserId = CurrentUserId
                });
            }

            return Ok(new { liked = true, likesCount = post.Likes.Count + 1 });
        }
    }
}
