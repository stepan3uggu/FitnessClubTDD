using NUnit.Framework;
using FitnessClubApp;
using FitnessClubApp.Models;

namespace FitnessClubTests;

[TestFixture]
public class FitnessTests
{
    [Test]
    public void CalculatePrice_ValidTariffs_ReturnsBasePrice()
    {
        Assert.That(TariffCalculator.CalculatePrice("Standard", 1), Is.EqualTo(2000m));
        Assert.That(TariffCalculator.CalculatePrice("VIP", 1), Is.EqualTo(4000m));
        Assert.That(TariffCalculator.CalculatePrice("Kids", 2), Is.EqualTo(3000m));
    }

    [Test]
    public void CalculatePrice_InvalidInput_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => TariffCalculator.CalculatePrice("Unknown", 1));
        Assert.Throws<ArgumentException>(() => TariffCalculator.CalculatePrice("VIP", 0));
        Assert.Throws<ArgumentException>(() => TariffCalculator.CalculatePrice("Standard", -3));
    }

    [Test]
    public void CalculatePrice_LongTerm_AppliesDiscount()
    {
        Assert.That(TariffCalculator.CalculatePrice("Standard", 6), Is.EqualTo(10800m));
        Assert.That(TariffCalculator.CalculatePrice("VIP", 12), Is.EqualTo(38400m));
    }

    [Test]
    public void UseVisit_ActiveMembership_DecrementsRemainingVisits()
    {
        var membership = new Membership("Харитонов С.М.", "VIP", 10, DateTime.Today.AddDays(15));
        membership.UseVisit(DateTime.Today);

        Assert.That(membership.RemainingVisits, Is.EqualTo(9));
        Assert.That(membership.UsedVisits, Is.EqualTo(1));
    }

    [Test]
    public void UseVisit_NoVisitsLeft_ThrowsInvalidOperationException()
    {
        var membership = new Membership("Иванов А.А.", "Standard", 0, DateTime.Today.AddDays(15));
        Assert.Throws<InvalidOperationException>(() => membership.UseVisit(DateTime.Today));
    }

    [Test]
    public void UseVisit_FrozenMembership_ThrowsInvalidOperationException()
    {
        var membership = new Membership("Петрова Е.В.", "VIP", 5, DateTime.Today.AddDays(15));
        membership.Freeze();

        Assert.Throws<InvalidOperationException>(() => membership.UseVisit(DateTime.Today));
    }

    [Test]
    public void UseVisit_ExpiredMembership_ThrowsInvalidOperationException()
    {
        var membership = new Membership("Сидоров П.К.", "Standard", 5, DateTime.Today.AddDays(-1));
        Assert.Throws<InvalidOperationException>(() => membership.UseVisit(DateTime.Today));
    }

    [Test]
    public void Extend_ExpiredMembership_UpdatesExpirationAndVisits()
    {
        var membership = new Membership("Сидоров П.К.", "Standard", 0, DateTime.Today.AddDays(-5));
        membership.Extend(1, 8);

        Assert.That(membership.RemainingVisits, Is.EqualTo(8));
        Assert.That(membership.IsExpired(DateTime.Today), Is.False);
    }

    [Test]
    public void EnrollAndMarkAttendance_PresentClient_UpdatesStatusAndDeductsVisit()
    {
        var service = new AttendanceService();
        var membership = new Membership("Харитонов С.М.", "VIP", 6, DateTime.Today.AddDays(20));
        var session = new TrainingSession("Волейбол", "Тренер 1", "Зал №1", 2);

        service.EnrollClient(membership, session, DateTime.Today);
        Assert.That(session.FreeSpots, Is.EqualTo(1));
        Assert.That(session.GetStatus("Харитонов С.М."), Is.EqualTo("Записан"));

        service.MarkAttendance(membership, session, attended: true, DateTime.Today);
        Assert.That(session.GetStatus("Харитонов С.М."), Is.EqualTo("Присутствовал"));
        Assert.That(membership.RemainingVisits, Is.EqualTo(5));
        Assert.That(membership.UsedVisits, Is.EqualTo(1));
    }

    [Test]
    public void EnrollClient_FullSession_ThrowsInvalidOperationException()
    {
        var service = new AttendanceService();
        var m1 = new Membership("Клиент 1", "Standard", 4, DateTime.Today.AddDays(10));
        var m2 = new Membership("Клиент 2", "Standard", 4, DateTime.Today.AddDays(10));
        var session = new TrainingSession("Йога", "Тренер 2", "Зал №2", 1);

        service.EnrollClient(m1, session, DateTime.Today);
        Assert.Throws<InvalidOperationException>(() => service.EnrollClient(m2, session, DateTime.Today));
    }
}