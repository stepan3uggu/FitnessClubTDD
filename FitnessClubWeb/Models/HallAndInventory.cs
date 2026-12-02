namespace FitnessClubWeb.Models;

/// <summary>
/// Сущность «Инвентарь», закрепленная за конкретным залом.
/// </summary>
public class InventoryItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
}

/// <summary>
/// Сущность «Зал» со схемой мест (ряды x места в ряду) и закрепленным инвентарем.
/// </summary>
public class Hall
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Rows { get; set; }
    public int SeatsPerRow { get; set; }
    public int Capacity => Rows * SeatsPerRow;

    // Композиция: инвентарь принадлежит конкретному залу
    public List<InventoryItem> Inventory { get; set; } = new();
}