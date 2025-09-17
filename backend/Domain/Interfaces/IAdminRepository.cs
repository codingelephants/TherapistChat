using TherapistChatAPI.Domain.Entities;

namespace TherapistChatAPI.Domain.Interfaces;

public interface IAdminRepository : IRepository<Admin>
{
    Task<Admin?> GetAdminByUsernameAsync(string username);
    Task<Admin?> GetAdminByEmailAsync(string email);
    Task UpdateLastLoginAsync(Guid adminId);
}




