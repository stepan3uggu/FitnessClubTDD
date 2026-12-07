using FitnessClubWeb.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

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
        // Наследование пользователей в одной таблице (TPH)
        modelBuilder.Entity<UserAccount>()
            .HasDiscriminator<string>("UserType")
            .HasValue<ClientUser>("Client")
            .HasValue<TrainerUser>("Trainer")
            .HasValue<AdministratorUser>("Administrator");

        // Связь Услуга <-> Тип занятия
        modelBuilder.Entity<ServiceTariff>()
            .HasMany(s => s.IncludedWorkouts)
            .WithMany(w => w.Services);

        // Связь Абонемент -> 1 Услуга
        modelBuilder.Entity<ClientMembership>()
            .HasOne(m => m.Service)
            .WithMany()
            .HasForeignKey(m => m.ServiceId);
    }
}