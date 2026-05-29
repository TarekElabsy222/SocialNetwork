using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialNetwork.Api.DTOs;
using SocialNetwork.Api.Helpers;
using SocialNetwork.Api.Models.Entities;
using SocialNetwork.Api.Repositories.Interfaces;
using System.Security.Claims;

namespace SocialNetwork.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentRepository _commentRepo;
        private readonly IPostRepository _postRepo;
        private readonly INotificationRepository _notifRepo;
        private readonly IUserRepository _userRepo;

        public CommentsController(
            ICommentRepository commentRepo,
            IPostRepository postRepo,
            INotificationRepository notifRepo,
            IUserRepository userRepo)
        {
            _commentRepo = commentRepo;
            _postRepo = postRepo;
            //_notifRepo = notifRepo;
            _userRepo = userRepo;
        }

        private int CurrentUserId =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET /api/posts/{postId}/comments
        [HttpGet]
        public async Task<IActionResult> GetComments(int postId)
        {
            var post = await _postRepo.GetByIdAsync(postId);
            if (post is null) return NotFound(new { message = "Post not found." });

            var comments = await _commentRepo.GetByPostIdAsync(postId);
            return Ok(comments.Select(Mapper.ToDto));
        }

        // POST /api/posts/{postId}/comments
        [HttpPost]
        public async Task<IActionResult> AddComment(int postId, CreateCommentDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Content))
                return BadRequest(new { message = "Content cannot be empty." });

            var post = await _postRepo.GetByIdAsync(postId);
            if (post is null) return NotFound(new { message = "Post not found." });

            var comment = new Comment
            {
                Content = dto.Content,
                UserId = CurrentUserId,
                PostId = postId
            };

            await _commentRepo.CreateAsync(comment);

            // Notify post owner (not yourself)
            if (post.UserId != CurrentUserId)
            {
                var commenter = await _userRepo.GetByIdAsync(CurrentUserId);
                await _notifRepo.CreateAsync(new Notification
                {
                    UserId = post.UserId,
                    Type = NotificationType.Comment,
                    Message = $"{commenter!.Username} commented on your post.",
                    RelatedPostId = postId,
                    RelatedUserId = CurrentUserId
                });
            }

            // Reload to get User navigation
            var created = await _commentRepo.GetByIdAsync(comment.Id);
            return Ok(Mapper.ToDto(created!));
        }

        // DELETE /api/posts/{postId}/comments/{commentId}
        [HttpDelete("{commentId:int}")]
        public async Task<IActionResult> DeleteComment(int postId, int commentId)
        {
            var comment = await _commentRepo.GetByIdAsync(commentId);
            if (comment is null || comment.PostId != postId)
                return NotFound(new { message = "Comment not found." });

            if (comment.UserId != CurrentUserId) return Forbid();

            await _commentRepo.DeleteAsync(comment);
            return NoContent();
        }
    }
}
