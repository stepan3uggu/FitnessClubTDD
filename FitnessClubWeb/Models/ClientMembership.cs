using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessClubWeb.Models;

public class ClientMembership
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public string ClientFullName { get; set; } = string.Empty;

    public int ServiceId { get; set; }
    public ServiceTariff Service { get; set; } = null!;

    public DateTime PurchaseDate { get; set; } = DateTime.Today;
    public DateTime ExpirationDate { get; set; } = DateTime.Today.AddDays(30);
    public int TotalVisits { get; set; }
    public int RemainingVisits { get; set; }
    public bool IsFrozen { get; set; }

    public bool IsBlocked { get; set; }
    public string? BlockReason { get; set; }

    [NotMapped]
    public int UsedVisits => TotalVisits - RemainingVisits;

    [NotMapped]
    public bool IsExpired => DateTime.Today > ExpirationDate.Date;

    [NotMapped]
    public string StateName =>
        IsBlocked ? $"Заблокирован ({BlockReason ?? "нарушение правил"})" :
        IsFrozen ? "Заморожен" :
        IsExpired ? "Просрочен" :
        RemainingVisits <= 0 ? "Исчерпан" : "Активен";

    public void Extend(int months, int extraVisits)
    {
        if (IsBlocked)
            throw new InvalidOperationException("Нельзя продлить заблокированный абонемент. Сначала снимите блокировку.");

        if (months > 0)
        {
            var baseDate = ExpirationDate > DateTime.Today ? ExpirationDate : DateTime.Today;
            ExpirationDate = baseDate.AddMonths(months);
        }

        if (extraVisits > 0)
        {
            TotalVisits += extraVisits;
            RemainingVisits += extraVisits;
        }
    }

    public void DeductVisit()
    {
        if (IsBlocked)
            throw new InvalidOperationException("Абонемент досрочно заблокирован администратором.");
        if (IsFrozen)
            throw new InvalidOperationException("Невозможно списать занятие: абонемент заморожен.");
        if (IsExpired)
            throw new InvalidOperationException("Невозможно списать занятие: срок действия абонемента истек.");
        if (RemainingVisits <= 0)
            throw new InvalidOperationException("Невозможно списать занятие: остаток занятий равен 0.");

        RemainingVisits--;
    }
}