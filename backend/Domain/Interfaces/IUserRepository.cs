using TherapistChatAPI.Domain.Entities;

namespace TherapistChatAPI.Domain.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetUserByNameAsync(string name);
    Task<User> CreateOrGetUserAsync(string name, string? email = null);
    Task UpdateLastActiveAsync(Guid userId);
}




