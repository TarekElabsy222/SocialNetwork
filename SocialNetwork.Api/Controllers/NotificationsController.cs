using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialNetwork.Api.Helpers;
using SocialNetwork.Api.Repositories.Interfaces;
using System.Security.Claims;

namespace SocialNetwork.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationRepository _notifRepo;

        public NotificationsController(INotificationRepository notifRepo) =>
            _notifRepo = notifRepo;

        private int CurrentUserId =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET /api/notifications
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll()
        {
            var notifications = await _notifRepo.GetByUserIdAsync(CurrentUserId);
            return Ok(notifications.Select(Mapper.ToDto));
        }

        // GET /api/notifications/unread-count
        [HttpGet("unread-count")]
        public async Task<IActionResult> GetUnreadCount()
        {
            var count = await _notifRepo.GetUnreadCountAsync(CurrentUserId);
            return Ok(new { unreadCount = count });
        }

        // PUT /api/notifications/mark-all-read
        [HttpPut("mark-all-read")]
        public async Task<IActionResult> MarkAllRead()
        {
            await _notifRepo.MarkAllReadAsync(CurrentUserId);
            return Ok(new { message = "All notifications marked as read." });
        }

        // PUT /api/notifications/{id}/read
        [HttpPut("{id:int}/read")]
        public async Task<IActionResult> MarkOneRead(int id)
        {
            var notification = await _notifRepo.GetByIdAsync(id);
            if (notification is null) return NotFound();
            if (notification.UserId != CurrentUserId) return Forbid();

            await _notifRepo.MarkOneReadAsync(notification);
            return Ok(Mapper.ToDto(notification));
        }
    }

}
