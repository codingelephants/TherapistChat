using TherapistChatAPI.Domain.Entities;

namespace TherapistChatAPI.Domain.Interfaces;

public interface IChatRepository : IRepository<Chat>
{
    Task<IEnumerable<Chat>> GetChatsByUserIdAsync(Guid userId);
    Task<Chat?> GetChatWithMessagesAsync(Guid chatId);
    Task<IEnumerable<Chat>> GetRecentChatsAsync(int count = 50);
    Task<Chat> CreateChatForUserAsync(Guid userId, string? title = null);
}




