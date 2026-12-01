using FitnessClubApp.Models;

namespace FitnessClubApp;

public class AttendanceService
{
    public void EnrollClient(Membership membership, TrainingSession session, DateTime currentDate)
    {
        if (membership is null)
            throw new ArgumentNullException(nameof(membership));

        if (session is null)
            throw new ArgumentNullException(nameof(session));

        if (membership.IsFrozen)
            throw new InvalidOperationException("Невозможно записаться: абонемент заморожен.");

        if (membership.IsExpired(currentDate))
            throw new InvalidOperationException("Невозможно записаться: абонемент просрочен.");

        if (membership.RemainingVisits <= 0)
            throw new InvalidOperationException("Невозможно записаться: недостаточно занятий на абонементе.");

        session.BookClient(membership.ClientName);
    }

    public void MarkAttendance(Membership membership, TrainingSession session, bool attended, DateTime currentDate)
    {
        if (membership is null)
            throw new ArgumentNullException(nameof(membership));

        if (session is null)
            throw new ArgumentNullException(nameof(session));

        session.SetAttendanceStatus(membership.ClientName, attended);

        if (attended)
        {
            membership.UseVisit(currentDate);
        }
    }
}