namespace LibraryManagement.Models;

public class Book : IEntity
{
    public int    Id          { get; set; }
    public string Title       { get; set; } = string.Empty;
    public string Author      { get; set; } = string.Empty;
    public string ISBN        { get; set; } = string.Empty;
    public int    Year        { get; set; }
    public bool   IsAvailable { get; set; } = true;
    public string Genre       { get; set; } = string.Empty;

    public string GetInfo() =>
        $"{Title} | {Author} | {Year} | " +
        $"{(IsAvailable ? "Доступна" : "Видана")}";
}
