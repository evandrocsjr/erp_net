using System.ComponentModel.DataAnnotations;
using erp_net.Domain.ValueObjects;

namespace erp_net.Domain.Client;

public class ClientEntity : BaseEntity
{
    public ClientEntity(string name, string email)
    {
        if (string.IsNullOrWhiteSpace(name))
           throw new ArgumentNullException(nameof(name), "Name is required");
        
        Name = name;
        Email = new Email(email);
    }

    [Required]
    [MaxLength(48)]
    public string Name { get; }
    
    [Required]
    public Email Email { get; }
}