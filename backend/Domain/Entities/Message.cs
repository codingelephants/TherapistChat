using System.ComponentModel.DataAnnotations;

namespace TherapistChatAPI.Domain.Entities;

public class Message
{
    public Guid Id { get; set; }
    
    [Required]
    public Guid ChatId { get; set; }
    
    [Required]
    [MaxLength(20)]
    public string Role { get; set; } = string.Empty; // "user", "assistant", "system"
    
    [Required]
    public string Content { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Optional metadata
    [MaxLength(50)]
    public string? Model { get; set; }
    
    public double? Temperature { get; set; }
    
    // Navigation properties
    public virtual Chat Chat { get; set; } = null!;
}




