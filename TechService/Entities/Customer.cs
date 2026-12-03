using System.ComponentModel.DataAnnotations;

namespace TechService.Entities;

public class Customer
{
    [Key]
    public int Id { get; set; }
    [MaxLength(100)]
    public string FullName { get; set; }
    [MaxLength(20)]
    public string Phone { get; set; }
    
    [MaxLength(100)]
    public string? Email { get; set; }
    
    public ICollection<Device> Devices { get; set; }
}