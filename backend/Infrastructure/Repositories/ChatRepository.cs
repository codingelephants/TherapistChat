using Microsoft.EntityFrameworkCore;
using TherapistChatAPI.Domain.Entities;
using TherapistChatAPI.Domain.Interfaces;
using TherapistChatAPI.Infrastructure.Data;

namespace TherapistChatAPI.Infrastructure.Repositories;

public class ChatRepository : IChatRepository
{
    private readonly ApplicationDbContext _context;

    public ChatRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Chat?> GetByIdAsync(Guid id)
    {
        return await _context.Chats
            .Include(c => c.User)
            .Include(c => c.Messages)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IEnumerable<Chat>> GetAllAsync()
    {
        return await _context.Chats
            .Include(c => c.User)
            .Include(c => c.Messages)
            .ToListAsync();
    }

    public async Task<IEnumerable<Chat>> FindAsync(System.Linq.Expressions.Expression<Func<Chat, bool>> predicate)
    {
        return await _context.Chats
            .Include(c => c.User)
            .Include(c => c.Messages)
            .Where(predicate)
            .ToListAsync();
    }

    public async Task<Chat> AddAsync(Chat entity)
    {
        _context.Chats.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(Chat entity)
    {
        _context.Chats.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Chat entity)
    {
        _context.Chats.Remove(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<int> CountAsync(System.Linq.Expressions.Expression<Func<Chat, bool>>? predicate = null)
    {
        var query = _context.Chats.AsQueryable();
        if (predicate != null)
        {
            query = query.Where(predicate);
        }
        return await query.CountAsync();
    }

    public async Task<IEnumerable<Chat>> GetChatsByUserIdAsync(Guid userId)
    {
        return await _context.Chats
            .Include(c => c.User)
            .Include(c => c.Messages)
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.UpdatedAt)
            .ToListAsync();
    }

    public async Task<Chat?> GetChatWithMessagesAsync(Guid chatId)
    {
        return await _context.Chats
            .Include(c => c.User)
            .Include(c => c.Messages.OrderBy(m => m.CreatedAt))
            .FirstOrDefaultAsync(c => c.Id == chatId);
    }

    public async Task<IEnumerable<Chat>> GetRecentChatsAsync(int count = 50)
    {
        return await _context.Chats
            .Include(c => c.User)
            .Include(c => c.Messages)
            .OrderByDescending(c => c.UpdatedAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<Chat> CreateChatForUserAsync(Guid userId, string? title = null)
    {
        var chat = new Chat
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = title,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        return await AddAsync(chat);
    }
}




