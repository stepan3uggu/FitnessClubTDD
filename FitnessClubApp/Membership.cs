namespace FitnessClubApp;

public class Membership
{
    public string ClientName { get; }
    public string TariffName { get; }
    public int RemainingVisits { get; private set; }
    public int UsedVisits { get; private set; }
    public bool IsFrozen { get; private set; }
    public DateTime ExpirationDate { get; private set; }

    public Membership(string clientName, string tariffName, int totalVisits, DateTime? expirationDate = null)
    {
        if (string.IsNullOrWhiteSpace(clientName))
            throw new ArgumentException("Имя клиента не может быть пустым.", nameof(clientName));

        if (string.IsNullOrWhiteSpace(tariffName))
            throw new ArgumentException("Название тарифа не может быть пустым.", nameof(tariffName));

        if (totalVisits < 0)
            throw new ArgumentException("Количество занятий не может быть отрицательным.", nameof(totalVisits));

        ClientName = clientName;
        TariffName = tariffName;
        RemainingVisits = totalVisits;
        ExpirationDate = expirationDate ?? DateTime.Today.AddMonths(1);
    }

    public bool IsExpired(DateTime currentDate) => currentDate.Date > ExpirationDate.Date;

    public void Freeze() => IsFrozen = true;

    public void Unfreeze() => IsFrozen = false;

    public void UseVisit(DateTime? currentDate = null)
    {
        var checkDate = (currentDate ?? DateTime.Today).Date;

        if (IsFrozen)
            throw new InvalidOperationException("Невозможно списать занятие: абонемент заморожен.");

        if (IsExpired(checkDate))
            throw new InvalidOperationException("Невозможно списать занятие: срок действия абонемента истек.");

        if (RemainingVisits <= 0)
            throw new InvalidOperationException("Невозможно списать занятие: на абонементе не осталось посещений.");

        RemainingVisits--;
        UsedVisits++;
    }
    public void Extend(int additionalMonths, int additionalVisits)
    {
        if (additionalMonths <= 0)
            throw new ArgumentException("Срок продления должен быть больше нуля.", nameof(additionalMonths));

        if (additionalVisits < 0)
            throw new ArgumentException("Добавляемое число занятий не может быть отрицательным.", nameof(additionalVisits));

        var baseDate = ExpirationDate > DateTime.Today ? ExpirationDate : DateTime.Today;
        ExpirationDate = baseDate.AddMonths(additionalMonths);
        RemainingVisits += additionalVisits;
    }
}