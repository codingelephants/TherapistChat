using Microsoft.EntityFrameworkCore;
using TherapistChatAPI.Domain.Entities;
using TherapistChatAPI.Domain.Interfaces;
using TherapistChatAPI.Infrastructure.Data;

namespace TherapistChatAPI.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByIdAsync(Guid id)
    {
        return await _context.Users
            .Include(u => u.Chats)
            .FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        return await _context.Users
            .Include(u => u.Chats)
            .ToListAsync();
    }

    public async Task<IEnumerable<User>> FindAsync(System.Linq.Expressions.Expression<Func<User, bool>> predicate)
    {
        return await _context.Users
            .Include(u => u.Chats)
            .Where(predicate)
            .ToListAsync();
    }

    public async Task<User> AddAsync(User entity)
    {
        _context.Users.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(User entity)
    {
        _context.Users.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(User entity)
    {
        _context.Users.Remove(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<int> CountAsync(System.Linq.Expressions.Expression<Func<User, bool>>? predicate = null)
    {
        var query = _context.Users.AsQueryable();
        if (predicate != null)
        {
            query = query.Where(predicate);
        }
        return await query.CountAsync();
    }

    public async Task<User?> GetUserByNameAsync(string name)
    {
        return await _context.Users
            .Include(u => u.Chats)
            .FirstOrDefaultAsync(u => u.Name == name);
    }

    public async Task<User> CreateOrGetUserAsync(string name, string? email = null)
    {
        var existingUser = await GetUserByNameAsync(name);
        if (existingUser != null)
        {
            // Update last active time
            existingUser.LastActiveAt = DateTime.UtcNow;
            await UpdateAsync(existingUser);
            return existingUser;
        }

        var newUser = new User
        {
            Id = Guid.NewGuid(),
            Name = name,
            Email = email,
            CreatedAt = DateTime.UtcNow,
            LastActiveAt = DateTime.UtcNow
        };

        return await AddAsync(newUser);
    }

    public async Task UpdateLastActiveAsync(Guid userId)
    {
        var user = await GetByIdAsync(userId);
        if (user != null)
        {
            user.LastActiveAt = DateTime.UtcNow;
            await UpdateAsync(user);
        }
    }
}




