namespace FitnessClubWeb.Models;

public class VisitRecord
{
    public int Id { get; set; }
    public int SessionId { get; set; }
    public int MembershipId { get; set; }
    public int ClientId { get; set; }
    public string ClientFullName { get; set; } = string.Empty;
    public int SeatNumber { get; set; }
    public DateTime BookingDate { get; set; } = DateTime.Now;
    public string Status { get; set; } = "Записан";
}