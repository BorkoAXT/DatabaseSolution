using TechService.Data;

namespace TechService;

public class Program
{
    public static void Main(string[] args)
    {
        
        var ctx = new TechServiceDbContext();
        
            Verify(ctx);
    }
    public static void Verify(TechServiceDbContext ctx)
    {
        Console.WriteLine($"{ctx.Customers.Count()}");
        Console.WriteLine($"{ctx.Devices.Count()}");
        Console.WriteLine($"{ctx.RepairOrders.Count()}");
        Console.WriteLine($"{ctx.RepairTasks.Count()}");

      //  Console.WriteLine($"{ctx.RepairOrders.Count(o => !o.Status)}");

        Console.WriteLine($"{ctx.RepairOrders.Count(o => o.Device.SerialNumber == "LT480-001")}");

        Console.WriteLine($"{ctx.Customers.Count(c => c.Phone == null)}");
        Console.WriteLine($"{ctx.Devices.Count(d => d.SerialNumber == null)}");

        Console.WriteLine($"{ctx.RepairTasks.Sum(a => a.Price):F2}");
        var ivan = ctx.Customers.FirstOrDefault(x => x.FullName == "Иван Петров");
        var maria = ctx.Customers.FirstOrDefault(x => x.FullName == "Мария Георгиева");
        var nikolay = ctx.Customers.FirstOrDefault(x => x.FullName == "Николай Димитров");
        if (ivan != null) ivan.Email = "ivan.petrov@gmail.com";
        if (maria != null) maria.Email = "maria.georgieva@example.com";
        if (nikolay != null) nikolay.Email = null;
        maria.Phone = "0888123456";
        nikolay.Phone = "0877654321";

        var task = ctx.RepairTasks.Where(x => x.Description == "Почистване на охлаждането").FirstOrDefault();
        task?.Description =
            "Почистване на охладителната система от натрупан прах, демонтаж и почистване на\nвентилатора, проверка на въздушния поток и измерване на температурите при\nпродължително натоварване.";
        ctx.SaveChanges();
        
    }
}