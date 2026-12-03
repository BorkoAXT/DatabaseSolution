using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechService.Entities;

public class RepairTask
{
    [Key]
    public int Id { get; set; }
    [ForeignKey(nameof(RepairOrderId))]
    public int RepairOrderId { get; set; }
    [MaxLength(100)]
    public string Description { get; set; }
    
    public decimal Price { get; set; }
    
    public RepairOrder? RepairOrder { get; set; }
}