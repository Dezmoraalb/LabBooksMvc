using LabBooks.Web.Models;

namespace LabBooks.Web.Data;

public static class SeedData
{
    // початкові дані, щоб каталог не був порожнім
    public static void Fill(AppDbContext db)
    {
        if (db.Authors.Any())
            return;

        var shevchenko = new Author { FullName = "Тарас Шевченко", Country = "Україна" };
        var ukrainka = new Author { FullName = "Леся Українка", Country = "Україна" };
        var bahrianyi = new Author { FullName = "Іван Багряний", Country = "Україна" };
        var zhadan = new Author { FullName = "Сергій Жадан", Country = "Україна" };
        var martin = new Author { FullName = "Robert C. Martin", Country = "США" };
        var beck = new Author { FullName = "Kent Beck", Country = "США" };
        var harari = new Author { FullName = "Юваль Ной Харарі", Country = "Ізраїль" };
        db.Authors.AddRange(shevchenko, ukrainka, bahrianyi, zhadan, martin, beck, harari);

        db.Books.AddRange(
            new Book { Title = "Кобзар", Author = shevchenko, Isbn = "9789660372412", Type = BookType.Fiction, Price = 320, Stock = 12 },
            new Book { Title = "Лісова пісня", Author = ukrainka, Isbn = "9786175850121", Type = BookType.Fiction, Price = 180, Stock = 7 },
            new Book { Title = "Тигролови", Author = bahrianyi, Isbn = "9789660351875", Type = BookType.Fiction, Price = 240, Stock = 5 },
            new Book { Title = "Інтернат", Author = zhadan, Isbn = "9786176790129", Type = BookType.Fiction, Price = 300, Stock = 0 },
            new Book { Title = "Ворошиловград", Author = zhadan, Isbn = "9789662930887", Type = BookType.Fiction, Price = 290, Stock = 3 },
            new Book { Title = "Clean Code", Author = martin, Isbn = "9786177580149", Type = BookType.NonFiction, Price = 950, Stock = 4 },
            new Book { Title = "Test-Driven Development: By Example", Author = beck, Isbn = "9786177602117", Type = BookType.NonFiction, Price = 870, Stock = 2 },
            new Book { Title = "Sapiens. Людина розумна", Author = harari, Isbn = "9786177890477", Type = BookType.NonFiction, Price = 420, Stock = 6 });

        db.SaveChanges();
    }
}
