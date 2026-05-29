using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SocialNetwork.Api.Helpers;
using SocialNetwork.Api.Models.Entities;
using SocialNetwork.Api.Repositories.Interfaces;
using System.Security.Claims;

namespace SocialNetwork.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FriendsController : ControllerBase
    {
        private readonly IFriendRequestRepository _friendRepo;
        private readonly INotificationRepository _notifRepo;
        private readonly IUserRepository _userRepo;

        public FriendsController(
            IFriendRequestRepository friendRepo,
            INotificationRepository notifRepo,
            IUserRepository userRepo)
        {
            _friendRepo = friendRepo;
            _notifRepo = notifRepo;
            _userRepo = userRepo;
        }

        private int CurrentUserId =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET /api/friends  → list of accepted friends
        [HttpGet]
        public async Task<IActionResult> GetFriends()
        {
            var requests = await _friendRepo.GetFriendsAsync(CurrentUserId);
            var friends = requests.Select(r =>
                r.SenderId == CurrentUserId
                    ? Mapper.ToDto(r.Receiver)
                    : Mapper.ToDto(r.Sender));
            return Ok(friends);
        }

        // GET /api/friends/requests/received  → pending incoming requests
        [HttpGet("requests/received")]
        public async Task<IActionResult> GetReceivedRequests()
        {
            var requests = await _friendRepo.GetPendingReceivedAsync(CurrentUserId);
            return Ok(requests.Select(Mapper.ToDto));
        }

        // GET /api/friends/requests/sent  → my sent requests
        [HttpGet("requests/sent")]
        public async Task<IActionResult> GetSentRequests()
        {
            var requests = await _friendRepo.GetSentAsync(CurrentUserId);
            return Ok(requests.Select(Mapper.ToDto));
        }

        // POST /api/friends/requests/{receiverId}  → send friend request
        [HttpPost("requests/{receiverId:int}")]
        public async Task<IActionResult> SendRequest(int receiverId)
        {
            if (receiverId == CurrentUserId)
                return BadRequest(new { message = "You can't send a friend request to yourself." });

            var receiver = await _userRepo.GetByIdAsync(receiverId);
            if (receiver is null) return NotFound(new { message = "User not found." });

            // Check if request already exists in either direction
            var existing = await _friendRepo.GetBySenderAndReceiverAsync(CurrentUserId, receiverId)
                        ?? await _friendRepo.GetBySenderAndReceiverAsync(receiverId, CurrentUserId);

            if (existing is not null)
                return BadRequest(new { message = "Friend request already exists.", status = existing.Status.ToString() });

            var request = new FriendRequest
            {
                SenderId = CurrentUserId,
                ReceiverId = receiverId
            };

            await _friendRepo.CreateAsync(request);

            var sender = await _userRepo.GetByIdAsync(CurrentUserId);
            await _notifRepo.CreateAsync(new Notification
            {
                UserId = receiverId,
                Type = NotificationType.FriendRequest,
                Message = $"{sender!.Username} sent you a friend request.",
                RelatedUserId = CurrentUserId
            });

            var created = await _friendRepo.GetByIdAsync(request.Id);
            return Ok(Mapper.ToDto(created!));
        }

        // PUT /api/friends/requests/{requestId}/accept
        [HttpPut("requests/{requestId:int}/accept")]
        public async Task<IActionResult> AcceptRequest(int requestId)
        {
            var request = await _friendRepo.GetByIdAsync(requestId);
            if (request is null) return NotFound(new { message = "Request not found." });
            if (request.ReceiverId != CurrentUserId) return Forbid();
            if (request.Status != FriendRequestStatus.Pending)
                return BadRequest(new { message = "Request is no longer pending." });

            request.Status = FriendRequestStatus.Accepted;
            request.UpdatedAt = DateTime.UtcNow;
            await _friendRepo.UpdateAsync(request);

            var accepter = await _userRepo.GetByIdAsync(CurrentUserId);
            await _notifRepo.CreateAsync(new Notification
            {
                UserId = request.SenderId,
                Type = NotificationType.FriendRequestAccepted,
                Message = $"{accepter!.Username} accepted your friend request.",
                RelatedUserId = CurrentUserId
            });

            return Ok(Mapper.ToDto(request));
        }

        // PUT /api/friends/requests/{requestId}/reject
        [HttpPut("requests/{requestId:int}/reject")]
        public async Task<IActionResult> RejectRequest(int requestId)
        {
            var request = await _friendRepo.GetByIdAsync(requestId);
            if (request is null) return NotFound(new { message = "Request not found." });
            if (request.ReceiverId != CurrentUserId) return Forbid();
            if (request.Status != FriendRequestStatus.Pending)
                return BadRequest(new { message = "Request is no longer pending." });

            request.Status = FriendRequestStatus.Rejected;
            request.UpdatedAt = DateTime.UtcNow;
            await _friendRepo.UpdateAsync(request);

            return Ok(new { message = "Request rejected." });
        }

        // DELETE /api/friends/requests/{requestId}  → cancel sent request
        [HttpDelete("requests/{requestId:int}")]
        public async Task<IActionResult> CancelRequest(int requestId)
        {
            var request = await _friendRepo.GetByIdAsync(requestId);
            if (request is null) return NotFound(new { message = "Request not found." });
            if (request.SenderId != CurrentUserId) return Forbid();

            await _friendRepo.DeleteAsync(request);
            return NoContent();
        }

        // DELETE /api/friends/{friendId}  → unfriend
        [HttpDelete("{friendId:int}")]
        public async Task<IActionResult> Unfriend(int friendId)
        {
            var request = await _friendRepo.GetBySenderAndReceiverAsync(CurrentUserId, friendId)
                       ?? await _friendRepo.GetBySenderAndReceiverAsync(friendId, CurrentUserId);

            if (request is null || request.Status != FriendRequestStatus.Accepted)
                return NotFound(new { message = "Friendship not found." });

            await _friendRepo.DeleteAsync(request);
            return NoContent();
        }
    }
}
