using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechService.Entities;

public class RepairOrder
{
    [Key]
    public int Id { get; set; }
    [ForeignKey(nameof(DeviceId))]
    
    public int DeviceId { get; set; }
    
    [MaxLength(300)]
    public string ReportedProblem { get; set; }
    
    public DateTime CreatedOn { get; set; } = DateTime.Now;
    
    public bool IsCompleted { get; set; } 
    
    public Device? Device { get; set; }
    
    public ICollection<RepairTask> RepairTasks { get; set; }
}