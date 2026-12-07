using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessClubWeb.Models;

public class InventoryItem
{
    public int Id { get; set; }
    public int HallId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
}

public class Hall
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImagePath { get; set; } = "/images/hall-group.jpg";
    public int Rows { get; set; }
    public int SeatsPerRow { get; set; }

    [NotMapped]
    public int Capacity => Rows * SeatsPerRow;

    public List<InventoryItem> Inventory { get; set; } = new();
}