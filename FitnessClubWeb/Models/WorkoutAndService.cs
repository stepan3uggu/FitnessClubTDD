namespace FitnessClubWeb.Models;

public class WorkoutType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImagePath { get; set; } = "/images/workout-yoga.jpg";
    public int DurationMinutes { get; set; } = 60;
    public string AgeCategory { get; set; } = "Взрослые (18+)";
    public int DefaultHallId { get; set; }

    public List<ServiceTariff> Services { get; set; } = new();
}

public class ServiceTariff
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public int DurationDays { get; set; } = 30;
    public int VisitsIncluded { get; set; } = 8;

    public List<WorkoutType> IncludedWorkouts { get; set; } = new();
}