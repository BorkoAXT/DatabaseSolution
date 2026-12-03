using System.ComponentModel.DataAnnotations;

namespace TechService.Entities;

public class Customer
{
    [Key]
    public int Id { get; set; }
    [MaxLength(100)]
    public string Name { get; set; }
    [MaxLength(20)]
    public string? Phone { get; set; }
    
    public ICollection<Device> Devices { get; set; }
}