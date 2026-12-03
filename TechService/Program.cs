using TechService.Data;
using TechService.Entities;

public class Program
{
    public static void Main(string[] args)
    {
        var ctx = new TechServiceDbContext();
        Seeding.Seed(ctx);
        
    }

    public static void GetAllClientsAndDevices(TechServiceDbContext ctx)
    {
        foreach (var client in ctx.Customers)
        {
            Console.WriteLine($"{client.Name} {string.Join(", ", client.Devices)}");
        }
    }

    public static void GetUnfinishedOrders(TechServiceDbContext ctx)
    {
        var orders = ctx.RepairOrders.Where(x => x.IsCompleted);
    }
}