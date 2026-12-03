using TechService.Data;
using TechService.Entities;

public static class Reports
{
    public static void PrintCustomersWithDevices(TechServiceDbContext ctx)
    {
        var customers = ctx.Customers
            .Select(c => new
            {
                Name = c.FullName,
                Devices = c.Devices.Select(d => new { d.Brand, d.Model, d.SerialNumber })
            })
            .ToList();

        foreach (var c in customers)
        {
            Console.WriteLine(c.Name);
            foreach (var d in c.Devices)
                Console.WriteLine($"{d.Brand} {d.Model}");
        }
    }
    
    public static void PrintUnfinishedOrders(TechServiceDbContext ctx)
    {
        var orders = ctx.RepairOrders
            .Where(o => o.Status == Status.Completed)
            .Select(o => new
            {
                Customer = o.Device.Customer.FullName,
                o.Device.Brand,
                o.Device.Model,
                Problem = o.ReportedProblem,
                Date = o.CreatedOn
            })
            .ToList();

        foreach (var o in orders)
            Console.WriteLine($"{o.Customer} | {o.Brand} {o.Model} | {o.Problem} | {o.Date:dd.MM.yyyy}");
    }
    
    public static void PrintOrdersWithActivities(TechServiceDbContext ctx)
    {
        var orders = ctx.RepairOrders
            .Select(o => new
            {
                o.Id,
                Device = o.Device.Brand + " " + o.Device.Model,
                RepairTask = o.RepairTasks.Select(a => new { a.Description, a.Price }),
                Total = o.RepairTasks.Sum(a => a.Price)
            })
            .ToList();

        foreach (var o in orders)
        {
            Console.WriteLine($"{o.Id} {o.Device}");
            foreach (var a in o.RepairTask)
                Console.WriteLine($"{a.Description}: {a.Price:F2}");
            Console.WriteLine($"Total: {o.Total:F2}");
        }
    }
    
    public static void PrintDeviceHistory(TechServiceDbContext ctx)
    {
        var history = ctx.RepairOrders
            .Where(o => o.Device.SerialNumber == "LT480-001"
                     && o.Device.Brand == "Lenovo"
                     && o.Device.Model == "ThinkPad T480")
            .OrderBy(o => o.CreatedOn)
            .Select(o => new
            {
                o.CreatedOn,
                o.ReportedProblem,
                IsCompleted = o.Status,
                Total = o.RepairTasks.Sum(a => a.Price)
            })
            .ToList();

        foreach (var h in history)
            Console.WriteLine($"{h.CreatedOn:dd.MM.yyyy} | {h.ReportedProblem}");
    }
}