using Microsoft.EntityFrameworkCore;
using InventoryService.Domain.Entities;

namespace InventoryService.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public DbSet<Inventory> Inventories { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }
}