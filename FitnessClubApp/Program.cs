using FitnessClubApp;
using FitnessClubApp.Models;

Console.WriteLine("=== 1. Расчет стоимости тарифов ===");
Console.WriteLine($"VIP на 6 мес.: {TariffCalculator.CalculatePrice("VIP", 6)} руб.");
Console.WriteLine($"Standard на 1 мес.: {TariffCalculator.CalculatePrice("Standard", 1)} руб.");

var service = new AttendanceService();
var session = new TrainingSession("Групповая тренировка", "Тренер 1", "Зал 1", maxCapacity: 1);

var clientOk = new Membership("Харитонов С.М.", "VIP", 5, DateTime.Today.AddDays(20));
var clientFullSession = new Membership("Иванов А.А.", "Standard", 4, DateTime.Today.AddDays(10));
var clientExpired = new Membership("Петрова Е.В.", "Standard", 5, DateTime.Today.AddDays(-2));

Console.WriteLine("\n=== 2. Запись на занятие и отметка посещения ===");
service.EnrollClient(clientOk, session, DateTime.Today);
service.MarkAttendance(clientOk, session, attended: true, DateTime.Today);
Console.WriteLine($"{clientOk.ClientName}: статус = {session.GetStatus(clientOk.ClientName)}, остаток = {clientOk.RemainingVisits}, проведено = {clientOk.UsedVisits}");

Console.WriteLine("\n=== 3. Проверка ограничений (нет мест / просрочен) ===");
TryRun(() => service.EnrollClient(clientFullSession, session, DateTime.Today));
TryRun(() => service.EnrollClient(clientExpired, session, DateTime.Today));

Console.WriteLine("\n=== 4. Продление просроченного абонемента ===");
clientExpired.Extend(additionalMonths: 1, additionalVisits: 8);
Console.WriteLine($"{clientExpired.ClientName}: просрочен = {clientExpired.IsExpired(DateTime.Today)}, остаток = {clientExpired.RemainingVisits}, новый срок = {clientExpired.ExpirationDate:dd.MM.yyyy}");

static void TryRun(Action action)
{
    try
    {
        action();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Отказ: {ex.Message}");
    }
}