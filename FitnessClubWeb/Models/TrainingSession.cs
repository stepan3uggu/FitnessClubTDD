namespace FitnessClubWeb.Models;

/// <summary>
/// Сущность «Сеанс расписания» с картой мест зала (номер места -> запись клиента).
/// </summary>
public class TrainingSession
{
    public int Id { get; set; }
    public WorkoutType Workout { get; set; } = null!;
    public int TrainerId { get; set; }
    public string TrainerName { get; set; } = string.Empty;
    public Hall Hall { get; set; } = null!;
    public DateTime StartTime { get; set; }
    public DateTime EndTime => StartTime.AddMinutes(Workout.DurationMinutes);

    // Номер места в зале (от 1 до Hall.Capacity) -> Запись о посещении
    public Dictionary<int, VisitRecord> SeatBookings { get; set; } = new();

    public int FreeSpots => Hall.Capacity - SeatBookings.Count;
}