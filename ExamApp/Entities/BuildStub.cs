// ============================================================================
//  ЗАГУШКА ДЛЯ СБОРКИ ПРОЕКТА БЕЗ ПАКЕТА EntityFramework И БЕЗ .edmx.
//
//  Удалить ЭТОТ файл на экзамене ПОСЛЕ шага «Добавить элемент ADO.NET»:
//  Add -> New Item -> Data -> ADO.NET Entity Data Model (sofronovadEntities.edmx)
//  сгенерирует ТО ЖЕ самое (namespace Entities, класс sofronovadEntities : DbContext,
//  сущности User/Product из таблиц Users/Products) — и тогда этот файл станет лишним
//  (двойное объявление класса в том же namespace -> ошибка сборки; удалил -> собралось).
//
//  Пока файла нет .edmx, App.xaml.cs («Формула препода») ссылается на этот класс.
//  Никакого EntityFramework для сборки не нужно — коллекции обычные (List<T>).
//
//  Логин/пароль и 5 товаров — те же, что создаёт sql\01_create_database.sql
//  (у товаров Photo = null -> срабатывает заглушка «NO PHOTO», скидка у трёх > 0).
// ============================================================================
using System.Collections.Generic;
using System.Linq;

namespace Entities
{
    // Сгенерированный контекст будет: public partial class sofronovadEntities : DbContext { ... }
    // Имя и namespace совпадают — после генерации удалить этот файл, App.xaml.cs не править.
    public class sofronovadEntities
    {
        public List<User> Users { get; } = new List<User>
        {
            new User { Id = 1, Login = "admin", Password = "admin888" },
            new User { Id = 2, Login = "user",  Password = "123" }
        };

        public List<Product> Products { get; } = new List<Product>
        {
            new Product { Id = 1, Name = "Кофе в зёрнах 1 кг", Category = "Продукты",     Price = 1299.00m, DiscountPercent = 0m,  Photo = null },
            new Product { Id = 2, Name = "Мышь беспроводная",   Category = "Электроника", Price = 799.00m,  DiscountPercent = 15m, Photo = null },
            new Product { Id = 3, Name = "Куртка зимняя",       Category = "Одежда",      Price = 8990.00m, DiscountPercent = 30m, Photo = null },
            new Product { Id = 4, Name = "Хлеб Бородинский",    Category = "Продукты",    Price = 64.50m,   DiscountPercent = 0m,  Photo = null },
            new Product { Id = 5, Name = "Наушники",            Category = "Электроника", Price = 2499.00m, DiscountPercent = 5m,  Photo = null }
        };
    }

    // Сгенерированные сущности — имена/поля те же, что даст .edmx из таблиц Users/Products.
    // НЕ переписывать (при генерации появятся User.cs/Product.cs из модели).
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
    }

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public decimal DiscountPercent { get; set; }
        public byte[] Photo { get; set; } // NULL в БД -> null в C# -> заглушка (пункт 5)
    }
}