namespace FitnessClubWeb.Models;

public enum UserRole
{
    Client,
    Trainer,
    Administrator
}

/// <summary>
/// Базовый абстрактный класс «Пользователь» (инкапсулирует общие атрибуты).
/// </summary>
public abstract class UserAccount
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public abstract UserRole Role { get; }
    public abstract string RoleDisplayName { get; }
}

public class ClientUser : UserAccount
{
    public DateTime BirthDate { get; set; }
    public override UserRole Role => UserRole.Client;
    public override string RoleDisplayName => "Клиент";
}

public class TrainerUser : UserAccount
{
    public string Specialization { get; set; } = string.Empty;
    public int ExperienceYears { get; set; }
    public override UserRole Role => UserRole.Trainer;
    public override string RoleDisplayName => "Тренер";
}

public class AdministratorUser : UserAccount
{
    public string Position { get; set; } = "Старший администратор";
    public override UserRole Role => UserRole.Administrator;
    public override string RoleDisplayName => "Администратор";
}