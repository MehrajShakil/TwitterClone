using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TwitterClone.Api.Extensions;
using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;

namespace TwitterClone.Api.Controllers
{

    // api/notifications - always the signed-in user's own notifications.
    // There is no POST: the API creates them when someone likes, comments or mentions.
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class NotificationsController : ControllerBase
    {

        private readonly INotificationService _notificationService;

        public NotificationsController(
            INotificationService notificationService)
        {
            _notificationService = notificationService;
        }


        // GET /api/notifications?before={createdAt of the last one you have}
        [HttpGet]
        [ProducesResponseType(typeof(NotificationPageDto), StatusCodes.Status200OK)]
        public IActionResult GetNotifications([FromQuery] DateTimeOffset? before)
        {
            return Ok(_notificationService.GetNotifications(User.GetUserId(), before?.UtcDateTime));
        }

        // GET /api/notifications/unread-count
        [HttpGet("unread-count")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetUnreadCount()
        {
            return Ok(new { count = _notificationService.CountUnread(User.GetUserId()) });
        }

        // PATCH /api/notifications/{id}/read
        [HttpPatch("{id:guid}/read")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult MarkAsRead([FromRoute] Guid id)
        {
            return _notificationService.MarkAsRead(User.GetUserId(), id) ? NoContent() : NotFound();
        }

        // PATCH /api/notifications/read-all
        [HttpPatch("read-all")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public IActionResult MarkAllAsRead()
        {
            _notificationService.MarkAllAsRead(User.GetUserId());

            return NoContent();
        }

        // DELETE /api/notifications/{id}
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult DeleteNotification([FromRoute] Guid id)
        {
            return _notificationService.DeleteNotification(User.GetUserId(), id) ? NoContent() : NotFound();
        }
    }
}
