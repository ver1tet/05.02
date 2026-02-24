using ConsoleApp25;
using ConsoleApp25.models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

using var db = new MoviesContext();

db.Database.EnsureDeleted();
db.Database.EnsureCreated();

Console.WriteLine("=== ТЕСТ ВАЛИДАЦИИ FLUENT API ===\n");

try
{
    Console.WriteLine("1. Пробуем добавить двух пользователей с одинаковым Email...");
    db.Users.Add(new User { Username = "User1", Email = "test@m.com", Password = "123" });
    db.SaveChanges();

    db.Users.Add(new User { Username = "User2", Email = "test@m.com", Password = "456" });
    db.SaveChanges();
}
catch (DbUpdateException)
{
    Console.WriteLine("Успех: База отклонила дубликат Email!");
    db.ChangeTracker.Clear();
}

try
{
    Console.WriteLine("\n2. Пробуем добавить фильм с очень длинным названием...");
    var user = db.Users.First();
    db.Movies.Add(new Movie
    {
        Title = new string('A', 60),
        ReleaseYear = 2024,
        UserId = user.Id
    });
    db.SaveChanges(); 
}
catch (DbUpdateException)
{
    Console.WriteLine("Успех: Название длиннее 50 символов не прошло!");
    db.ChangeTracker.Clear();
}

try
{
    Console.WriteLine("\n3. Пробуем добавить фильм с годом -2026...");
    var user = db.Users.First();
    db.Movies.Add(new Movie { Title = "Back to the Past", ReleaseYear = -2026, UserId = user.Id });
    db.SaveChanges();
}
catch (DbUpdateException)
{
    Console.WriteLine("Успех: Отрицательный год запрещен правилом CHECK!");
    db.ChangeTracker.Clear();
}

Console.WriteLine("\n4. Проверка даты добавления (Default Value)...");
var finalMovie = new Movie { Title = "Normal Movie", ReleaseYear = 2026, UserId = db.Users.First().Id };
db.Movies.Add(finalMovie);
db.SaveChanges();

var savedMovie = db.Movies.AsNoTracking().First(m => m.Title == "Normal Movie");
Console.WriteLine($"Фильм сохранен. Дата добавления в БД: {savedMovie.DateAdded}");

Console.WriteLine("\nТесты завершены. Нажми любую клавишу...");
Console.ReadKey();