using FitnessClubWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessClubWeb.Services;

public class FitnessClubDbContext : DbContext
{
    public FitnessClubDbContext(DbContextOptions<FitnessClubDbContext> options) : base(options) { }

    public DbSet<UserAccount> Users => Set<UserAccount>();
    public DbSet<ClientUser> Clients => Set<ClientUser>();
    public DbSet<TrainerUser> Trainers => Set<TrainerUser>();
    public DbSet<AdministratorUser> Administrators => Set<AdministratorUser>();

    public DbSet<Hall> Halls => Set<Hall>();
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<WorkoutType> WorkoutTypes => Set<WorkoutType>();
    public DbSet<ServiceTariff> Services => Set<ServiceTariff>();
    public DbSet<ClientMembership> Memberships => Set<ClientMembership>();
    public DbSet<TrainingSession> Sessions => Set<TrainingSession>();
    public DbSet<VisitRecord> VisitRecords => Set<VisitRecord>();
    public DbSet<SessionReview> Reviews => Set<SessionReview>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 1. НАСЛЕДОВАНИЕ (Тренер ──▷ Пользователь, Клиент ──▷ Пользователь)
        // Стратегия TPH (Table-Per-Hierarchy): все роли в одной таблице Users
        modelBuilder.Entity<UserAccount>()
            .HasDiscriminator<string>("UserType")
            .HasValue<ClientUser>("Client")
            .HasValue<TrainerUser>("Trainer")
            .HasValue<AdministratorUser>("Administrator");

        // 2. АССОЦИАЦИЯ: Услуга (0..*) ──> ТипЗанятия (1..*) ["распространяется на"]
        modelBuilder.Entity<ServiceTariff>()
            .HasMany(s => s.IncludedWorkouts)
            .WithMany(w => w.Services);

        // 3. КОМПОЗИЦИЯ: Зал (1) ◆── Инвентарь (0..*) ["закреплен за"]
        // DeleteBehavior.Cascade означает, что инвентарь не существует без зала
        modelBuilder.Entity<Hall>()
            .HasMany(h => h.Inventory)
            .WithOne()
            .OnDelete(DeleteBehavior.Cascade);

        // 4. АССОЦИАЦИЯ: СеансРасписания (0..*) ──> ТипЗанятия (1) ["определяет вид"]
        modelBuilder.Entity<TrainingSession>()
            .HasOne(s => s.Workout)
            .WithMany()
            .HasForeignKey(s => s.WorkoutId)
            .OnDelete(DeleteBehavior.Restrict);

        // 5. АССОЦИАЦИЯ: СеансРасписания (0..*) ──> Тренер (1) ["проводит"]
        modelBuilder.Entity<TrainingSession>()
            .HasOne<TrainerUser>()
            .WithMany()
            .HasForeignKey(s => s.TrainerId)
            .OnDelete(DeleteBehavior.Restrict);

        // 6. АССОЦИАЦИЯ: СеансРасписания (0..*) ──> Зал (1) ["проходит в"]
        modelBuilder.Entity<TrainingSession>()
            .HasOne(s => s.Hall)
            .WithMany()
            .HasForeignKey(s => s.HallId)
            .OnDelete(DeleteBehavior.Restrict);

        // 7. АССОЦИАЦИЯ: Абонемент (0..*) ──> Услуга (1) ["оформлен на"]
        modelBuilder.Entity<ClientMembership>()
            .HasOne(m => m.Service)
            .WithMany()
            .HasForeignKey(m => m.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        // 8. АССОЦИАЦИЯ: Абонемент (0..*) ──> Клиент (1) ["приобретает"]
        modelBuilder.Entity<ClientMembership>()
            .HasOne<ClientUser>()
            .WithMany()
            .HasForeignKey(m => m.ClientId)
            .OnDelete(DeleteBehavior.Cascade);

        // 9. АССОЦИАЦИЯ: Отзыв (0..*) ──> СеансРасписания (1) ["оценивает"]
        modelBuilder.Entity<SessionReview>()
            .HasOne<TrainingSession>()
            .WithMany()
            .HasForeignKey(r => r.SessionId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        // 10. АССОЦИАЦИЯ: Отзыв (0..*) ──> Клиент (1) ["оставляет"]
        modelBuilder.Entity<SessionReview>()
            .HasOne<ClientUser>()
            .WithMany()
            .HasForeignKey(r => r.ClientId)
            .OnDelete(DeleteBehavior.Cascade);

        // 11. АССОЦИАЦИЯ: Посещение (0..*) ──> СеансРасписания (1) ["включает"]
        modelBuilder.Entity<TrainingSession>()
            .HasMany(s => s.Bookings)
            .WithOne()
            .HasForeignKey(v => v.SessionId)
            .OnDelete(DeleteBehavior.Cascade);

        // 12. АССОЦИАЦИЯ: Посещение (0..*) ──> Абонемент (1) ["списывает с"]
        modelBuilder.Entity<VisitRecord>()
            .HasOne<ClientMembership>()
            .WithMany()
            .HasForeignKey(v => v.MembershipId)
            .OnDelete(DeleteBehavior.Restrict);

        // 13. АССОЦИАЦИЯ: Посещение (0..*) ──> Клиент (1) ["совершает"]
        modelBuilder.Entity<VisitRecord>()
            .HasOne<ClientUser>()
            .WithMany()
            .HasForeignKey(v => v.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        // В пределах одного сеанса каждое место и каждый клиент встречаются только один раз.
        modelBuilder.Entity<VisitRecord>()
            .HasIndex(v => new { v.SessionId, v.SeatNumber })
            .IsUnique();

        modelBuilder.Entity<VisitRecord>()
            .HasIndex(v => new { v.SessionId, v.ClientId })
            .IsUnique();
    }
}