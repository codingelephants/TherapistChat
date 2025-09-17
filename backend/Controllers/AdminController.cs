using Microsoft.AspNetCore.Mvc;
using TherapistChatAPI.Application.Interfaces;
using TherapistChatAPI.Attributes;
using TherapistChatAPI.Domain.Entities;

namespace TherapistChatAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;
    private readonly IChatService _chatService;

    public AdminController(IAdminService adminService, IChatService chatService)
    {
        _adminService = adminService;
        _chatService = chatService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        try
        {
            var token = await _adminService.AuthenticateAsync(request.Username, request.Password);
            return Ok(new { token });
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized(new { error = "Invalid credentials" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Internal server error", details = ex.Message });
        }
    }

    [HttpGet("chats")]
    [AdminAuthorization]
    public async Task<IActionResult> GetChats([FromQuery] int count = 50)
    {
        try
        {
            var chats = await _chatService.GetRecentChatsAsync(count);
            var chatDtos = chats.Select(chat => new
            {
                chat.Id,
                chat.Title,
                UserName = chat.User.Name,
                UserEmail = chat.User.Email,
                MessageCount = chat.Messages.Count,
                chat.CreatedAt,
                chat.UpdatedAt,
                LastMessage = chat.Messages.OrderByDescending(m => m.CreatedAt).FirstOrDefault()?.Content
            });

            return Ok(chatDtos);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Internal server error", details = ex.Message });
        }
    }

    [HttpGet("chats/{chatId}")]
    [AdminAuthorization]
    public async Task<IActionResult> GetChatDetails(Guid chatId)
    {
        try
        {
            var chat = await _chatService.GetChatWithMessagesAsync(chatId);
            if (chat == null)
            {
                return NotFound(new { error = "Chat not found" });
            }

            var chatDto = new
            {
                chat.Id,
                chat.Title,
                User = new
                {
                    chat.User.Id,
                    chat.User.Name,
                    chat.User.Email,
                    chat.User.CreatedAt,
                    chat.User.LastActiveAt
                },
                chat.CreatedAt,
                chat.UpdatedAt,
                Messages = chat.Messages.OrderBy(m => m.CreatedAt).Select(m => new
                {
                    m.Id,
                    m.Role,
                    m.Content,
                    m.Model,
                    m.Temperature,
                    m.CreatedAt
                })
            };

            return Ok(chatDto);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Internal server error", details = ex.Message });
        }
    }

    [HttpGet("stats")]
    [AdminAuthorization]
    public async Task<IActionResult> GetStats()
    {
        try
        {
            var chats = await _chatService.GetRecentChatsAsync(1000); // Get more for stats
            var totalChats = chats.Count();
            var totalMessages = chats.Sum(c => c.Messages.Count);
            var uniqueUsers = chats.Select(c => c.UserId).Distinct().Count();
            var todayChats = chats.Count(c => c.CreatedAt.Date == DateTime.UtcNow.Date);

            var stats = new
            {
                TotalChats = totalChats,
                TotalMessages = totalMessages,
                UniqueUsers = uniqueUsers,
                TodayChats = todayChats,
                AverageMessagesPerChat = totalChats > 0 ? Math.Round((double)totalMessages / totalChats, 2) : 0
            };

            return Ok(stats);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Internal server error", details = ex.Message });
        }
    }
}

public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}




