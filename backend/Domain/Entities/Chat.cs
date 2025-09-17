using System.ComponentModel.DataAnnotations;

namespace TherapistChatAPI.Domain.Entities;

public class Chat
{
    public Guid Id { get; set; }
    
    [Required]
    public Guid UserId { get; set; }
    
    [MaxLength(200)]
    public string? Title { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual ICollection<Message> Messages { get; set; } = new List<Message>();
}




