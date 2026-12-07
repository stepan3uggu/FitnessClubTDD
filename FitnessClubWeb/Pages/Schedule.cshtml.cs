using FitnessClubWeb.Models;
using FitnessClubWeb.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FitnessClubWeb.Pages;

public class ScheduleModel : PageModel
{
    private readonly FitnessClubRepository _repo;

    public List<WorkoutType> WorkoutTypes { get; private set; } = new();
    public List<TrainingSession> Sessions { get; private set; } = new();
    public List<SessionReview> Reviews { get; private set; } = new();
    public int? SelectedWorkoutFilter { get; private set; }

    public ScheduleModel(FitnessClubRepository repo)
    {
        _repo = repo;
    }

    public void OnGet(int? workoutFilter)
    {
        SelectedWorkoutFilter = workoutFilter;
        WorkoutTypes = _repo.GetWorkoutTypes();
        Sessions = _repo.GetActiveSessions();
        Reviews = _repo.GetApprovedReviews();
    }
}