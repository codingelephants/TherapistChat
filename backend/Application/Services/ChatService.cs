using TherapistChatAPI.Application.Interfaces;
using TherapistChatAPI.Domain.Entities;
using TherapistChatAPI.Domain.Interfaces;

namespace TherapistChatAPI.Application.Services;

public class ChatService : IChatService
{
    private readonly IChatRepository _chatRepository;
    private readonly IMessageRepository _messageRepository;
    private readonly IUserRepository _userRepository;

    public ChatService(
        IChatRepository chatRepository,
        IMessageRepository messageRepository,
        IUserRepository userRepository)
    {
        _chatRepository = chatRepository;
        _messageRepository = messageRepository;
        _userRepository = userRepository;
    }

    public async Task<Chat> CreateChatAsync(string userName, string? userEmail = null)
    {
        var user = await _userRepository.CreateOrGetUserAsync(userName, userEmail);
        
        // Check if user has a recent active chat (within last 30 minutes)
        var existingChat = await GetOrCreateActiveChatAsync(user.Id);
        
        return existingChat;
    }

    private async Task<Chat> GetOrCreateActiveChatAsync(Guid userId)
    {
        // Look for an existing chat that was updated within the last 30 minutes
        var thirtyMinutesAgo = DateTime.UtcNow.AddMinutes(-30);
        
        var existingChats = await _chatRepository.GetChatsByUserIdAsync(userId);
        var activeChat = existingChats
            .Where(c => c.UpdatedAt >= thirtyMinutesAgo)
            .OrderByDescending(c => c.UpdatedAt)
            .FirstOrDefault();

        if (activeChat != null)
        {
            return activeChat;
        }

        // No active chat found, create a new one
        return await _chatRepository.CreateChatForUserAsync(userId);
    }

    public async Task<Message> AddMessageAsync(Guid chatId, string role, string content, string? model = null, double? temperature = null)
    {
        var message = await _messageRepository.AddMessageToChatAsync(chatId, role, content, model, temperature);
        
        // Update chat's updated timestamp
        var chat = await _chatRepository.GetByIdAsync(chatId);
        if (chat != null)
        {
            chat.UpdatedAt = DateTime.UtcNow;
            await _chatRepository.UpdateAsync(chat);
        }

        return message;
    }

    public async Task<IEnumerable<Chat>> GetRecentChatsAsync(int count = 50)
    {
        return await _chatRepository.GetRecentChatsAsync(count);
    }

    public async Task<Chat?> GetChatWithMessagesAsync(Guid chatId)
    {
        return await _chatRepository.GetChatWithMessagesAsync(chatId);
    }

    public async Task<IEnumerable<Message>> GetChatMessagesAsync(Guid chatId)
    {
        return await _messageRepository.GetMessagesByChatIdAsync(chatId);
    }
}


