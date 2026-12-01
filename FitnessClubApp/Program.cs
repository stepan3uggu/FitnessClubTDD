using FitnessClubApp;

Console.WriteLine("=== ИС «Фитнес-клуб»: демонстрация модуля абонементов ===\n");

decimal price1 = TariffCalculator.CalculatePrice("Standard", 6);
decimal price2 = TariffCalculator.CalculatePrice("VIP", 12);

Console.WriteLine($"Стоимость тарифа Standard на 6 мес. (со скидкой 10%): {price1} руб.");
Console.WriteLine($"Стоимость тарифа VIP на 12 мес. (со скидкой 20%): {price2} руб.\n");

var membership = new Membership("Харитонов С.М.", "VIP", 10);
Console.WriteLine($"Клиент: {membership.ClientName}, тариф: {membership.TariffName}, остаток: {membership.RemainingVisits}");

membership.UseVisit();
Console.WriteLine($"После 1-го посещения -> остаток: {membership.RemainingVisits}, использовано: {membership.UsedVisits}");

membership.Freeze();
Console.WriteLine("Абонемент заморожен. Попытка списать занятие...");
try
{
    membership.UseVisit();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Ожидаемая ошибка: {ex.Message}");
}