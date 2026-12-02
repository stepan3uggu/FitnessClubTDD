using FitnessClubWeb.Models;
using FitnessClubWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FitnessClubWeb.Pages;

public class IndexModel : PageModel
{
    public FitnessClubRepository Repo { get; }

    public UserAccount? CurrentUser { get; private set; }

    [TempData]
    public string? Message { get; set; }

    [TempData]
    public bool IsError { get; set; }

    public IndexModel(FitnessClubRepository repo)
    {
        Repo = repo;
    }

    public void OnGet()
    {
        LoadCurrentUser();
    }

    public IActionResult OnPostLogin(string login, string password)
    {
        var user = Repo.Authenticate(login, password);
        if (user == null)
        {
            Message = "Неверный логин или пароль.";
            IsError = true;
            return RedirectToPage();
        }

        SaveUserToSession(user);
        Message = $"Добро пожаловать, {user.FullName} ({user.RoleDisplayName})!";
        IsError = false;
        return RedirectToPage("/Cabinet");
    }

    public IActionResult OnPostRegister(string fullName, string login, string password, string phone, string email, DateTime birthDate)
    {
        try
        {
            var newClient = Repo.RegisterClient(fullName, login, password, phone, email, birthDate);
            SaveUserToSession(newClient);
            Message = $"Регистрация завершена! Вы вошли как клиент {newClient.FullName}.";
            IsError = false;
            return RedirectToPage("/Cabinet");
        }
        catch (Exception ex)
        {
            Message = ex.Message;
            IsError = true;
            return RedirectToPage();
        }
    }

    public IActionResult OnPostBookSeat(int sessionId, int seatNumber)
    {
        LoadCurrentUser();
        if (CurrentUser == null)
        {
            Message = "Для бронирования места необходимо авторизоваться или зарегистрироваться.";
            IsError = true;
            return RedirectToPage();
        }

        if (CurrentUser.Role != UserRole.Client)
        {
            Message = "Записываться на места в зале могут только пользователи с ролью «Клиент».";
            IsError = true;
            return RedirectToPage();
        }

        try
        {
            Repo.BookSeat(CurrentUser.Id, sessionId, seatNumber);
            Message = $"Вы успешно записаны! Забронировано место №{seatNumber}.";
            IsError = false;
        }
        catch (Exception ex)
        {
            Message = ex.Message;
            IsError = true;
        }

        return RedirectToPage();
    }

    public IActionResult OnPostLogout()
    {
        HttpContext.Session.Clear();
        return RedirectToPage("/Index");
    }

    private void SaveUserToSession(UserAccount user)
    {
        HttpContext.Session.SetInt32("UserId", user.Id);
        HttpContext.Session.SetString("UserName", user.FullName);
        HttpContext.Session.SetString("UserRoleName", user.RoleDisplayName);
    }

    private void LoadCurrentUser()
    {
        var id = HttpContext.Session.GetInt32("UserId");
        if (id.HasValue)
        {
            CurrentUser = Repo.Users.FirstOrDefault(u => u.Id == id.Value);
        }
    }
}