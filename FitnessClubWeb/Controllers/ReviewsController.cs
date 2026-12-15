using FitnessClubWeb.Models;
using FitnessClubWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessClubWeb.Controllers;

public class ReviewsController : Controller
{
    private readonly FitnessClubRepository _repo;

    public ReviewsController(FitnessClubRepository repo) => _repo = repo;

    [HttpGet]
    public IActionResult Index(string? workoutFilter)
    {
        var reviews = _repo.GetApprovedReviews();
        if (!string.IsNullOrWhiteSpace(workoutFilter))
            reviews = reviews.Where(r => r.WorkoutTitle == workoutFilter).ToList();

        var id = HttpContext.Session.GetInt32("UserId");
        var vm = new ReviewsViewModel
        {
            ApprovedReviews = reviews,
            Workouts = _repo.GetWorkoutTypes(),
            WorkoutFilter = workoutFilter,
            CurrentUser = id.HasValue ? _repo.GetUserById(id.Value) : null
        };
        return View(vm);
    }

    [HttpPost]
    public IActionResult Add(string workoutTitle, int rating, string comment)
    {
        var id = HttpContext.Session.GetInt32("UserId");
        if (id.HasValue)
        {
            _repo.AddReviewForModeration(id.Value, workoutTitle, rating, comment);
            TempData["Message"] = "Отзыв отправлен на модерацию администратору!";
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Delete(int reviewId)
    {
        _repo.DeleteReview(reviewId);
        TempData["Message"] = "Отзыв удален.";
        return RedirectToAction("Index");
    }
}