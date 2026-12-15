using FitnessClubWeb.Models;
using FitnessClubWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessClubWeb.Controllers;

public class ScheduleController : Controller
{
    private readonly FitnessClubRepository _repo;

    public ScheduleController(FitnessClubRepository repo) => _repo = repo;

    [HttpGet]
    public IActionResult Index(int? workoutId, bool myOnly = false)
    {
        var currentUser = GetCurrentUser();
        var sessions = _repo.GetActiveSessions();

        if (workoutId.HasValue)
            sessions = sessions.Where(s => s.WorkoutId == workoutId.Value).ToList();

        if (myOnly && currentUser is TrainerUser trainer)
            sessions = sessions.Where(s => s.TrainerId == trainer.Id).ToList();
        else
            myOnly = false;

        var vm = new ScheduleViewModel
        {
            Workouts = _repo.GetWorkoutTypes(),
            Sessions = sessions,
            AllTrainers = _repo.GetUsers().OfType<TrainerUser>().ToList(),
            CurrentUser = currentUser,
            SelectedWorkoutId = workoutId,
            OnlyMySessions = myOnly
        };
        return View(vm);
    }

    [HttpPost]
    public IActionResult AddSession(int workoutId, int trainerId, DateTime startTime)
    {
        var user = GetCurrentUser();
        if (user is not AdministratorUser)
        {
            TempData["Message"] = "Добавлять сеансы может только администратор клуба.";
            return RedirectToAction("Index");
        }

        try
        {
            _repo.AddSessionForWorkout(workoutId, trainerId, startTime);
            TempData["Message"] = "Новый сеанс добавлен в расписание (зал закреплен автоматически).";
        }
        catch (Exception ex)
        {
            TempData["Message"] = ex.Message;
        }
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Details(int sessionId)
    {
        var session = _repo.GetActiveSessions().FirstOrDefault(s => s.Id == sessionId);
        if (session == null)
            return RedirectToAction("Index");

        var vm = new SessionDetailsViewModel
        {
            Session = session,
            WorkoutReviews = _repo.GetApprovedReviews().Where(r => r.WorkoutTitle == session.Workout.Name).ToList(),
            CurrentUser = GetCurrentUser()
        };
        return View(vm);
    }

    [HttpPost]
    public IActionResult BookSeat(int sessionId, int seatNumber)
    {
        var user = GetCurrentUser();
        if (user == null)
        {
            TempData["Message"] = "Для бронирования места необходимо авторизоваться.";
            return RedirectToAction("Details", new { sessionId });
        }
        if (user.Role != UserRole.Client)
        {
            TempData["Message"] = "Бронировать места могут только клиенты клуба.";
            return RedirectToAction("Details", new { sessionId });
        }

        try
        {
            _repo.BookSeat(user.Id, sessionId, seatNumber);
            TempData["Message"] = $"Вы успешно записаны! За вами закреплено место №{seatNumber}.";
        }
        catch (Exception ex)
        {
            TempData["Message"] = ex.Message;
        }
        return RedirectToAction("Details", new { sessionId });
    }

    [HttpPost]
    public IActionResult CancelSeat(int sessionId, int seatNumber)
    {
        var user = GetCurrentUser();
        if (user != null)
        {
            try
            {
                _repo.CancelSeatBooking(sessionId, seatNumber, user);
                TempData["Message"] = $"Бронь места №{seatNumber} отменена.";
            }
            catch (Exception ex)
            {
                TempData["Message"] = ex.Message;
            }
        }
        return RedirectToAction("Details", new { sessionId });
    }

    [HttpPost]
    public IActionResult MarkAttendance(int sessionId, int seatNumber, bool isPresent)
    {
        try
        {
            _repo.MarkAttendance(sessionId, seatNumber, isPresent);
            TempData["Message"] = isPresent
                ? $"Место №{seatNumber}: присутствие отмечено, 1 занятие списано."
                : $"Место №{seatNumber}: проставлена неявка.";
        }
        catch (Exception ex)
        {
            TempData["Message"] = ex.Message;
        }
        return RedirectToAction("Details", new { sessionId });
    }

    [HttpPost]
    public IActionResult DeleteSession(int sessionId)
    {
        _repo.DeleteSession(sessionId);
        TempData["Message"] = "Сеанс удален из расписания.";
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult AddReviewHere(int sessionId, string workoutTitle, int rating, string comment)
    {
        var user = GetCurrentUser();
        if (user != null)
        {
            _repo.AddReviewForModeration(user.Id, workoutTitle, rating, comment);
            TempData["Message"] = "Спасибо! Ваш отзыв отправлен на проверку администратору и появится после модерации.";
        }
        return RedirectToAction("Details", new { sessionId });
    }

    private UserAccount? GetCurrentUser()
    {
        var id = HttpContext.Session.GetInt32("UserId");
        return id.HasValue ? _repo.GetUserById(id.Value) : null;
    }
}