namespace FitnessClubWeb.Models;

/// <summary>
/// Сущность «Тип занятия» (справочник направлений клуба).
/// </summary>
public class WorkoutType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DurationMinutes { get; set; } = 60;
    public string AgeCategory { get; set; } = "Взрослые (18+)";
}

/// <summary>
/// Сущность «Услуга» (базовая позиция прайс-листа).
/// Агрегирует один или несколько типов занятий (1 -> 1..*).
/// </summary>
public class ServiceTariff
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public int DurationDays { get; set; } = 30;
    public int VisitsIncluded { get; set; } = 8;

    public List<WorkoutType> IncludedWorkouts { get; set; } = new();
}