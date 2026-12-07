using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessClubWeb.Models;

public class TrainingSession
{
    public int Id { get; set; }

    public int WorkoutId { get; set; }
    public WorkoutType Workout { get; set; } = null!;

    public int TrainerId { get; set; }
    public string TrainerName { get; set; } = string.Empty;

    public int HallId { get; set; }
    public Hall Hall { get; set; } = null!;

    public DateTime StartTime { get; set; }

    public List<VisitRecord> Bookings { get; set; } = new();

    [NotMapped]
    public DateTime EndTime => StartTime.AddMinutes(Workout?.DurationMinutes ?? 60);

    [NotMapped]
    public int FreeSpots => (Hall?.Capacity ?? 0) - Bookings.Count;
}