using FitnessClubWeb.Models;
using FitnessClubWeb.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FitnessClubWeb.Pages;

public class IndexModel : PageModel
{
    private readonly FitnessClubRepository _repo;
    public List<ServiceTariff> StandardServices { get; private set; } = new();
    public UserAccount? CurrentUser { get; private set; }
    public int ActiveSessionsCount { get; private set; }

    public IndexModel(FitnessClubRepository repo)
    {
        _repo = repo;
    }

    public void OnGet()
    {
        StandardServices = _repo.GetServices().Where(s => !s.Name.StartsWith("”никальный")).ToList();
        ActiveSessionsCount = _repo.GetActiveSessions().Count;
        var id = HttpContext.Session.GetInt32("UserId");
        if (id.HasValue) CurrentUser = _repo.GetUserById(id.Value);
    }
}