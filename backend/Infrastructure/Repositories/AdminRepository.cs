using Microsoft.EntityFrameworkCore;
using TherapistChatAPI.Domain.Entities;
using TherapistChatAPI.Domain.Interfaces;
using TherapistChatAPI.Infrastructure.Data;

namespace TherapistChatAPI.Infrastructure.Repositories;

public class AdminRepository : IAdminRepository
{
    private readonly ApplicationDbContext _context;

    public AdminRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Admin?> GetByIdAsync(Guid id)
    {
        return await _context.Admins.FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<IEnumerable<Admin>> GetAllAsync()
    {
        return await _context.Admins.ToListAsync();
    }

    public async Task<IEnumerable<Admin>> FindAsync(System.Linq.Expressions.Expression<Func<Admin, bool>> predicate)
    {
        return await _context.Admins.Where(predicate).ToListAsync();
    }

    public async Task<Admin> AddAsync(Admin entity)
    {
        _context.Admins.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(Admin entity)
    {
        _context.Admins.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Admin entity)
    {
        _context.Admins.Remove(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<int> CountAsync(System.Linq.Expressions.Expression<Func<Admin, bool>>? predicate = null)
    {
        var query = _context.Admins.AsQueryable();
        if (predicate != null)
        {
            query = query.Where(predicate);
        }
        return await query.CountAsync();
    }

    public async Task<Admin?> GetAdminByUsernameAsync(string username)
    {
        return await _context.Admins.FirstOrDefaultAsync(a => a.Username == username);
    }

    public async Task<Admin?> GetAdminByEmailAsync(string email)
    {
        return await _context.Admins.FirstOrDefaultAsync(a => a.Email == email);
    }

    public async Task UpdateLastLoginAsync(Guid adminId)
    {
        var admin = await GetByIdAsync(adminId);
        if (admin != null)
        {
            admin.LastLoginAt = DateTime.UtcNow;
            await UpdateAsync(admin);
        }
    }
}




