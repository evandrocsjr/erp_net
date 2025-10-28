using System.ComponentModel.DataAnnotations;

namespace erp_net.Domain;

public class BaseEntity
{
    [Key]
    public long Id { get; }
    
    public DateTimeOffset CreatedAt { get; } = DateTimeOffset.UtcNow;
    
    public DateTimeOffset UpdatedAt { get; } = DateTimeOffset.UtcNow;
}