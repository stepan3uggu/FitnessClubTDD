using NUnit.Framework;
using FitnessClubApp;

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
        var membership = new Membership("Харитонов С.М.", "VIP", 10);
        membership.UseVisit();

        Assert.That(membership.RemainingVisits, Is.EqualTo(9));
        Assert.That(membership.UsedVisits, Is.EqualTo(1));
    }

    [Test]
    public void UseVisit_NoVisitsLeft_ThrowsInvalidOperationException()
    {
        var membership = new Membership("Иванов А.А.", "Standard", 0);
        Assert.Throws<InvalidOperationException>(() => membership.UseVisit());
    }

    [Test]
    public void UseVisit_FrozenMembership_ThrowsInvalidOperationException()
    {
        var membership = new Membership("Петрова Е.В.", "VIP", 5);
        membership.Freeze();

        Assert.Throws<InvalidOperationException>(() => membership.UseVisit());
    }
}