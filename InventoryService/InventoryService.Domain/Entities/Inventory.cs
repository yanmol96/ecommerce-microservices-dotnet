namespace InventoryService.Domain.Entities;

public class Inventory
{
    public int Id { get; set; }
    public string ProductName { get; set; }
    public int Stock { get; set; }
}