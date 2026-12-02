using FitnessClubWeb.Models;

namespace FitnessClubWeb.Services;

/// <summary>
/// Единое хранилище и бизнес-логика ИС «Фитнес-клуб» для всех ролей пользователей.
/// </summary>
public class FitnessClubRepository
{
    public List<UserAccount> Users { get; } = new();
    public List<Hall> Halls { get; } = new();
    public List<WorkoutType> WorkoutTypes { get; } = new();
    public List<ServiceTariff> Services { get; } = new();
    public List<ClientMembership> Memberships { get; } = new();
    public List<TrainingSession> Sessions { get; } = new();
    public List<SessionReview> Reviews { get; } = new();

    private int _nextVisitId = 1;

    public FitnessClubRepository()
    {
        SeedData();
    }

    private void SeedData()
    {
        // 1. Пользователи всех трех ролей (для быстрого входа на защите)
        var admin = new AdministratorUser
        {
            Id = 1,
            FullName = "Администратор Клуба",
            Login = "admin",
            Password = "123",
            Email = "admin@fitclub.ru",
            Phone = "+7 (900) 111-11-11"
        };

        var trainer1 = new TrainerUser
        {
            Id = 2,
            FullName = "Харитонов С.М.",
            Login = "trainer",
            Password = "123",
            Email = "coach@fitclub.ru",
            Phone = "+7 (900) 222-22-22",
            Specialization = "Волейбол и ОФП",
            ExperienceYears = 4
        };

        var trainer2 = new TrainerUser
        {
            Id = 3,
            FullName = "Смирнова А.И.",
            Login = "yoga_coach",
            Password = "123",
            Email = "smirnova@fitclub.ru",
            Phone = "+7 (900) 333-33-33",
            Specialization = "Йога и стретчинг",
            ExperienceYears = 6
        };

        var client1 = new ClientUser
        {
            Id = 4,
            FullName = "Иванов Алексей Петрович",
            Login = "client",
            Password = "123",
            Email = "ivanov@mail.ru",
            Phone = "+7 (900) 444-44-44",
            BirthDate = new DateTime(2003, 5, 14)
        };

        var client2 = new ClientUser
        {
            Id = 5,
            FullName = "Петрова Елена Викторовна",
            Login = "petrova",
            Password = "123",
            Email = "petrova@mail.ru",
            Phone = "+7 (900) 555-55-55",
            BirthDate = new DateTime(2001, 9, 22)
        };

        Users.AddRange(new UserAccount[] { admin, trainer1, trainer2, client1, client2 });

        // 2. Залы и закрепленный за ними инвентарь (композиция 1 -> 0..*)
        var hallGroup = new Hall
        {
            Id = 1,
            Name = "Зал №1 «Терракота» (Групповые программы)",
            Rows = 3,
            SeatsPerRow = 5, // 15 мест
            Inventory = new List<InventoryItem>
            {
                new() { Id = 1, Name = "Коврики для йоги", Quantity = 15 },
                new() { Id = 2, Name = "Блоки и ремни для растяжки", Quantity = 30 }
            }
        };

        var hallGame = new Hall
        {
            Id = 2,
            Name = "Зал №2 «Арена» (Игровой зал)",
            Rows = 2,
            SeatsPerRow = 6, // 12 мест
            Inventory = new List<InventoryItem>
            {
                new() { Id = 3, Name = "Мячи волейбольные Mikasa", Quantity = 10 },
                new() { Id = 4, Name = "Сетка волейбольная профессиональная", Quantity = 1 }
            }
        };

        var hallGym = new Hall
        {
            Id = 3,
            Name = "Зал №3 «Железо» (Силовой тренинг)",
            Rows = 2,
            SeatsPerRow = 4, // 8 мест
            Inventory = new List<InventoryItem>
            {
                new() { Id = 5, Name = "Олимпийские грифы и стойки", Quantity = 6 },
                new() { Id = 6, Name = "Гантельный ряд (1–40 кг)", Quantity = 2 }
            }
        };

        Halls.AddRange(new[] { hallGroup, hallGame, hallGym });

        // 3. Типы занятий
        var yoga = new WorkoutType
        {
            Id = 1,
            Name = "Хатха-йога",
            Description = "Баланс, гибкость и работа с дыханием",
            DurationMinutes = 60,
            AgeCategory = "Взрослые (16+)"
        };

        var volleyball = new WorkoutType
        {
            Id = 2,
            Name = "Волейбол (секция и техника)",
            Description = "Отработка передач, нападающего удара и игровая практика",
            DurationMinutes = 90,
            AgeCategory = "Дети и молодежь (10–21)"
        };

        var functional = new WorkoutType
        {
            Id = 3,
            Name = "Функциональный тренинг",
            Description = "Круговая силовая нагрузка на все группы мышц",
            DurationMinutes = 60,
            AgeCategory = "Взрослые (18+)"
        };

        WorkoutTypes.AddRange(new[] { yoga, volleyball, functional });

        // 4. Услуги прайс-листа (агрегация 1 Услуга -> 1..* Типов занятий)
        var serviceStandard = new ServiceTariff
        {
            Id = 1,
            Name = "Standard (Йога + Функционал)",
            BasePrice = 2800m,
            DurationDays = 30,
            VisitsIncluded = 8,
            IncludedWorkouts = new List<WorkoutType> { yoga, functional }
        };

        var serviceVolley = new ServiceTariff
        {
            Id = 2,
            Name = "Секция «Волейбол»",
            BasePrice = 2200m,
            DurationDays = 30,
            VisitsIncluded = 8,
            IncludedWorkouts = new List<WorkoutType> { volleyball }
        };

        var serviceVip = new ServiceTariff
        {
            Id = 3,
            Name = "VIP Безлимит направлений",
            BasePrice = 4900m,
            DurationDays = 30,
            VisitsIncluded = 16,
            IncludedWorkouts = new List<WorkoutType> { yoga, volleyball, functional }
        };

        Services.AddRange(new[] { serviceStandard, serviceVolley, serviceVip });

        // 5. Абонементы клиентов (каждый абонемент оформлен ровно на 1 Услугу)
        var m1 = new ClientMembership
        {
            Id = 1,
            ClientId = client1.Id,
            ClientFullName = client1.FullName,
            Service = serviceStandard,
            PurchaseDate = DateTime.Today.AddDays(-5),
            ExpirationDate = DateTime.Today.AddDays(25),
            RemainingVisits = 7,
            UsedVisits = 1
        };

        var m2 = new ClientMembership
        {
            Id = 2,
            ClientId = client2.Id,
            ClientFullName = client2.FullName,
            Service = serviceVip,
            PurchaseDate = DateTime.Today.AddDays(-3),
            ExpirationDate = DateTime.Today.AddDays(27),
            RemainingVisits = 14,
            UsedVisits = 2
        };

        Memberships.AddRange(new[] { m1, m2 });

        // 6. Расписание сеансов с предзанятыми местами для наглядности схемы зала
        var session1 = new TrainingSession
        {
            Id = 1,
            Workout = yoga,
            TrainerId = trainer2.Id,
            TrainerName = trainer2.FullName,
            Hall = hallGroup,
            StartTime = DateTime.Today.AddHours(18)
        };
        // Займем пару мест заранее (будут серыми квадратиками на схеме)
        session1.SeatBookings[3] = new VisitRecord
        {
            Id = _nextVisitId++,
            SessionId = 1,
            MembershipId = m2.Id,
            ClientId = client2.Id,
            ClientFullName = client2.FullName,
            SeatNumber = 3,
            Status = "Записан"
        };
        session1.SeatBookings[8] = new VisitRecord
        {
            Id = _nextVisitId++,
            SessionId = 1,
            MembershipId = 0,
            ClientId = 0,
            ClientFullName = "Сидоров Д.А.",
            SeatNumber = 8,
            Status = "Записан"
        };

        var session2 = new TrainingSession
        {
            Id = 2,
            Workout = volleyball,
            TrainerId = trainer1.Id,
            TrainerName = trainer1.FullName,
            Hall = hallGame,
            StartTime = DateTime.Today.AddHours(16)
        };
        session2.SeatBookings[1] = new VisitRecord
        {
            Id = _nextVisitId++,
            SessionId = 2,
            MembershipId = m2.Id,
            ClientId = client2.Id,
            ClientFullName = client2.FullName,
            SeatNumber = 1,
            Status = "Записан"
        };

        var session3 = new TrainingSession
        {
            Id = 3,
            Workout = functional,
            TrainerId = trainer1.Id,
            TrainerName = trainer1.FullName,
            Hall = hallGym,
            StartTime = DateTime.Today.AddDays(1).AddHours(19)
        };

        Sessions.AddRange(new[] { session1, session2, session3 });

        // 7. Отзывы клиентов
        Reviews.Add(new SessionReview
        {
            Id = 1,
            ClientId = client2.Id,
            ClientFullName = client2.FullName,
            SessionId = 1,
            WorkoutTitle = "Хатха-йога",
            Rating = 5,
            Comment = "Отличное занятие, комфортный зал и внимательный тренер."
        });
    }

    public UserAccount? Authenticate(string login, string password)
    {
        return Users.FirstOrDefault(u =>
            u.Login.Equals(login.Trim(), StringComparison.OrdinalIgnoreCase) &&
            u.Password == password);
    }

    public ClientUser RegisterClient(string fullName, string login, string password, string phone, string email, DateTime birthDate)
    {
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Заполните ФИО, логин и пароль.");

        if (Users.Any(u => u.Login.Equals(login.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("Пользователь с таким логином уже существует.");

        int nextId = Users.Max(u => u.Id) + 1;
        var newClient = new ClientUser
        {
            Id = nextId,
            FullName = fullName.Trim(),
            Login = login.Trim(),
            Password = password,
            Phone = phone?.Trim() ?? "",
            Email = email?.Trim() ?? "",
            BirthDate = birthDate == default ? new DateTime(2000, 1, 1) : birthDate
        };
        Users.Add(newClient);
        return newClient;
    }

    public void SellMembership(int clientId, int serviceId)
    {
        var client = Users.OfType<ClientUser>().FirstOrDefault(c => c.Id == clientId)
            ?? throw new InvalidOperationException("Клиент не найден.");
        var service = Services.FirstOrDefault(s => s.Id == serviceId)
            ?? throw new InvalidOperationException("Услуга не найдена.");

        int nextId = Memberships.Count > 0 ? Memberships.Max(m => m.Id) + 1 : 1;
        Memberships.Add(new ClientMembership
        {
            Id = nextId,
            ClientId = client.Id,
            ClientFullName = client.FullName,
            Service = service,
            PurchaseDate = DateTime.Today,
            ExpirationDate = DateTime.Today.AddDays(service.DurationDays),
            RemainingVisits = service.VisitsIncluded
        });
    }

    public void BookSeat(int clientId, int sessionId, int seatNumber)
    {
        var session = Sessions.FirstOrDefault(s => s.Id == sessionId)
            ?? throw new InvalidOperationException("Сеанс не найден.");

        if (seatNumber < 1 || seatNumber > session.Hall.Capacity)
            throw new InvalidOperationException("Выбран некорректный номер места.");

        if (session.SeatBookings.ContainsKey(seatNumber))
            throw new InvalidOperationException($"Место №{seatNumber} уже занято.");

        if (session.SeatBookings.Values.Any(b => b.ClientId == clientId))
            throw new InvalidOperationException("Вы уже записаны на этот сеанс.");

        // Ищем активный абонемент клиента, который покрывает этот тип занятия
        var clientMemberships = Memberships.Where(m => m.ClientId == clientId).ToList();
        if (!clientMemberships.Any())
            throw new InvalidOperationException("У вас нет оформленного абонемента. Обратитесь к администратору или оформите абонемент в личном кабинете.");

        var validMembership = clientMemberships.FirstOrDefault(m =>
            !m.IsFrozen &&
            !m.IsExpired &&
            m.RemainingVisits > 0 &&
            m.Service.IncludedWorkouts.Any(w => w.Id == session.Workout.Id));

        if (validMembership == null)
            throw new InvalidOperationException($"Нет подходящего активного абонемента для направления «{session.Workout.Name}» (проверьте срок, заморозку и список услуг тарифа).");

        session.SeatBookings[seatNumber] = new VisitRecord
        {
            Id = _nextVisitId++,
            SessionId = session.Id,
            MembershipId = validMembership.Id,
            ClientId = clientId,
            ClientFullName = validMembership.ClientFullName,
            SeatNumber = seatNumber,
            Status = "Записан"
        };
    }

    public void MarkAttendance(int sessionId, int seatNumber, bool isPresent)
    {
        var session = Sessions.FirstOrDefault(s => s.Id == sessionId)
            ?? throw new InvalidOperationException("Сеанс не найден.");

        if (!session.SeatBookings.TryGetValue(seatNumber, out var record))
            throw new InvalidOperationException("Запись на указанное место не найдена.");

        if (record.Status == "Присутствовал")
            throw new InvalidOperationException("Посещение уже отмечено ранее.");

        if (isPresent)
        {
            var membership = Memberships.FirstOrDefault(m => m.Id == record.MembershipId);
            if (membership != null)
            {
                membership.DeductVisit();
            }
            record.Status = "Присутствовал";
        }
        else
        {
            record.Status = "Не явился";
        }
    }

    public void AddReview(int clientId, int sessionId, int rating, string comment)
    {
        var client = Users.FirstOrDefault(u => u.Id == clientId)
            ?? throw new InvalidOperationException("Пользователь не найден.");
        var session = Sessions.FirstOrDefault(s => s.Id == sessionId)
            ?? throw new InvalidOperationException("Сеанс не найден.");

        if (rating < 1 || rating > 5)
            throw new ArgumentException("Оценка должна быть от 1 до 5.");

        int nextId = Reviews.Count > 0 ? Reviews.Max(r => r.Id) + 1 : 1;
        Reviews.Add(new SessionReview
        {
            Id = nextId,
            ClientId = client.Id,
            ClientFullName = client.FullName,
            SessionId = session.Id,
            WorkoutTitle = session.Workout.Name,
            Rating = rating,
            Comment = string.IsNullOrWhiteSpace(comment) ? "Без комментария" : comment.Trim()
        });
    }

    public void AddHall(string name, int rows, int seatsPerRow, string inventoryName, int inventoryQty)
    {
        if (string.IsNullOrWhiteSpace(name) || rows <= 0 || seatsPerRow <= 0)
            throw new ArgumentException("Укажите корректное название зала и размер сетки мест.");

        int nextId = Halls.Count > 0 ? Halls.Max(h => h.Id) + 1 : 1;
        var hall = new Hall
        {
            Id = nextId,
            Name = name.Trim(),
            Rows = rows,
            SeatsPerRow = seatsPerRow
        };

        if (!string.IsNullOrWhiteSpace(inventoryName) && inventoryQty > 0)
        {
            hall.Inventory.Add(new InventoryItem { Id = 1, Name = inventoryName.Trim(), Quantity = inventoryQty });
        }

        Halls.Add(hall);
    }

    public void AddSession(int workoutId, int trainerId, int hallId, DateTime startTime)
    {
        var workout = WorkoutTypes.FirstOrDefault(w => w.Id == workoutId) ?? throw new InvalidOperationException("Тип занятия не найден.");
        var trainer = Users.OfType<TrainerUser>().FirstOrDefault(t => t.Id == trainerId) ?? throw new InvalidOperationException("Тренер не найден.");
        var hall = Halls.FirstOrDefault(h => h.Id == hallId) ?? throw new InvalidOperationException("Зал не найден.");

        int nextId = Sessions.Count > 0 ? Sessions.Max(s => s.Id) + 1 : 1;
        Sessions.Add(new TrainingSession
        {
            Id = nextId,
            Workout = workout,
            TrainerId = trainer.Id,
            TrainerName = trainer.FullName,
            Hall = hall,
            StartTime = startTime == default ? DateTime.Today.AddDays(1).AddHours(17) : startTime
        });
    }
}