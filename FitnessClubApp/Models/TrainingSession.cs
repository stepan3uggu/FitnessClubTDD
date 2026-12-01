namespace FitnessClubApp.Models;

public class TrainingSession
{
    private readonly Dictionary<string, string> _clientStatuses = new();

    public string Title { get; }
    public string TrainerName { get; }
    public string RoomName { get; }
    public int MaxCapacity { get; }
    public int BookedCount => _clientStatuses.Count;
    public int FreeSpots => MaxCapacity - BookedCount;

    public TrainingSession(string title, string trainerName, string roomName, int maxCapacity)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Название занятия не может быть пустым.", nameof(title));

        if (string.IsNullOrWhiteSpace(trainerName))
            throw new ArgumentException("Имя тренера не может быть пустым.", nameof(trainerName));

        if (string.IsNullOrWhiteSpace(roomName))
            throw new ArgumentException("Название зала не может быть пустым.", nameof(roomName));

        if (maxCapacity <= 0)
            throw new ArgumentException("Вместимость зала должна быть больше нуля.", nameof(maxCapacity));

        Title = title;
        TrainerName = trainerName;
        RoomName = roomName;
        MaxCapacity = maxCapacity;
    }

    public void BookClient(string clientName)
    {
        if (string.IsNullOrWhiteSpace(clientName))
            throw new ArgumentException("Имя клиента не может быть пустым.", nameof(clientName));

        if (_clientStatuses.ContainsKey(clientName))
            throw new InvalidOperationException("Клиент уже записан на этот сеанс.");

        if (FreeSpots <= 0)
            throw new InvalidOperationException("На сеансе нет свободных мест.");

        _clientStatuses[clientName] = "Записан";
    }

    public void SetAttendanceStatus(string clientName, bool attended)
    {
        if (!_clientStatuses.ContainsKey(clientName))
            throw new InvalidOperationException("Клиент не найден в списке записанных на сеанс.");

        _clientStatuses[clientName] = attended ? "Присутствовал" : "Не явился";
    }

    public string GetStatus(string clientName)
    {
        return _clientStatuses.TryGetValue(clientName, out var status)
            ? status
            : "Не записан";
    }
}