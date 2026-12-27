using FitnessClubWeb.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace FitnessClubWeb.Services;

public class FitnessClubRepository
{
    private readonly FitnessClubDbContext _db;

    public FitnessClubRepository(FitnessClubDbContext db)
    {
        _db = db;
    }

    public void EnsureDatabaseSeeded()
    {
        _db.Database.EnsureCreated();
        UpgradeDatabaseSchema();
        if (_db.Users.Any()) return;

        var admin = new AdministratorUser
        {
            FullName = "Администратор Клуба",
            Login = "admin",
            Password = "123",
            Email = "admin@fitclub.ru",
            Phone = "+7 (900) 111-11-11"
        };
        var trainer1 = new TrainerUser
        {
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
            FullName = "Смирнова А.И.",
            Login = "yoga_coach",
            Password = "123",
            Email = "smirnova@fitclub.ru",
            Phone = "+7 (900) 333-33-33",
            Specialization = "Хатха-йога",
            ExperienceYears = 6
        };
        var trainer3 = new TrainerUser
        {
            FullName = "Волков К.Д.",
            Login = "cross_coach",
            Password = "123",
            Email = "volkov@fitclub.ru",
            Phone = "+7 (900) 444-11-22",
            Specialization = "Функциональный тренинг",
            ExperienceYears = 5
        };
        var trainer4 = new TrainerUser
        {
            FullName = "Морозов Д.В.",
            Login = "gym_coach",
            Password = "123",
            Email = "morozov@fitclub.ru",
            Phone = "+7 (900) 555-11-33",
            Specialization = "Тренажерный зал",
            ExperienceYears = 7
        };
        var trainer5 = new TrainerUser
        {
            FullName = "Соколова М.О.",
            Login = "swim_coach",
            Password = "123",
            Email = "sokolova@fitclub.ru",
            Phone = "+7 (900) 666-11-44",
            Specialization = "Бассейн (плавание)",
            ExperienceYears = 8
        };

        var client1 = new ClientUser
        {
            FullName = "Иванов Алексей Петрович",
            Login = "client",
            Password = "123",
            Email = "ivanov@mail.ru",
            Phone = "+7 (900) 444-44-44",
            BirthDate = new DateTime(2003, 5, 14)
        };
        var client2 = new ClientUser
        {
            FullName = "Петрова Елена Викторовна",
            Login = "petrova",
            Password = "123",
            Email = "petrova@mail.ru",
            Phone = "+7 (900) 555-55-55",
            BirthDate = new DateTime(2001, 9, 22)
        };

        _db.Users.AddRange(admin, trainer1, trainer2, trainer3, trainer4, trainer5, client1, client2);

        var hallGroup = new Hall
        {
            Name = "Зал №1 «Терракота»",
            Description = "Просторный зал с панорамными зеркалами, пробковым покрытием и системой климат-контроля.",
            ImagePath = "/images/hall-1.jpg",
            Rows = 3,
            SeatsPerRow = 5,
            Inventory = new List<InventoryItem>
            {
                new() { Name = "Коврики для йоги", Quantity = 15 },
                new() { Name = "Опорные блоки", Quantity = 30 }
            }
        };
        var hallGame = new Hall
        {
            Name = "Зал №2 «Арена»",
            Description = "Игровой зал со спортивным паркетом, профессиональными стойками и сеткой.",
            ImagePath = "/images/hall-2.jpg",
            Rows = 2,
            SeatsPerRow = 6,
            Inventory = new List<InventoryItem>
            {
                new() { Name = "Мячи волейбольные Mikasa", Quantity = 10 },
                new() { Name = "Сетка волейбольная", Quantity = 1 }
            }
        };
        var hallFunctional = new Hall
        {
            Name = "Зал №3 «Кросс-зона»",
            Description = "Зона функционального тренинга с канатами, тумбами, гирями и петлями TRX.",
            ImagePath = "/images/hall-3.jpg",
            Rows = 2,
            SeatsPerRow = 5,
            Inventory = new List<InventoryItem>
            {
                new() { Name = "Гири (8–24 кг)", Quantity = 12 },
                new() { Name = "Петли TRX", Quantity = 10 }
            }
        };
        var hallGym = new Hall
        {
            Name = "Тренажерный зал «Железо»",
            Description = "Силовая и кардио-зона с профессиональными тренажерами, силовыми рамами и гантельным рядом.",
            ImagePath = "/images/workout-gym.jpg",
            Rows = 3,
            SeatsPerRow = 5,
            Inventory = new List<InventoryItem>
            {
                new() { Name = "Олимпийские грифы и диски", Quantity = 6 },
                new() { Name = "Гантельный ряд (1–40 кг)", Quantity = 2 }
            }
        };
        var hallPool = new Hall
        {
            Name = "Аква-зона «Лагуна»",
            Description = "25-метровый бассейн с 4 дорожками, озоновой очисткой воды и температурой +28°C.",
            ImagePath = "/images/workout-pool.jpg",
            Rows = 2,
            SeatsPerRow = 4,
            Inventory = new List<InventoryItem>
            {
                new() { Name = "Доски для плавания", Quantity = 12 },
                new() { Name = "Аквапояса", Quantity = 8 }
            }
        };
        _db.Halls.AddRange(hallGroup, hallGame, hallFunctional, hallGym, hallPool);
        _db.SaveChanges();

        var yoga = new WorkoutType
        {
            Name = "Хатха-йога",
            Description = "Развитие гибкости, укрепление глубоких мышц спины и дыхательные практики.",
            ImagePath = "/images/workout-yoga.jpg",
            DurationMinutes = 60,
            AgeCategory = "Взрослые (16+)",
            DefaultHallId = hallGroup.Id
        };
        var volleyball = new WorkoutType
        {
            Name = "Волейбол (секция и техника)",
            Description = "Отработка верхней и нижней передачи, нападающего удара и командная игра.",
            ImagePath = "/images/workout-volleyball.jpg",
            DurationMinutes = 90,
            AgeCategory = "Дети и молодежь (10–21)",
            DefaultHallId = hallGame.Id
        };
        var functional = new WorkoutType
        {
            Name = "Функциональный тренинг",
            Description = "Высокоинтенсивная круговая групповая тренировка с тренером на выносливость и координацию.",
            ImagePath = "/images/workout-functional.jpg",
            DurationMinutes = 60,
            AgeCategory = "Взрослые (18+)",
            DefaultHallId = hallFunctional.Id
        };
        var gym = new WorkoutType
        {
            Name = "Тренажерный зал",
            Description = "Самостоятельные и вводные тренировки на силовых и кардиотренажерах в свободном темпе.",
            ImagePath = "/images/workout-gym.jpg",
            DurationMinutes = 90,
            AgeCategory = "Взрослые (16+)",
            DefaultHallId = hallGym.Id
        };
        var pool = new WorkoutType
        {
            Name = "Бассейн (плавание)",
            Description = "Свободное плавание по дорожкам и постановка техники кроля и брасса.",
            ImagePath = "/images/workout-pool.jpg",
            DurationMinutes = 60,
            AgeCategory = "Все возрасты (12+)",
            DefaultHallId = hallPool.Id
        };
        _db.WorkoutTypes.AddRange(yoga, volleyball, functional, gym, pool);

        var sGym = new ServiceTariff
        {
            Name = "Базовый «Тренажерный зал»",
            BasePrice = CalculateTariffPrice(1, 30, 8, isBaseTariff: true),
            DurationDays = 30,
            VisitsIncluded = 8,
            IncludedWorkouts = new List<WorkoutType> { gym }
        };
        var sVolley = new ServiceTariff
        {
            Name = "Секция «Волейбол»",
            BasePrice = CalculateTariffPrice(1, 30, 8, isBaseTariff: true),
            DurationDays = 30,
            VisitsIncluded = 8,
            IncludedWorkouts = new List<WorkoutType> { volleyball }
        };
        var sStandard = new ServiceTariff
        {
            Name = "Standard (Йога + Функционал)",
            BasePrice = CalculateTariffPrice(2, 30, 8, isBaseTariff: true),
            DurationDays = 30,
            VisitsIncluded = 8,
            IncludedWorkouts = new List<WorkoutType> { yoga, functional }
        };
        var sAquaGym = new ServiceTariff
        {
            Name = "Фитнес + Бассейн",
            BasePrice = CalculateTariffPrice(2, 30, 12, isBaseTariff: true),
            DurationDays = 30,
            VisitsIncluded = 12,
            IncludedWorkouts = new List<WorkoutType> { gym, pool }
        };
        var sVip = new ServiceTariff
        {
            Name = "VIP Полный безлимит (Все 5 направлений)",
            BasePrice = CalculateTariffPrice(5, 30, 16, isBaseTariff: true),
            DurationDays = 30,
            VisitsIncluded = 16,
            IncludedWorkouts = new List<WorkoutType> { yoga, volleyball, functional, gym, pool }
        };
        _db.Services.AddRange(sGym, sVolley, sStandard, sAquaGym, sVip);
        _db.SaveChanges();

        var m1 = new ClientMembership
        {
            ClientId = client1.Id,
            ClientFullName = client1.FullName,
            ServiceId = sStandard.Id,
            PurchaseDate = DateTime.Today.AddDays(-5),
            ExpirationDate = DateTime.Today.AddDays(25),
            TotalVisits = sStandard.VisitsIncluded,
            RemainingVisits = 7
        };
        var m2 = new ClientMembership
        {
            ClientId = client2.Id,
            ClientFullName = client2.FullName,
            ServiceId = sVip.Id,
            PurchaseDate = DateTime.Today.AddDays(-3),
            ExpirationDate = DateTime.Today.AddDays(27),
            TotalVisits = sVip.VisitsIncluded,
            RemainingVisits = 14
        };
        _db.Memberships.AddRange(m1, m2);
        _db.SaveChanges();

        GenerateRealisticWeekSchedule();

        _db.Reviews.AddRange(
            new SessionReview
            {
                ClientId = client2.Id,
                ClientFullName = client2.FullName,
                SessionId = null,
                WorkoutTitle = "Хатха-йога",
                Rating = 5,
                Comment = "Отличный просторный зал и внимательный тренер Смирнова А.И.",
                IsApproved = true
            },
            new SessionReview
            {
                ClientId = client1.Id,
                ClientFullName = client1.FullName,
                SessionId = null,
                WorkoutTitle = "Волейбол (секция и техника)",
                Rating = 5,
                Comment = "Высокий темп тренировки, много игровой практики и разбор ошибок.",
                IsApproved = true
            },
            new SessionReview
            {
                ClientId = client2.Id,
                ClientFullName = client2.FullName,
                SessionId = null,
                WorkoutTitle = "Бассейн (плавание)",
                Rating = 5,
                Comment = "Чистая теплая вода, удобные дорожки и отличная постановка техники.",
                IsApproved = true
            }
        );

        _db.SaveChanges();
    }

    private void UpgradeDatabaseSchema()
    {
        using var transaction = _db.Database.BeginTransaction();
        var hasUsedVisitsColumn = _db.Database.SqlQueryRaw<string>(
            """SELECT name AS "Value" FROM pragma_table_info('Memberships') WHERE name = 'UsedVisits'""").Any();

        if (hasUsedVisitsColumn)
        {
            // Сумма старых счётчиков учитывает занятия, добавленные при продлении.
            _db.Database.ExecuteSqlRaw("ALTER TABLE Memberships RENAME COLUMN UsedVisits TO TotalVisits");
            _db.Database.ExecuteSqlRaw("UPDATE Memberships SET TotalVisits = TotalVisits + RemainingVisits");
        }

        var hasFrozenSince = _db.Database.SqlQueryRaw<string>(
            """SELECT name AS "Value" FROM pragma_table_info('Memberships') WHERE name = 'FrozenSince'""").Any();
        if (!hasFrozenSince)
        {
            _db.Database.ExecuteSqlRaw("ALTER TABLE Memberships ADD COLUMN FrozenSince TEXT NULL");
            // В старой базе дата заморозки неизвестна. Начинаем отсчёт с обновления.
            _db.Database.ExecuteSqlInterpolated(
                $"UPDATE Memberships SET FrozenSince = {DateTime.Today} WHERE IsFrozen = 1");
        }

        // EnsureCreated не добавляет новые индексы в уже существующую базу.
        _db.Database.ExecuteSqlRaw(
            "CREATE UNIQUE INDEX IF NOT EXISTS IX_VisitRecords_SessionId_SeatNumber ON VisitRecords (SessionId, SeatNumber)");
        _db.Database.ExecuteSqlRaw(
            "CREATE UNIQUE INDEX IF NOT EXISTS IX_VisitRecords_SessionId_ClientId ON VisitRecords (SessionId, ClientId)");

        transaction.Commit();
    }

    public void GenerateRealisticWeekSchedule()
    {
        var workouts = _db.WorkoutTypes.ToList();
        var trainers = _db.Trainers.ToList();
        if (!workouts.Any() || !trainers.Any()) return;

        var yoga = workouts.First(w => w.Name.Contains("йога"));
        var volley = workouts.First(w => w.Name.Contains("Волейбол"));
        var func = workouts.First(w => w.Name.Contains("Функциональный"));
        var gym = workouts.First(w => w.Name.Contains("Тренажерный"));
        var pool = workouts.First(w => w.Name.Contains("Бассейн"));

        var tVolley = trainers.FirstOrDefault(t => t.Specialization.Contains("Волейбол")) ?? trainers[0];
        var tYoga = trainers.FirstOrDefault(t => t.Specialization.Contains("йога")) ?? trainers[0];
        var tFunc = trainers.FirstOrDefault(t => t.Specialization.Contains("Функциональный")) ?? trainers[0];
        var tGym = trainers.FirstOrDefault(t => t.Specialization.Contains("Тренажерный")) ?? trainers[0];
        var tPool = trainers.FirstOrDefault(t => t.Specialization.Contains("Бассейн")) ?? trainers[0];

        var existing = _db.Sessions.ToList();

        for (int dayOffset = 0; dayOffset < 7; dayOffset++)
        {
            var date = DateTime.Today.AddDays(dayOffset);
            var dow = date.DayOfWeek;

            if (dow is DayOfWeek.Monday or DayOfWeek.Wednesday or DayOfWeek.Friday or DayOfWeek.Sunday)
                TryAddSlot(existing, yoga, tYoga, date.AddHours(9));
            else
                TryAddSlot(existing, pool, tPool, date.AddHours(9));

            TryAddSlot(existing, gym, tGym, date.AddHours(11));
            if (dow is DayOfWeek.Tuesday or DayOfWeek.Thursday or DayOfWeek.Saturday)
                TryAddSlot(existing, func, tFunc, date.AddHours(11));

            if (dow is DayOfWeek.Monday or DayOfWeek.Wednesday or DayOfWeek.Friday)
                TryAddSlot(existing, pool, tPool, date.AddHours(15));
            if (dow is DayOfWeek.Saturday or DayOfWeek.Sunday)
                TryAddSlot(existing, volley, tVolley, date.AddHours(15));

            if (dow is DayOfWeek.Tuesday or DayOfWeek.Thursday)
                TryAddSlot(existing, yoga, tYoga, date.AddHours(18));
            if (dow is DayOfWeek.Monday or DayOfWeek.Wednesday or DayOfWeek.Friday)
                TryAddSlot(existing, func, tFunc, date.AddHours(18));

            if (dow is DayOfWeek.Monday or DayOfWeek.Wednesday or DayOfWeek.Friday)
                TryAddSlot(existing, volley, tVolley, date.AddHours(19).AddMinutes(30));
            else
                TryAddSlot(existing, gym, tGym, date.AddHours(19).AddMinutes(30));
        }

        _db.SaveChanges();
    }

    private void TryAddSlot(List<TrainingSession> existing, WorkoutType workout, TrainerUser trainer, DateTime start)
    {
        if (start <= DateTime.Now) return;
        if (existing.Any(s => s.WorkoutId == workout.Id && s.StartTime == start)) return;

        var session = new TrainingSession
        {
            WorkoutId = workout.Id,
            TrainerId = trainer.Id,
            TrainerName = trainer.FullName,
            HallId = workout.DefaultHallId,
            StartTime = start
        };
        _db.Sessions.Add(session);
        existing.Add(session);
    }

    public List<UserAccount> GetUsers() => _db.Users.ToList();
    public UserAccount? GetUserById(int id) => _db.Users.FirstOrDefault(u => u.Id == id);
    public List<WorkoutType> GetWorkoutTypes() => _db.WorkoutTypes.Include(w => w.Services).ToList();
    public List<ServiceTariff> GetServices() => _db.Services.Include(s => s.IncludedWorkouts).ToList();
    public List<Hall> GetHalls() => _db.Halls.Include(h => h.Inventory).ToList();

    public List<SessionReview> GetApprovedReviews() =>
        _db.Reviews.Where(r => r.IsApproved).OrderByDescending(r => r.CreatedAt).ToList();

    public List<SessionReview> GetPendingReviews() =>
        _db.Reviews.Where(r => !r.IsApproved).OrderByDescending(r => r.CreatedAt).ToList();

    public List<ClientMembership> GetMemberships() =>
        _db.Memberships.Include(m => m.Service).ThenInclude(s => s.IncludedWorkouts).ToList();

    public List<TrainingSession> GetActiveSessions()
    {
        var now = DateTime.Now;
        var expiredSessions = _db.Sessions
            .Include(s => s.Workout)
            .Include(s => s.Bookings)
            .ToList()
            .Where(s => s.EndTime < now)
            .ToList();

        if (expiredSessions.Any())
        {
            _db.Sessions.RemoveRange(expiredSessions);
            _db.SaveChanges();
        }

        return _db.Sessions
            .Include(s => s.Workout)
            .Include(s => s.Hall).ThenInclude(h => h.Inventory)
            .Include(s => s.Bookings)
            .OrderBy(s => s.StartTime)
            .ToList();
    }

    public UserAccount? Authenticate(string login, string password) =>
        _db.Users.FirstOrDefault(u => u.Login.ToLower() == login.Trim().ToLower() && u.Password == password);

    public ClientUser RegisterClient(string fullName, string login, string password, string phone, string email, DateTime birthDate)
    {
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Заполните ФИО, логин и пароль.");

        if (_db.Users.Any(u => u.Login.ToLower() == login.Trim().ToLower()))
            throw new InvalidOperationException("Пользователь с таким логином уже существует.");

        var client = new ClientUser
        {
            FullName = fullName.Trim(),
            Login = login.Trim(),
            Password = password,
            Phone = phone?.Trim() ?? "",
            Email = email?.Trim() ?? "",
            BirthDate = birthDate == default ? new DateTime(2000, 1, 1) : birthDate
        };
        _db.Clients.Add(client);
        _db.SaveChanges();
        return client;
    }

    public ServiceTariff CreateBaseTariff(string name, int durationDays, int visitsIncluded, List<int> workoutIds)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("Укажите название абонемента.");
        if (workoutIds == null || !workoutIds.Any())
            throw new InvalidOperationException("Выберите хотя бы одно направление.");

        var selectedIds = workoutIds.Distinct().OrderBy(x => x).ToList();

        var existingBase = _db.Services
            .Include(s => s.IncludedWorkouts)
            .Where(s => !s.Name.StartsWith("Уникальный"))
            .ToList()
            .FirstOrDefault(s =>
                s.DurationDays == durationDays &&
                s.VisitsIncluded == visitsIncluded &&
                s.IncludedWorkouts.Select(w => w.Id).OrderBy(x => x).SequenceEqual(selectedIds));

        if (existingBase != null)
            throw new InvalidOperationException($"Базовый тариф с такими параметрами уже существует: «{existingBase.Name}» ({existingBase.BasePrice:N0} ₽).");

        var workouts = _db.WorkoutTypes.Where(w => selectedIds.Contains(w.Id)).ToList();
        decimal discountedPrice = CalculateTariffPrice(workouts.Count, durationDays, visitsIncluded, isBaseTariff: true);

        var tariff = new ServiceTariff
        {
            Name = name.Trim(),
            BasePrice = discountedPrice,
            DurationDays = durationDays,
            VisitsIncluded = visitsIncluded,
            IncludedWorkouts = workouts
        };

        _db.Services.Add(tariff);
        _db.SaveChanges();
        return tariff;
    }

    public void DeleteBaseTariff(int serviceId)
    {
        if (_db.Memberships.Any(m => m.ServiceId == serviceId))
            throw new InvalidOperationException("Нельзя удалить тариф, по которому уже оформлены абонементы клиентов.");

        var service = _db.Services.FirstOrDefault(s => s.Id == serviceId);
        if (service != null)
        {
            _db.Services.Remove(service);
            _db.SaveChanges();
        }
    }

    public void SellMembership(int clientId, int serviceId)
    {
        var client = _db.Clients.FirstOrDefault(c => c.Id == clientId) ?? throw new InvalidOperationException("Клиент не найден.");
        var service = _db.Services.FirstOrDefault(s => s.Id == serviceId) ?? throw new InvalidOperationException("Услуга не найдена.");

        _db.Memberships.Add(new ClientMembership
        {
            ClientId = client.Id,
            ClientFullName = client.FullName,
            ServiceId = service.Id,
            PurchaseDate = DateTime.Today,
            ExpirationDate = DateTime.Today.AddDays(service.DurationDays),
            TotalVisits = service.VisitsIncluded,
            RemainingVisits = service.VisitsIncluded
        });
        _db.SaveChanges();
    }

    public (string TariffName, decimal Price, bool IsExisting) SellCustomOrMatchedMembership(
        int clientId, List<int> workoutIds, int durationDays, int visitsIncluded)
    {
        if (workoutIds == null || !workoutIds.Any())
            throw new InvalidOperationException("Выберите хотя бы одно направление тренировок.");

        var client = _db.Clients.FirstOrDefault(c => c.Id == clientId)
            ?? throw new InvalidOperationException("Клиент не найден.");

        var selectedIds = workoutIds.Distinct().OrderBy(x => x).ToList();
        var allStandardServices = _db.Services
            .Include(s => s.IncludedWorkouts)
            .Where(s => !s.Name.StartsWith("Уникальный"))
            .ToList();

        var matchedService = allStandardServices.FirstOrDefault(s =>
            s.DurationDays == durationDays &&
            s.VisitsIncluded == visitsIncluded &&
            s.IncludedWorkouts.Select(w => w.Id).OrderBy(x => x).SequenceEqual(selectedIds));

        if (matchedService != null)
        {
            _db.Memberships.Add(new ClientMembership
            {
                ClientId = client.Id,
                ClientFullName = client.FullName,
                ServiceId = matchedService.Id,
                PurchaseDate = DateTime.Today,
                ExpirationDate = DateTime.Today.AddDays(matchedService.DurationDays),
                TotalVisits = matchedService.VisitsIncluded,
                RemainingVisits = matchedService.VisitsIncluded
            });
            _db.SaveChanges();
            return (matchedService.Name, matchedService.BasePrice, true);
        }

        decimal durationBonus = durationDays switch
        {
            <= 30 => 0m,
            <= 90 => 600m,
            _ => 1200m
        };
        decimal calculatedPrice = CalculateTariffPrice(selectedIds.Count, durationDays, visitsIncluded, isBaseTariff: false);

        var selectedWorkouts = _db.WorkoutTypes.Where(w => selectedIds.Contains(w.Id)).ToList();
        string uniqueName = $"Уникальный ({string.Join(" + ", selectedWorkouts.Select(w => w.Name.Split(' ')[0]))})";

        var customService = new ServiceTariff
        {
            Name = uniqueName,
            BasePrice = calculatedPrice,
            DurationDays = durationDays,
            VisitsIncluded = visitsIncluded,
            IncludedWorkouts = selectedWorkouts
        };
        _db.Services.Add(customService);
        _db.SaveChanges();

        _db.Memberships.Add(new ClientMembership
        {
            ClientId = client.Id,
            ClientFullName = client.FullName,
            ServiceId = customService.Id,
            PurchaseDate = DateTime.Today,
            ExpirationDate = DateTime.Today.AddDays(durationDays),
            TotalVisits = visitsIncluded,
            RemainingVisits = visitsIncluded
        });
        _db.SaveChanges();

        return (customService.Name, calculatedPrice, false);
    }

    public decimal CalculateTariffPrice(int workoutsCount, int durationDays, int visitsIncluded, bool isBaseTariff)
    {
        if (workoutsCount <= 0 || durationDays <= 0 || visitsIncluded <= 0)
            return 0m;

        decimal durationBonus = durationDays switch
        {
            <= 30 => 0m,
            <= 90 => 600m,
            _ => 1200m
        };

        decimal fullPrice = (visitsIncluded * 260m) + (workoutsCount * 350m) + durationBonus;
        return isBaseTariff ? Math.Round(fullPrice * 0.9m, 0) : fullPrice;
    }

    public void ToggleFreeze(int membershipId)
    {
        var m = _db.Memberships.FirstOrDefault(x => x.Id == membershipId) ?? throw new InvalidOperationException("Абонемент не найден.");
        if (!m.IsFrozen && _db.VisitRecords.Any(v => v.MembershipId == membershipId && v.Status == "Записан"))
            throw new InvalidOperationException("Нельзя заморозить абонемент, пока по нему есть записи на занятия. Сначала отмените их или дождитесь отметки тренера.");

        m.ToggleFreeze();
        _db.SaveChanges();
    }

    public void ToggleBlockMembership(int membershipId, string? reason)
    {
        var m = _db.Memberships.FirstOrDefault(x => x.Id == membershipId) ?? throw new InvalidOperationException("Абонемент не найден.");
        m.IsBlocked = !m.IsBlocked;
        m.BlockReason = m.IsBlocked
            ? (string.IsNullOrWhiteSpace(reason) ? "Передача третьим лицам / нарушение правил" : reason.Trim())
            : null;
        _db.SaveChanges();
    }

    public void ExtendMembershipCustom(int membershipId, int extraMonths, int extraVisits)
    {
        if (extraMonths <= 0 && extraVisits <= 0)
            throw new InvalidOperationException("Укажите количество месяцев или дополнительных посещений.");

        using var transaction = _db.Database.BeginTransaction();
        var m = _db.Memberships.FirstOrDefault(x => x.Id == membershipId)
            ?? throw new InvalidOperationException("Абонемент не найден.");
        m.Extend(extraMonths, extraVisits);
        _db.SaveChanges();
        transaction.Commit();
    }

    public void BookSeat(int clientId, int sessionId, int seatNumber)
    {
        var session = _db.Sessions
            .Include(s => s.Hall)
            .Include(s => s.Workout)
            .Include(s => s.Bookings)
            .FirstOrDefault(s => s.Id == sessionId) ?? throw new InvalidOperationException("Сеанс не найден.");

        if (seatNumber < 1 || seatNumber > session.Hall.Capacity)
            throw new InvalidOperationException("Некорректный номер места.");
        if (session.Bookings.Any(b => b.SeatNumber == seatNumber))
            throw new InvalidOperationException($"Место №{seatNumber} уже занято.");
        if (session.Bookings.Any(b => b.ClientId == clientId))
            throw new InvalidOperationException("Вы уже записаны на этот сеанс.");

        var validMembership = _db.Memberships
            .Include(m => m.Service).ThenInclude(s => s.IncludedWorkouts)
            .Where(m => m.ClientId == clientId)
            .ToList()
            .FirstOrDefault(m => !m.IsBlocked && !m.IsFrozen && !m.IsExpired && m.RemainingVisits > 0 &&
                                 m.Service.IncludedWorkouts.Any(w => w.Id == session.WorkoutId));

        if (validMembership == null)
            throw new InvalidOperationException($"Нет подходящего активного абонемента для направления «{session.Workout.Name}».");

        var booking = new VisitRecord
        {
            SessionId = session.Id,
            MembershipId = validMembership.Id,
            ClientId = clientId,
            ClientFullName = validMembership.ClientFullName,
            SeatNumber = seatNumber,
            Status = "Записан"
        };
        session.Bookings.Add(booking);
        try
        {
            _db.SaveChanges();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
        {
            // SQLITE_CONSTRAINT_UNIQUE: другая бронь сохранилась после наших проверок.
            session.Bookings.Remove(booking);
            _db.Entry(booking).State = EntityState.Detached;
            var alreadyBooked = _db.VisitRecords.Any(v => v.SessionId == sessionId && v.ClientId == clientId);
            throw new InvalidOperationException(alreadyBooked
                ? "Вы уже записаны на этот сеанс."
                : $"Место №{seatNumber} уже занято.", ex);
        }
    }

    public void CancelSeatBooking(int sessionId, int seatNumber, UserAccount requester)
    {
        var session = _db.Sessions.Include(s => s.Bookings).FirstOrDefault(s => s.Id == sessionId)
            ?? throw new InvalidOperationException("Сеанс не найден.");
        var booking = session.Bookings.FirstOrDefault(b => b.SeatNumber == seatNumber)
            ?? throw new InvalidOperationException("Бронь на данное место не найдена.");

        if (requester is ClientUser && booking.ClientId != requester.Id)
            throw new InvalidOperationException("Вы можете отменять только свою бронь.");

        if (booking.Status != "Записан")
            throw new InvalidOperationException("Нельзя отменить запись, по которой уже закрыта ведомость.");

        session.Bookings.Remove(booking);
        _db.SaveChanges();
    }

    public void MarkAttendance(int sessionId, int seatNumber, bool isPresent)
    {
        using var transaction = _db.Database.BeginTransaction();
        var session = _db.Sessions.Include(s => s.Bookings).FirstOrDefault(s => s.Id == sessionId)
            ?? throw new InvalidOperationException("Сеанс не найден.");
        var record = session.Bookings.FirstOrDefault(b => b.SeatNumber == seatNumber)
            ?? throw new InvalidOperationException("Запись на указанное место не найдена.");

        if (record.Status == "Присутствовал")
            throw new InvalidOperationException("Посещение уже отмечено.");

        if (isPresent)
        {
            var membership = _db.Memberships.FirstOrDefault(m => m.Id == record.MembershipId);
            membership?.DeductVisit();
            record.Status = "Присутствовал";
        }
        else
        {
            record.Status = "Не явился";
        }
        _db.SaveChanges();
        transaction.Commit();
    }

    public void AddReviewForModeration(int clientId, string workoutTitle, int rating, string comment)
    {
        var user = _db.Users.FirstOrDefault(u => u.Id == clientId) ?? throw new InvalidOperationException("Пользователь не найден.");

        _db.Reviews.Add(new SessionReview
        {
            ClientId = user.Id,
            ClientFullName = user.FullName,
            SessionId = null,
            WorkoutTitle = workoutTitle,
            Rating = Math.Clamp(rating, 1, 5),
            Comment = string.IsNullOrWhiteSpace(comment) ? "Без комментария" : comment.Trim(),
            IsApproved = false
        });
        _db.SaveChanges();
    }

    public void ApproveReview(int reviewId)
    {
        var rev = _db.Reviews.FirstOrDefault(r => r.Id == reviewId);
        if (rev != null)
        {
            rev.IsApproved = true;
            _db.SaveChanges();
        }
    }

    public void DeleteReview(int reviewId)
    {
        var rev = _db.Reviews.FirstOrDefault(r => r.Id == reviewId);
        if (rev != null)
        {
            _db.Reviews.Remove(rev);
            _db.SaveChanges();
        }
    }

    public void AddHall(string name, string description, int rows, int seatsPerRow, string inventoryName, int inventoryQty)
    {
        var hall = new Hall
        {
            Name = name.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? "Тренировочный зал фитнес-клуба" : description.Trim(),
            Rows = rows,
            SeatsPerRow = seatsPerRow
        };
        if (!string.IsNullOrWhiteSpace(inventoryName) && inventoryQty > 0)
        {
            hall.Inventory.Add(new InventoryItem { Name = inventoryName.Trim(), Quantity = inventoryQty });
        }
        _db.Halls.Add(hall);
        _db.SaveChanges();
    }

    public void AddSessionForWorkout(int workoutId, int trainerId, DateTime startTime)
    {
        var workout = _db.WorkoutTypes.FirstOrDefault(w => w.Id == workoutId) ?? throw new InvalidOperationException("Направление не найдено.");
        var trainer = _db.Trainers.FirstOrDefault(t => t.Id == trainerId) ?? throw new InvalidOperationException("Тренер не найден.");

        int hallId = workout.DefaultHallId > 0 ? workout.DefaultHallId : _db.Halls.First().Id;

        _db.Sessions.Add(new TrainingSession
        {
            WorkoutId = workout.Id,
            TrainerId = trainer.Id,
            TrainerName = trainer.FullName,
            HallId = hallId,
            StartTime = startTime == default ? DateTime.Now.AddHours(4) : startTime
        });
        _db.SaveChanges();
    }

    public void DeleteSession(int sessionId)
    {
        var session = _db.Sessions.Include(s => s.Bookings).FirstOrDefault(s => s.Id == sessionId);
        if (session != null)
        {
            _db.Sessions.Remove(session);
            _db.SaveChanges();
        }
    }
}