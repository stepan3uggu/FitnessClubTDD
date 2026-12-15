using FitnessClubWeb.Services;
using Microsoft.AspNetCore.Mvc;

namespace FitnessClubWeb.Controllers;

public class AccountController : Controller
{
    private readonly FitnessClubRepository _repo;

    public AccountController(FitnessClubRepository repo) => _repo = repo;

    private bool IsAuthenticated => HttpContext.Session.GetInt32("UserId").HasValue;

    [HttpGet]
    public IActionResult Auth()
    {
        if (IsAuthenticated)
            return RedirectToAction("Index", "Cabinet");

        return View();
    }

    [HttpPost]
    public IActionResult Auth(string login, string password)
    {
        if (IsAuthenticated)
            return RedirectToAction("Index", "Cabinet");

        var user = _repo.Authenticate(login ?? "", password ?? "");
        if (user == null)
        {
            ViewBag.Error = "Неверный логин или пароль.";
            return View();
        }

        HttpContext.Session.SetInt32("UserId", user.Id);
        HttpContext.Session.SetString("UserName", user.FullName);
        HttpContext.Session.SetString("UserRole", user.RoleDisplayName);
        return RedirectToAction("Index", "Cabinet");
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (IsAuthenticated)
            return RedirectToAction("Index", "Cabinet");

        return View();
    }

    [HttpPost]
    public IActionResult Register(string fullName, string login, string password, string phone, string email, DateTime birthDate)
    {
        if (IsAuthenticated)
            return RedirectToAction("Index", "Cabinet");

        try
        {
            var client = _repo.RegisterClient(fullName, login, password, phone, email, birthDate);
            HttpContext.Session.SetInt32("UserId", client.Id);
            HttpContext.Session.SetString("UserName", client.FullName);
            HttpContext.Session.SetString("UserRole", client.RoleDisplayName);
            return RedirectToAction("Index", "Cabinet");
        }
        catch (Exception ex)
        {
            ViewBag.Error = ex.Message;
            return View();
        }
    }

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }
}