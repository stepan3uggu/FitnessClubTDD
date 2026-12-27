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
    public bool IsFrozen { get; private set; }
    public DateTime? FrozenSince { get; private set; }

    public bool IsBlocked { get; set; }
    public string? BlockReason { get; set; }

    [NotMapped]
    public int UsedVisits => TotalVisits - RemainingVisits;

    // На время заморозки срок и продление считаем от даты начала паузы.
    private DateTime ReferenceDate => FrozenSince?.Date ?? DateTime.Today;

    [NotMapped]
    public bool IsExpired => ReferenceDate > ExpirationDate.Date;

    [NotMapped]
    public string StateName =>
        IsBlocked ? $"Заблокирован ({BlockReason ?? "нарушение правил"})" :
        IsFrozen ? "Заморожен" :
        IsExpired ? "Просрочен" :
        RemainingVisits <= 0 ? "Исчерпан" : "Активен";

    public void ToggleFreeze()
    {
        if (IsBlocked)
            throw new InvalidOperationException("Нельзя изменить заморозку заблокированного абонемента.");

        var today = DateTime.Today;
        if (IsFrozen)
        {
            var pausedDays = (today - ReferenceDate).Days;
            ExpirationDate = ExpirationDate.AddDays(Math.Max(0, pausedDays));
            FrozenSince = null;
            IsFrozen = false;
        }
        else
        {
            if (IsExpired)
                throw new InvalidOperationException("Нельзя заморозить просроченный абонемент.");

            FrozenSince = today;
            IsFrozen = true;
        }
    }

    public void Extend(int months, int extraVisits)
    {
        if (IsBlocked)
            throw new InvalidOperationException("Нельзя продлить заблокированный абонемент. Сначала снимите блокировку.");

        if (months > 0)
        {
            var baseDate = ExpirationDate > ReferenceDate ? ExpirationDate : ReferenceDate;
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