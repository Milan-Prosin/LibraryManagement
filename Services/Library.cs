using LibraryManagement.Models;

namespace LibraryManagement.Services;

/// <summary>
/// Клас-фасад (Facade pattern). Надає простий публічний API до складної
/// підсистеми взаємопов'язаних об'єктів: книг, читачів та записів видач.
/// Відповідає за всю бізнес-логіку системи.
/// </summary>
public class Library
{
    // ─── Три інкапсульовані колекції — недоступні ззовні ───────────────────
    private readonly List<Book>         _books   = new();
    private readonly List<Reader>       _readers = new();
    private readonly List<BorrowRecord> _records = new();

    // Лічильник для унікальних Id — об'єднаний для всіх сутностей
    private int _nextId = 1;

    // ═══════════════════════════════════════════════════════════════════════
    //  МЕТОДИ ДОДАВАННЯ
    // ═══════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Додає книгу до каталогу бібліотеки, присвоює унікальний Id.
    /// </summary>
    public void AddBook(Book book)
    {
        book.Id = _nextId++;   // пост-інкремент: спочатку присвоюємо, потім ++
        _books.Add(book);
        Console.WriteLine($"[+] Книга додана: {book.GetInfo()}");
    }

    /// <summary>
    /// Реєструє читача у системі, присвоює унікальний Id.
    /// </summary>
    public void RegisterReader(Reader reader)
    {
        reader.Id = _nextId++;
        _readers.Add(reader);
        Console.WriteLine($"[+] Читач: {reader.GetInfo()}");
    }

    // ═══════════════════════════════════════════════════════════════════════
    //  ОСНОВНІ БІЗНЕС-ОПЕРАЦІЇ
    // ═══════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Видає книгу читачу на задану кількість днів (за замовчуванням 14).
    /// Виконує три бізнес-перевірки: існування книги, читача, доступності.
    /// </summary>
    /// <param name="bookId">Id книги у каталозі</param>
    /// <param name="readerId">Id зареєстрованого читача</param>
    /// <param name="days">Тривалість видачі у днях (за замовчуванням 14)</param>
    /// <returns>Запис видачі BorrowRecord</returns>
    /// <exception cref="Exception">Якщо книгу або читача не знайдено, або книга недоступна</exception>
    public BorrowRecord BorrowBook(int bookId, int readerId, int days = 14)
    {
        // ?? throw — null-coalescing з throw (C# 7+): лаконічна перевірка існування
        var book = _books.FirstOrDefault(b => b.Id == bookId)
            ?? throw new Exception($"Книгу Id={bookId} не знайдено.");

        var reader = _readers.FirstOrDefault(r => r.Id == readerId)
            ?? throw new Exception($"Читача Id={readerId} не знайдено.");

        if (!book.IsAvailable)
            throw new Exception($"Книга '{book.Title}' вже видана.");

        book.IsAvailable = false;

        var record = new BorrowRecord
        {
            Id         = _nextId++,
            Book       = book,
            Reader     = reader,
            BorrowDate = DateTime.Now,
            DueDate    = DateTime.Now.AddDays(days)
        };

        _records.Add(record);
        reader.BorrowHistory.Add(record);

        Console.WriteLine($"[✓] «{book.Title}» → {reader.FullName}" +
                          $" | до {record.DueDate:dd.MM.yyyy}");
        return record;
    }

    /// <summary>
    /// Приймає повернення книги. Оновлює ReturnDate та IsAvailable.
    /// </summary>
    /// <param name="recordId">Id запису видачі</param>
    /// <exception cref="Exception">Якщо запис не знайдено або книга вже повернена</exception>
    public void ReturnBook(int recordId)
    {
        var record = _records.FirstOrDefault(r => r.Id == recordId)
            ?? throw new Exception($"Запис Id={recordId} не знайдено.");

        if (record.ReturnDate != null)
            throw new Exception("Книга вже повернена раніше.");

        record.ReturnDate       = DateTime.Now;
        record.Book.IsAvailable = true;

        Console.WriteLine($"[✓] Повернено: «{record.Book.Title}»" +
                          $" від {record.Reader.FullName}");
    }

    // ═══════════════════════════════════════════════════════════════════════
    //  МЕТОДИ ОТРИМАННЯ ДАНИХ
    // ═══════════════════════════════════════════════════════════════════════

    /// <summary>Повертає всі книги каталогу (ледачий IEnumerable).</summary>
    public IEnumerable<Book> GetAllBooks() => _books;

    /// <summary>Повертає лише доступні книги (IsAvailable = true).</summary>
    public IEnumerable<Book> GetAvailableBooks() =>
        _books.Where(b => b.IsAvailable);

    // ═══════════════════════════════════════════════════════════════════════
    //  ПОШУКОВІ LINQ-МЕТОДИ (case-insensitive)
    // ═══════════════════════════════════════════════════════════════════════

    /// <summary>Пошук книг за назвою без урахування регістру.</summary>
    public IEnumerable<Book> SearchByTitle(string query) =>
        _books.Where(b => b.Title.Contains(query, StringComparison.OrdinalIgnoreCase));

    /// <summary>Пошук книг за автором без урахування регістру.</summary>
    public IEnumerable<Book> SearchByAuthor(string query) =>
        _books.Where(b => b.Author.Contains(query, StringComparison.OrdinalIgnoreCase));

    /// <summary>Пошук книг за жанром без урахування регістру.</summary>
    public IEnumerable<Book> SearchByGenre(string query) =>
        _books.Where(b => b.Genre.Contains(query, StringComparison.OrdinalIgnoreCase));

    // ═══════════════════════════════════════════════════════════════════════
    //  МЕТОДИ ЧИТАЧІВ ТА ЗАПИСІВ
    // ═══════════════════════════════════════════════════════════════════════

    /// <summary>Повертає всіх зареєстрованих читачів.</summary>
    public IEnumerable<Reader> GetAllReaders() => _readers;

    /// <summary>Повертає активні видачі (ReturnDate == null).</summary>
    public IEnumerable<BorrowRecord> GetActiveRecords() =>
        _records.Where(r => r.ReturnDate == null);

    /// <summary>Повертає прострочені видачі (IsOverdue = true).</summary>
    public IEnumerable<BorrowRecord> GetOverdueRecords() =>
        _records.Where(r => r.IsOverdue);

    /// <summary>Повна хронологія видач конкретного читача.</summary>
    public IEnumerable<BorrowRecord> GetReaderHistory(int readerId) =>
        _records.Where(r => r.Reader.Id == readerId);

    // ═══════════════════════════════════════════════════════════════════════
    //  СТАТИСТИКА
    // ═══════════════════════════════════════════════════════════════════════

    /// <summary>Виводить зведену статистику бібліотеки у консоль.</summary>
    public void PrintStats()
    {
        Console.WriteLine("╔══════════════════════════════════════╗");
        Console.WriteLine("║      СТАТИСТИКА БІБЛІОТЕКИ           ║");
        Console.WriteLine("╠══════════════════════════════════════╣");
        Console.WriteLine($"║  Всього книг:     {_books.Count,-19}║");
        Console.WriteLine($"║  Доступних:       {_books.Count(b => b.IsAvailable),-19}║");
        Console.WriteLine($"║  Виданих:         {_books.Count(b => !b.IsAvailable),-19}║");
        Console.WriteLine($"║  Читачів:         {_readers.Count,-19}║");
        Console.WriteLine($"║  Активних видач:  {_records.Count(r => r.ReturnDate == null),-19}║");
        Console.WriteLine($"║  Прострочених:    {_records.Count(r => r.IsOverdue),-19}║");
        Console.WriteLine("╚══════════════════════════════════════╝");
    }
}
