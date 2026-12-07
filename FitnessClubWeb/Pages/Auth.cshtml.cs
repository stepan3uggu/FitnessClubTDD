using FitnessClubWeb.Models;
using FitnessClubWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FitnessClubWeb.Pages;

public class AuthModel : PageModel
{
    private readonly FitnessClubRepository _repo;

    [TempData]
    public string? Message { get; set; }

    public AuthModel(FitnessClubRepository repo)
    {
        _repo = repo;
    }

    public void OnGet() { }

    public IActionResult OnPostLogin(string login, string password)
    {
        var user = _repo.Authenticate(login, password);
        if (user == null)
        {
            Message = "Неверный логин или пароль. Проверьте данные или зарегистрируйтесь.";
            return RedirectToPage();
        }

        HttpContext.Session.SetInt32("UserId", user.Id);
        HttpContext.Session.SetString("UserName", user.FullName);
        HttpContext.Session.SetString("UserRoleName", user.RoleDisplayName);
        return RedirectToPage("/Cabinet");
    }

    public IActionResult OnPostLogout()
    {
        HttpContext.Session.Clear();
        return RedirectToPage("/Index");
    }
}