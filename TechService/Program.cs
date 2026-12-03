using TechService.Data;

namespace TechService;

public class Program
{
    public static void Main(string[] args)
    {
        
        var ctx = new TechServiceDbContext();
            Seeding.Seed(ctx);
            Verify(ctx);
    }
    public static void Verify(TechServiceDbContext ctx)
    {
        Console.WriteLine($"{ctx.Customers.Count()}");
        Console.WriteLine($"{ctx.Devices.Count()}");
        Console.WriteLine($"{ctx.RepairOrders.Count()}");
        Console.WriteLine($"{ctx.RepairTasks.Count()}");

        Console.WriteLine($"{ctx.RepairOrders.Count(o => !o.IsCompleted)}");

        Console.WriteLine($"{ctx.RepairOrders.Count(o => o.Device.SerialNumber == "LT480-001")}");

        Console.WriteLine($"{ctx.Customers.Count(c => c.Phone == null)}");
        Console.WriteLine($"{ctx.Devices.Count(d => d.SerialNumber == null)}");

        Console.WriteLine($"{ctx.RepairTasks.Sum(a => a.Price):F2}");
    }
}