namespace LibraryManagement.Models;

public class Reader : Person
{
    /// <summary>Унікальний номер читацького квитка формату RC-NNN</summary>
    public string ReaderCard { get; set; } = string.Empty;

    /// <summary>Повна хронологія видач (включно з поверненими)</summary>
    public List<BorrowRecord> BorrowHistory { get; set; } = new();

    /// <summary>Кількість книг на руках зараз (LINQ, без збереження)</summary>
    public int ActiveBorrows =>
        BorrowHistory.Count(r => r.ReturnDate == null);

    public override string GetInfo() =>
        $"Читач: {FullName} | Карта: {ReaderCard} | Активних: {ActiveBorrows}";
}
