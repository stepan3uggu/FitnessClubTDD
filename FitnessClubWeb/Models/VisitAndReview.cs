namespace FitnessClubWeb.Models;

/// <summary>
/// Сущность «Посещение (запись)» — связывает абонемент, клиента и конкретное место на сеансе.
/// </summary>
public class VisitRecord
{
    public int Id { get; set; }
    public int SessionId { get; set; }
    public int MembershipId { get; set; }
    public int ClientId { get; set; }
    public string ClientFullName { get; set; } = string.Empty;
    public int SeatNumber { get; set; }
    public DateTime BookingDate { get; set; } = DateTime.Now;

    // Статусы: "Записан", "Присутствовал", "Не явился"
    public string Status { get; set; } = "Записан";
}

/// <summary>
/// Сущность «Отзыв» — оценка и комментарий клиента о прошедшем сеансе.
/// </summary>
public class SessionReview
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public string ClientFullName { get; set; } = string.Empty;
    public int SessionId { get; set; }
    public string WorkoutTitle { get; set; } = string.Empty;
    public int Rating { get; set; } // 1..5
    public string Comment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}