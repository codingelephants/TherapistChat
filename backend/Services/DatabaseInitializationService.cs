using TherapistChatAPI.Application.Services;
using TherapistChatAPI.Domain.Entities;
using TherapistChatAPI.Domain.Interfaces;
using TherapistChatAPI.Infrastructure.Data;

namespace TherapistChatAPI.Services;

public class DatabaseInitializationService
{
    private readonly ApplicationDbContext _context;
    private readonly IAdminRepository _adminRepository;

    public DatabaseInitializationService(ApplicationDbContext context, IAdminRepository adminRepository)
    {
        _context = context;
        _adminRepository = adminRepository;
    }

    public async Task InitializeAsync()
    {
        // Ensure database is created
        await _context.Database.EnsureCreatedAsync();

        // Create default admin user if none exists
        var adminExists = await _adminRepository.CountAsync() > 0;
        if (!adminExists)
        {
            var defaultAdmin = new Admin
            {
                Id = Guid.NewGuid(),
                Username = "admin",
                Email = "admin@therapistchat.com",
                PasswordHash = AdminService.HashPassword("admin123"), // Default password
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _adminRepository.AddAsync(defaultAdmin);
        }
    }
}




