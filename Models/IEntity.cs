namespace LibraryManagement.Models;

/// <summary>
/// Базовий контракт для всіх ідентифікованих сутностей системи.
/// </summary>
public interface IEntity
{
    int    Id      { get; set; }
    string GetInfo();
}
