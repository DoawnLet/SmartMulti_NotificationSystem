using Microsoft.AspNetCore.Mvc;
using Notification.Application.DTOs.Requests;
using Notification.Application.Interfaces;

namespace SmartMulti_NotificationSystem.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationController : ControllerBase
{
    private readonly INotificationService _service;

    public NotificationController(INotificationService service)
    {
        _service = service;
    }

    /// <summary>Creates a notification and publishes it to the queue.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateNotificationRequest request)
    {
        await _service.CreateNotificationAsync(request);
        return Ok(new { message = "Notification created and queued." });
    }

    /// <summary>Gets all notifications for a specific user.</summary>
    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetByUser(Guid userId)
    {
        var result = await _service.GetUserNotificationsAsync(userId);
        return Ok(result);
    }

    /// <summary>Marks a user notification as read.</summary>
    [HttpPatch("{userNotificationId:guid}/read")]
    public async Task<IActionResult> MarkAsRead(Guid userNotificationId)
    {
        await _service.MarkAsReadAsync(userNotificationId);
        return NoContent();
    }
}
