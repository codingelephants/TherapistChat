using TherapistChatAPI.Domain.Entities;

namespace TherapistChatAPI.Application.Interfaces;

public interface IChatService
{
    Task<Chat> CreateChatAsync(string userName, string? userEmail = null);
    Task<Message> AddMessageAsync(Guid chatId, string role, string content, string? model = null, double? temperature = null);
    Task<IEnumerable<Chat>> GetRecentChatsAsync(int count = 50);
    Task<Chat?> GetChatWithMessagesAsync(Guid chatId);
    Task<IEnumerable<Message>> GetChatMessagesAsync(Guid chatId);
}




