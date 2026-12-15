using FitnessClubWeb.Models;
using FitnessClubWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessClubWeb.Controllers;

public class HomeController : Controller
{
    private readonly FitnessClubRepository _repo;

    public HomeController(FitnessClubRepository repo) => _repo = repo;

    public IActionResult Index()
    {
        var vm = new HomeViewModel
        {
            Workouts = _repo.GetWorkoutTypes(),
            Tariffs = _repo.GetServices().Where(s => !s.Name.StartsWith("Уникальный")).Take(3).ToList(),
            Reviews = _repo.GetApprovedReviews().Take(3).ToList(),
            IsAuthenticated = HttpContext.Session.GetInt32("UserId").HasValue
        };
        return View(vm);
    }
}