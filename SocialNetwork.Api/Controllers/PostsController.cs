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
    public class PostsController : ControllerBase
    {
        private readonly IPostRepository _postRepo;

        public PostsController(IPostRepository postRepo) => _postRepo = postRepo;

        private int CurrentUserId =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);


        [Authorize]        
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var posts = await _postRepo.GetAllAsync(page, pageSize);
            return Ok(posts.Select(p => Mapper.ToDto(p, CurrentUserId)));
        }

        [Authorize]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var post = await _postRepo.GetByIdAsync(id);
            if (post is null) return NotFound(new { message = "Post not found." });
            return Ok(Mapper.ToDto(post, CurrentUserId));
        }

        [Authorize]
        [HttpGet("user/{userId:int}")]
        public async Task<IActionResult> GetByUser(int userId)
        {
            var posts = await _postRepo.GetByUserIdAsync(userId);
            return Ok(posts.Select(p => Mapper.ToDto(p, CurrentUserId)));
        }

        // POST /api/posts
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(CreatePostDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Content))
                return BadRequest(new { message = "Content cannot be empty." });

            var post = new Post
            {
                content = dto.Content,
                UserId = CurrentUserId
            };

            await _postRepo.CreateAsync(post);

            // Reload with navigation properties
            var created = await _postRepo.GetByIdAsync(post.postId);
            return CreatedAtAction(nameof(GetById), new { id = post.postId }, Mapper.ToDto(created!, CurrentUserId));
        }

        // PUT /api/posts/{id}
        [Authorize]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, CreatePostDto dto)
        {
            var post = await _postRepo.GetByIdAsync(id);
            if (post is null) return NotFound(new { message = "Post not found." });
            if (post.UserId != CurrentUserId) return Forbid();

            post.content = dto.Content;
            post.UpdatedAt = DateTime.UtcNow;

            await _postRepo.UpdateAsync(post);
            return Ok(Mapper.ToDto(post, CurrentUserId));
        }

        // DELETE /api/posts/{id}
        [Authorize]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var post = await _postRepo.GetByIdAsync(id);
            if (post is null) return NotFound(new { message = "Post not found." });
            if (post.UserId != CurrentUserId) return Forbid();

            await _postRepo.DeleteAsync(post);
            return NoContent();
        }
    }
}
