using Microsoft.EntityFrameworkCore;
using TherapistChatAPI.Domain.Entities;
using TherapistChatAPI.Domain.Interfaces;
using TherapistChatAPI.Infrastructure.Data;

namespace TherapistChatAPI.Infrastructure.Repositories;

public class MessageRepository : IMessageRepository
{
    private readonly ApplicationDbContext _context;

    public MessageRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Message?> GetByIdAsync(Guid id)
    {
        return await _context.Messages
            .Include(m => m.Chat)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<IEnumerable<Message>> GetAllAsync()
    {
        return await _context.Messages
            .Include(m => m.Chat)
            .ToListAsync();
    }

    public async Task<IEnumerable<Message>> FindAsync(System.Linq.Expressions.Expression<Func<Message, bool>> predicate)
    {
        return await _context.Messages
            .Include(m => m.Chat)
            .Where(predicate)
            .ToListAsync();
    }

    public async Task<Message> AddAsync(Message entity)
    {
        _context.Messages.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(Message entity)
    {
        _context.Messages.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Message entity)
    {
        _context.Messages.Remove(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<int> CountAsync(System.Linq.Expressions.Expression<Func<Message, bool>>? predicate = null)
    {
        var query = _context.Messages.AsQueryable();
        if (predicate != null)
        {
            query = query.Where(predicate);
        }
        return await query.CountAsync();
    }

    public async Task<IEnumerable<Message>> GetMessagesByChatIdAsync(Guid chatId)
    {
        return await _context.Messages
            .Include(m => m.Chat)
            .Where(m => m.ChatId == chatId)
            .OrderBy(m => m.CreatedAt)
            .ToListAsync();
    }

    public async Task<Message> AddMessageToChatAsync(Guid chatId, string role, string content, string? model = null, double? temperature = null)
    {
        var message = new Message
        {
            Id = Guid.NewGuid(),
            ChatId = chatId,
            Role = role,
            Content = content,
            Model = model,
            Temperature = temperature,
            CreatedAt = DateTime.UtcNow
        };

        return await AddAsync(message);
    }
}




