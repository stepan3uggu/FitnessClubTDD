namespace FitnessClubApp;

public static class TariffCalculator
{
    private static readonly Dictionary<string, decimal> TariffPrices = new()
    {
        ["Standard"] = 2000m,
        ["VIP"] = 4000m,
        ["Kids"] = 1500m
    };

    public static decimal CalculatePrice(string tariffName, int months)
    {
        if (months <= 0)
            throw new ArgumentException("Срок абонемента должен быть положительным.", nameof(months));

        if (!TariffPrices.TryGetValue(tariffName, out decimal monthlyPrice))
            throw new ArgumentException($"Тариф '{tariffName}' не существует.", nameof(tariffName));

        return monthlyPrice * months * GetDiscountMultiplier(months);
    }

    private static decimal GetDiscountMultiplier(int months) => months switch
    {
        >= 12 => 0.8m,
        >= 6 => 0.9m,
        _ => 1.0m
    };
}