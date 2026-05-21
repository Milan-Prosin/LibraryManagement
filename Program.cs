// ============================================================
//  LibraryManagement — Система управління бібліотекою
//  C# 12 / .NET 8
//  Курсова робота з дисципліни «ООП C#»
//  Кафедра інженерії програмного забезпечення, ДУІКТ
// ============================================================

using LibraryManagement.Models;
using LibraryManagement.Services;

// ─── Ініціалізація бібліотеки (Facade) ──────────────────────
var library = new Library();

// ═══════════════════════════════════════════════════════════
//  БЛОК 1: ДОДАВАННЯ КНИГ
// ═══════════════════════════════════════════════════════════
Console.WriteLine("=== ДОДАВАННЯ КНИГ ===");

library.AddBook(new Book
{
    Title  = "Чистий код",
    Author = "Роберт Мартін",
    ISBN   = "978-0-13-235088-4",
    Year   = 2008,
    Genre  = "Програмування"
});

library.AddBook(new Book
{
    Title  = "Досконалий код",
    Author = "Стів Макконнелл",
    ISBN   = "978-0-7356-1967-8",
    Year   = 2004,
    Genre  = "Програмування"
});

library.AddBook(new Book
{
    Title  = "Патерни проєктування",
    Author = "Банда чотирьох",
    ISBN   = "978-0-201-63361-0",
    Year   = 1994,
    Genre  = "Архітектура ПЗ"
});

library.AddBook(new Book
{
    Title  = "CLR via C#",
    Author = "Джеффрі Ріхтер",
    ISBN   = "978-0-7356-6745-7",
    Year   = 2012,
    Genre  = "Програмування"
});

library.AddBook(new Book
{
    Title  = "Рефакторинг",
    Author = "Мартін Фаулер",
    ISBN   = "978-0-13-468599-1",
    Year   = 1999,
    Genre  = "Програмування"
});

// ═══════════════════════════════════════════════════════════
//  БЛОК 2: РЕЄСТРАЦІЯ ЧИТАЧІВ
// ═══════════════════════════════════════════════════════════
Console.WriteLine("\n=== РЕЄСТРАЦІЯ ЧИТАЧІВ ===");

library.RegisterReader(new Reader
{
    FirstName  = "Іван",
    LastName   = "Петренко",
    Email      = "ivan.petrenko@email.com",
    ReaderCard = "RC-001"
});

library.RegisterReader(new Reader
{
    FirstName  = "Олена",
    LastName   = "Коваленко",
    Email      = "olena.kovalenko@email.com",
    ReaderCard = "RC-002"
});

library.RegisterReader(new Reader
{
    FirstName  = "Михайло",
    LastName   = "Сидоренко",
    Email      = "mykhailo.sydorenko@email.com",
    ReaderCard = "RC-003"
});

// ═══════════════════════════════════════════════════════════
//  БЛОК 3: ДЕМОНСТРАЦІЯ ПОЛІМОРФІЗМУ
//  Масив базового типу Person — різна реалізація GetInfo()
// ═══════════════════════════════════════════════════════════
Console.WriteLine("\n=== ПЕРСОНАЛ (ПОЛІМОРФІЗМ) ===");

// Librarian успадковує Person → GetInfo() поліморфний
var librarian = new Librarian
{
    FirstName = "Наталія",
    LastName  = "Бондаренко",
    Email     = "nataliia.bondarenko@lib.ua",
    Position  = "Старший бібліотекар",
    HireDate  = new DateTime(2018, 9, 1)
};
Console.WriteLine(librarian.GetInfo());

// Демонстрація через масив Person[]
Person[] people =
[
    new Reader    { FirstName = "Іван",    LastName = "Петренко",
                    ReaderCard = "RC-001" },
    new Reader    { FirstName = "Олена",   LastName = "Коваленко",
                    ReaderCard = "RC-002" },
    new Librarian { FirstName = "Наталія", LastName = "Бондаренко",
                    Position  = "Старший бібліотекар" }
];

Console.WriteLine("\n--- Поліморфний виклик GetInfo() через Person[] ---");
foreach (var p in people)
    Console.WriteLine(p.GetInfo());

// ═══════════════════════════════════════════════════════════
//  БЛОК 4: ВИДАЧА КНИГ
//  bookId: 1-5 (книги), readerId: 6-8 (читачі)
//  _nextId після 5 книг = 6; після 3 читачів = 9
// ═══════════════════════════════════════════════════════════
Console.WriteLine("\n=== ВИДАЧА КНИГ ===");

// TC-04: нормальна видача
var record1 = library.BorrowBook(bookId: 1, readerId: 6);          // Чистий код → Петренко
var record2 = library.BorrowBook(bookId: 2, readerId: 6);          // Досконалий → Петренко
var record3 = library.BorrowBook(bookId: 3, readerId: 7);          // Патерни → Коваленко
var record4 = library.BorrowBook(bookId: 5, readerId: 8);          // Рефакторинг → Сидоренко

// TC-07: спроба видати вже видану книгу → Exception
Console.WriteLine("\n--- Спроба видати вже видану книгу ---");
try
{
    library.BorrowBook(bookId: 1, readerId: 7); // Чистий код вже у Петренка
}
catch (Exception ex)
{
    Console.WriteLine($"[!] Помилка: {ex.Message}");
}

// TC-05: неіснуючий bookId → Exception
Console.WriteLine("\n--- Спроба видати неіснуючу книгу ---");
try
{
    library.BorrowBook(bookId: 999, readerId: 6);
}
catch (Exception ex)
{
    Console.WriteLine($"[!] Помилка: {ex.Message}");
}

// TC-06: неіснуючий readerId → Exception
Console.WriteLine("\n--- Спроба видати книгу неіснуючому читачу ---");
try
{
    library.BorrowBook(bookId: 4, readerId: 999);
}
catch (Exception ex)
{
    Console.WriteLine($"[!] Помилка: {ex.Message}");
}

// ═══════════════════════════════════════════════════════════
//  БЛОК 5: ПОВЕРНЕННЯ КНИГИ
// ═══════════════════════════════════════════════════════════
Console.WriteLine("\n=== ПОВЕРНЕННЯ ===");

// TC-08: нормальне повернення
library.ReturnBook(record1.Id);  // «Чистий код» від Петренка

// TC-09: повторне повернення → Exception
Console.WriteLine("\n--- Спроба повторного повернення ---");
try
{
    library.ReturnBook(record1.Id);
}
catch (Exception ex)
{
    Console.WriteLine($"[!] Помилка: {ex.Message}");
}

// ═══════════════════════════════════════════════════════════
//  БЛОК 6: ПОШУК (LINQ, case-insensitive)
// ═══════════════════════════════════════════════════════════
Console.WriteLine("\n=== ПОШУК ЗА АВТОРОМ «Мартін» ===");
// TC-10: hit; TC-12: case-insensitive
var byAuthor = library.SearchByAuthor("Мартін").ToList();
if (byAuthor.Count == 0)
    Console.WriteLine("  Нічого не знайдено.");
else
    foreach (var b in byAuthor)
        Console.WriteLine($"  {b.GetInfo()}");

Console.WriteLine("\n=== ПОШУК ЗА ЖАНРОМ «Архітектура» ===");
foreach (var b in library.SearchByGenre("Архітектура"))
    Console.WriteLine($"  {b.GetInfo()}");

Console.WriteLine("\n=== ПОШУК ЗА НАЗВОЮ «код» ===");
foreach (var b in library.SearchByTitle("код"))
    Console.WriteLine($"  {b.GetInfo()}");

// TC-11: miss
Console.WriteLine("\n=== ПОШУК ЗА АВТОРОМ «Невідомий» (очікується порожній список) ===");
var miss = library.SearchByAuthor("Невідомий").ToList();
Console.WriteLine(miss.Count == 0 ? "  Нічого не знайдено." : "  [помилка тесту]");

// ═══════════════════════════════════════════════════════════
//  БЛОК 7: АКТИВНІ ТА ПРОСТРОЧЕНІ ВИДАЧІ
// ═══════════════════════════════════════════════════════════
Console.WriteLine("\n=== АКТИВНІ ВИДАЧІ ===");
foreach (var r in library.GetActiveRecords())
    Console.WriteLine($"  [{r.Id}] «{r.Book.Title}» → {r.Reader.FullName}" +
                      $" | до {r.DueDate:dd.MM.yyyy}");

// TC-15: IsOverdue — штучно прострочений запис
Console.WriteLine("\n--- Перевірка IsOverdue ---");
var overdueRecord = new BorrowRecord
{
    Id         = 99,
    Book       = new Book { Title = "Тестова книга", IsAvailable = false },
    Reader     = new Reader { FirstName = "Тест", LastName = "Читач" },
    BorrowDate = DateTime.Now.AddDays(-30),
    DueDate    = DateTime.Now.AddDays(-5),   // строк минув 5 днів тому
    ReturnDate = null
};
Console.WriteLine($"  IsOverdue = {overdueRecord.IsOverdue}  (очікується True)");

Console.WriteLine("\n=== ПРОСТРОЧЕНІ ВИДАЧІ (з поточних) ===");
var overdue = library.GetOverdueRecords().ToList();
Console.WriteLine(overdue.Count == 0
    ? "  Прострочених видач немає."
    : string.Join("\n", overdue.Select(r =>
        $"  [{r.Id}] «{r.Book.Title}» | {r.Reader.FullName}")));

// ═══════════════════════════════════════════════════════════
//  БЛОК 8: АКТИВНІ ВИДАЧІ КОНКРЕТНОГО ЧИТАЧА
// ═══════════════════════════════════════════════════════════
Console.WriteLine("\n=== АКТИВНІ ВИДАЧІ ЧИТАЧА «Іван Петренко» ===");
// TC-14: ActiveBorrows — Петренко має 1 активну видачу (Чистий код повернено)
foreach (var r in library.GetReaderHistory(readerId: 6))
    Console.WriteLine($"  [{r.Id}] «{r.Book.Title}» | Повернено: " +
                      $"{(r.ReturnDate.HasValue ? r.ReturnDate.Value.ToString("dd.MM.yyyy") : "ні")}");

// ═══════════════════════════════════════════════════════════
//  БЛОК 9: СТАТИСТИКА (TC-16)
// ═══════════════════════════════════════════════════════════
Console.WriteLine();
library.PrintStats();

// ═══════════════════════════════════════════════════════════
//  БЛОК 10: ДОСТУПНІ КНИГИ
// ═══════════════════════════════════════════════════════════
Console.WriteLine("\n=== ДОСТУПНІ КНИГИ ===");
foreach (var b in library.GetAvailableBooks())
    Console.WriteLine($"  {b.GetInfo()}");

Console.WriteLine("\n=== ПРОГРАМУ ЗАВЕРШЕНО ===");
