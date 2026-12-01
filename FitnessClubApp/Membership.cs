namespace FitnessClubApp;

public class Membership
{
    public string ClientName { get; }
    public string TariffName { get; }
    public int RemainingVisits { get; private set; }
    public int UsedVisits { get; private set; }
    public bool IsFrozen { get; private set; }

    public Membership(string clientName, string tariffName, int totalVisits)
    {
        if (totalVisits < 0)
            throw new ArgumentException("Количество занятий не может быть отрицательным.", nameof(totalVisits));

        ClientName = clientName;
        TariffName = tariffName;
        RemainingVisits = totalVisits;
    }

    public void Freeze() => IsFrozen = true;

    public void Unfreeze() => IsFrozen = false;

    public void UseVisit()
    {
        if (IsFrozen)
            throw new InvalidOperationException("Невозможно списать занятие: абонемент заморожен.");

        if (RemainingVisits <= 0)
            throw new InvalidOperationException("Невозможно списать занятие: на абонементе не осталось посещений.");

        RemainingVisits--;
        UsedVisits++;
    }
}