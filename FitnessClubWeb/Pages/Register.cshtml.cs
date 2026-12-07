using FitnessClubWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FitnessClubWeb.Pages;

public class RegisterModel : PageModel
{
    private readonly FitnessClubRepository _repo;

    [TempData]
    public string? Message { get; set; }

    public RegisterModel(FitnessClubRepository repo)
    {
        _repo = repo;
    }

    public void OnGet() { }

    public IActionResult OnPost(string fullName, string login, string password, string phone, string email, DateTime birthDate)
    {
        try
        {
            // Записываем нового клиента в таблицу Users базы данных SQLite
            var newClient = _repo.RegisterClient(fullName, login, password, phone, email, birthDate);

            // Сразу авторизуем пользователя по созданной записи из БД
            HttpContext.Session.SetInt32("UserId", newClient.Id);
            HttpContext.Session.SetString("UserName", newClient.FullName);
            HttpContext.Session.SetString("UserRoleName", newClient.RoleDisplayName);

            return RedirectToPage("/Cabinet");
        }
        catch (Exception ex)
        {
            Message = ex.Message;
            return RedirectToPage();
        }
    }
}