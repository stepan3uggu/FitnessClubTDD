namespace FitnessClubWeb.Models;

/// <summary>
/// Сущность «Абонемент» — конкретный договор клиента, оформленный ровно на одну Услугу.
/// </summary>
public class ClientMembership
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public string ClientFullName { get; set; } = string.Empty;

    // Связь «1» со стороны Услуги: один абонемент привязан к одной конкретной услуге прайс-листа
    public ServiceTariff Service { get; set; } = null!;

    public DateTime PurchaseDate { get; set; } = DateTime.Today;
    public DateTime ExpirationDate { get; set; } = DateTime.Today.AddDays(30);
    public int RemainingVisits { get; set; }
    public int UsedVisits { get; set; }
    public bool IsFrozen { get; set; }

    public bool IsExpired => DateTime.Today > ExpirationDate.Date;

    public string StateName =>
        IsFrozen ? "Заморожен" :
        IsExpired ? "Просрочен" :
        RemainingVisits <= 0 ? "Исчерпан" : "Активен";

    public void Extend(int months, int extraVisits)
    {
        var baseDate = ExpirationDate > DateTime.Today ? ExpirationDate : DateTime.Today;
        ExpirationDate = baseDate.AddMonths(months);
        RemainingVisits += extraVisits;
    }

    public void DeductVisit()
    {
        if (IsFrozen)
            throw new InvalidOperationException("Невозможно списать занятие: абонемент заморожен.");
        if (IsExpired)
            throw new InvalidOperationException("Невозможно списать занятие: срок действия абонемента истек.");
        if (RemainingVisits <= 0)
            throw new InvalidOperationException("Невозможно списать занятие: остаток занятий равен 0.");

        RemainingVisits--;
        UsedVisits++;
    }
}