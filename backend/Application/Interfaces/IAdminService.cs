using TherapistChatAPI.Domain.Entities;

namespace TherapistChatAPI.Application.Interfaces;

public interface IAdminService
{
    Task<string> AuthenticateAsync(string username, string password);
    Task<Admin?> GetAdminByIdAsync(Guid adminId);
    Task<bool> ValidateTokenAsync(string token);
    Task<Guid> GetAdminIdFromTokenAsync(string token);
}




