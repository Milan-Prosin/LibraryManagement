# LibraryManagement — Система управління бібліотекою

Курсова робота з дисципліни **«Об'єктно-орієнтоване програмування C#»**  
Кафедра інженерії програмного забезпечення, ДУІКТ  
C# 12 / .NET 8

---

## Структура проєкту

```
LibraryManagement/
├── Models/
│   ├── IEntity.cs         — інтерфейс-контракт (Id + GetInfo)
│   ├── Person.cs          — абстрактний клас (спільна база)
│   ├── Book.cs            — модель книги
│   ├── Reader.cs          — читач (Reader : Person)
│   ├── Librarian.cs       — бібліотекар (Librarian : Person)
│   └── BorrowRecord.cs    — запис видачі (асоціативна сутність)
├── Services/
│   └── Library.cs         — бізнес-логіка (патерн Facade)
├── Program.cs             — точка входу (top-level statements)
├── LibraryManagement.csproj
└── README.md
```

## Запуск

```bash
# Перевірити версію .NET SDK (потрібна 8.x.x)
dotnet --version

# Запустити
dotnet run

# Зібрати
dotnet build

# Self-contained exe для Windows
dotnet publish -c Release -r win-x64 --self-contained
```

## Реалізовані концепції ООП

| Принцип       | Реалізація                                              |
|---------------|---------------------------------------------------------|
| Інкапсуляція  | `private readonly` колекції у Library                  |
| Успадкування  | Reader : Person, Librarian : Person                    |
| Поліморфізм   | `override GetInfo()` у Reader та Librarian             |
| Абстракція    | `interface IEntity`, `abstract class Person`           |

## Системні вимоги

- .NET 8 SDK або Runtime
- ОС: Windows 10/11, Ubuntu 20.04+, macOS 11+
