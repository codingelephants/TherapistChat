using System.ComponentModel.DataAnnotations;

namespace TherapistChatAPI.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [MaxLength(200)]
    public string? Email { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastActiveAt { get; set; }
    
    // Navigation properties
    public virtual ICollection<Chat> Chats { get; set; } = new List<Chat>();
}

