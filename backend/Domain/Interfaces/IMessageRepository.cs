using TherapistChatAPI.Domain.Entities;

namespace TherapistChatAPI.Domain.Interfaces;

public interface IMessageRepository : IRepository<Message>
{
    Task<IEnumerable<Message>> GetMessagesByChatIdAsync(Guid chatId);
    Task<Message> AddMessageToChatAsync(Guid chatId, string role, string content, string? model = null, double? temperature = null);
}




