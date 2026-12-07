using FitnessClubWeb.Models;
using FitnessClubWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FitnessClubWeb.Pages;

public class SessionDetailsModel : PageModel
{
    private readonly FitnessClubRepository _repo;

    public WorkoutType? SelectedWorkout { get; private set; }
    public List<TrainingSession> MatchingSessions { get; private set; } = new();
    public List<SessionReview> WorkoutReviews { get; private set; } = new();
    public List<TrainerUser> AllTrainers { get; private set; } = new();
    public UserAccount? CurrentUser { get; private set; }

    [TempData]
    public string? Message { get; set; }

    public SessionDetailsModel(FitnessClubRepository repo)
    {
        _repo = repo;
    }

    public IActionResult OnGet(int workoutId)
    {
        SelectedWorkout = _repo.GetWorkoutTypes().FirstOrDefault(w => w.Id == workoutId);
        if (SelectedWorkout == null)
            return RedirectToPage("/Schedule");

        MatchingSessions = _repo.GetActiveSessions().Where(s => s.WorkoutId == workoutId).ToList();
        WorkoutReviews = _repo.GetApprovedReviews().Where(r => r.WorkoutTitle == SelectedWorkout.Name).ToList();
        AllTrainers = _repo.GetUsers().OfType<TrainerUser>().ToList();
        LoadUser();
        return Page();
    }

    public IActionResult OnPostBookSeat(int workoutId, int sessionId, int seatNumber)
    {
        LoadUser();
        if (CurrentUser == null)
        {
            Message = "Для бронирования места необходимо авторизоваться.";
            return RedirectToPage(new { workoutId });
        }

        if (CurrentUser.Role != UserRole.Client)
        {
            Message = "Бронировать места могут только клиенты клуба.";
            return RedirectToPage(new { workoutId });
        }

        try
        {
            _repo.BookSeat(CurrentUser.Id, sessionId, seatNumber);
            Message = $"Вы успешно записаны! За вами закреплено место №{seatNumber}.";
        }
        catch (Exception ex)
        {
            Message = ex.Message;
        }

        return RedirectToPage(new { workoutId });
    }

    public IActionResult OnPostCancelSeat(int workoutId, int sessionId, int seatNumber)
    {
        LoadUser();
        if (CurrentUser != null)
        {
            try
            {
                _repo.CancelSeatBooking(sessionId, seatNumber, CurrentUser);
                Message = $"Бронь места №{seatNumber} отменена.";
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }
        return RedirectToPage(new { workoutId });
    }

    public IActionResult OnPostMarkAttendance(int workoutId, int sessionId, int seatNumber, bool isPresent)
    {
        try
        {
            _repo.MarkAttendance(sessionId, seatNumber, isPresent);
            Message = isPresent
                ? $"Место №{seatNumber}: присутствие отмечено, 1 занятие списано."
                : $"Место №{seatNumber}: проставлена неявка.";
        }
        catch (Exception ex)
        {
            Message = ex.Message;
        }

        return RedirectToPage(new { workoutId });
    }

    public IActionResult OnPostAddSessionHere(int workoutId, int trainerId, DateTime startTime)
    {
        try
        {
            _repo.AddSessionForWorkout(workoutId, trainerId, startTime);
            Message = "Новый сеанс добавлен в расписание (зал закреплен автоматически).";
        }
        catch (Exception ex)
        {
            Message = ex.Message;
        }

        return RedirectToPage(new { workoutId });
    }

    public IActionResult OnPostDeleteSession(int workoutId, int sessionId)
    {
        _repo.DeleteSession(sessionId);
        Message = "Сеанс удален из расписания.";
        return RedirectToPage(new { workoutId });
    }

    public IActionResult OnPostAddReviewHere(int workoutId, string workoutTitle, int rating, string comment)
    {
        LoadUser();
        if (CurrentUser != null)
        {
            _repo.AddReviewForModeration(CurrentUser.Id, workoutTitle, rating, comment);
            Message = "Спасибо! Ваш отзыв отправлен на проверку администратору и появится после модерации.";
        }
        return RedirectToPage(new { workoutId });
    }

    private void LoadUser()
    {
        var id = HttpContext.Session.GetInt32("UserId");
        if (id.HasValue)
            CurrentUser = _repo.GetUserById(id.Value);
    }
}