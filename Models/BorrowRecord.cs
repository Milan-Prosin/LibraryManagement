namespace LibraryManagement.Models;

public class BorrowRecord
{
    public int       Id         { get; set; }
    public Book      Book       { get; set; } = null!; // встановл. в Library
    public Reader    Reader     { get; set; } = null!; // встановл. в Library
    public DateTime  BorrowDate { get; set; }
    public DateTime  DueDate    { get; set; }
    public DateTime? ReturnDate { get; set; }  // null = книга не повернена

    /// <summary>Прострочена: не повернена І строк минув.</summary>
    public bool IsOverdue =>
        ReturnDate == null && DateTime.Now > DueDate;
}
