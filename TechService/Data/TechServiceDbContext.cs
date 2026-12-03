using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TechService.Entities;

namespace TechService.Data;

public class TechServiceDbContext : DbContext
{
    public TechServiceDbContext(){}

    public TechServiceDbContext(DbContextOptions<TechServiceDbContext> dbContextOptions)
    {
        
    }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Device> Devices { get; set; }
    public DbSet<RepairOrder> RepairOrders { get; set; }
    public DbSet<RepairTask> RepairTasks { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var config = new ConfigurationBuilder().AddJsonFile("appsettings.json").SetBasePath(Environment.CurrentDirectory).Build();
            var connectionString = config.GetConnectionString("DefaultConnection");
            optionsBuilder.UseSqlServer(connectionString);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>().HasMany(x => x.Devices).WithOne(x => x.Customer);
        modelBuilder.Entity<Device>().HasMany(x => x.RepairOrders).WithOne(x => x.Device);
        modelBuilder.Entity<RepairOrder>().HasMany(x => x.RepairTasks).WithOne(x => x.RepairOrder);
        base.OnModelCreating(modelBuilder);
    }
}