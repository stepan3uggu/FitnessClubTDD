using FitnessClubWeb.Models;
using FitnessClubWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FitnessClubWeb.Pages;

public class ReviewsModel : PageModel
{
    private readonly FitnessClubRepository _repo;
    public List<SessionReview> Reviews { get; private set; } = new();
    public List<WorkoutType> WorkoutTypes { get; private set; } = new();
    public UserAccount? CurrentUser { get; private set; }

    [TempData]
    public string? Message { get; set; }

    public ReviewsModel(FitnessClubRepository repo)
    {
        _repo = repo;
    }

    public void OnGet(string? workoutFilter)
    {
        WorkoutTypes = _repo.GetWorkoutTypes();
        var allApproved = _repo.GetApprovedReviews();
        Reviews = string.IsNullOrWhiteSpace(workoutFilter)
            ? allApproved
            : allApproved.Where(r => r.WorkoutTitle == workoutFilter).ToList();

        var id = HttpContext.Session.GetInt32("UserId");
        if (id.HasValue) CurrentUser = _repo.GetUserById(id.Value);
    }

    public IActionResult OnPostDeleteReview(int reviewId)
    {
        _repo.DeleteReview(reviewId);
        Message = "Отзыв удален.";
        return RedirectToPage();
    }
}