using FitnessClubWeb.Services;

namespace FitnessClubWeb.Models;

public class HomeViewModel
{
    public List<WorkoutType> Workouts { get; set; } = new();
    public List<ServiceTariff> Tariffs { get; set; } = new();
    public List<SessionReview> Reviews { get; set; } = new();
    public bool IsAuthenticated { get; set; }
}

public class ScheduleViewModel
{
    public List<WorkoutType> Workouts { get; set; } = new();
    public List<TrainingSession> Sessions { get; set; } = new();
    public List<TrainerUser> AllTrainers { get; set; } = new();
    public UserAccount? CurrentUser { get; set; }
    public int? SelectedWorkoutId { get; set; }
    public bool OnlyMySessions { get; set; }
}

public class SessionDetailsViewModel
{
    public TrainingSession Session { get; set; } = null!;
    public List<SessionReview> WorkoutReviews { get; set; } = new();
    public UserAccount? CurrentUser { get; set; }
}

public class TariffsViewModel
{
    public List<ServiceTariff> StandardServices { get; set; } = new();
    public List<WorkoutType> AllWorkouts { get; set; } = new();
    public string StandardServicesJson { get; set; } = "[]";
    public UserAccount? CurrentUser { get; set; }
}

public class CabinetViewModel
{
    public UserAccount CurrentUser { get; set; } = null!;
    public FitnessClubRepository Repo { get; set; } = null!;
}

public class ReviewsViewModel
{
    public List<SessionReview> ApprovedReviews { get; set; } = new();
    public List<WorkoutType> Workouts { get; set; } = new();
    public string? WorkoutFilter { get; set; }
    public UserAccount? CurrentUser { get; set; }
}