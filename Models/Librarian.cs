namespace LibraryManagement.Models;

public class Librarian : Person
{
    public string   Position { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }

    public override string GetInfo() =>
        $"Бібліотекар: {FullName} | {Position}";
}
