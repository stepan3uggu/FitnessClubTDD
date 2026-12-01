using FitnessClubApp;
using FitnessClubApp.Models;

var price = TariffCalculator.CalculatePrice("VIP", 6);
Console.WriteLine($"Стоимость тарифа VIP на 6 мес.: {price} руб.");

var membership = new Membership("Харитонов С.М.", "VIP", 8, DateTime.Today.AddMonths(1));
var session = new TrainingSession("Групповая тренировка", "Тренер", "Зал 1", 10);
var service = new AttendanceService();

service.EnrollClient(membership, session, DateTime.Today);
service.MarkAttendance(membership, session, attended: true, DateTime.Today);

Console.WriteLine($"Статус посещения: {session.GetStatus(membership.ClientName)}");
Console.WriteLine($"Остаток занятий: {membership.RemainingVisits}, проведено: {membership.UsedVisits}");