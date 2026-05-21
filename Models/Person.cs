namespace LibraryManagement.Models;

/// <summary>Абстрактна модель особи. Успадковується Reader та Librarian.</summary>
public abstract class Person : IEntity
{
    public int    Id        { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName  { get; set; } = string.Empty;
    public string Email     { get; set; } = string.Empty;

    /// <summary>Обчислюється щоразу, не зберігається у полі.</summary>
    public string FullName => $"{FirstName} {LastName}";

    /// <summary>Кожен підклас ЗОБОВ'ЯЗАНИЙ надати реалізацію.</summary>
    public abstract string GetInfo();
}
