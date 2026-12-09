using LabBooks.Web.Data;
using LabBooks.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace LabBooks.Web.Services;

public class BookService : IBookService
{
    private readonly AppDbContext _db;

    public BookService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Book>> GetAllAsync(string? search = null, BookType? type = null)
    {
        var query = _db.Books.Include(b => b.Author).AsQueryable();

        if (type != null)
            query = query.Where(b => b.Type == type);

        var books = await query.ToListAsync();

        // шукаємо вже в пам'яті: у SQLite функція lower() змінює регістр лише латинських літер,
        // тому запит до бази не знаходив «Кобзар» за словом «кобзар»
        if (!string.IsNullOrWhiteSpace(search))
        {
            var text = search.Trim();
            books = books.Where(b => b.Title.Contains(text, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        return books.OrderBy(b => b.Title).ToList();
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        return await _db.Books.Include(b => b.Author).FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<ServiceResult> CreateAsync(Book book)
    {
        var error = await CheckBookAsync(book);
        if (error != null)
            return ServiceResult.Fail(error);

        book.Title = book.Title.Trim();
        book.Isbn = IsbnValidator.Normalize(book.Isbn);
        _db.Books.Add(book);
        await _db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> UpdateAsync(Book book)
    {
        var existing = await _db.Books.FindAsync(book.Id);
        if (existing == null)
            return ServiceResult.Fail("Книгу не знайдено");

        var error = await CheckBookAsync(book);
        if (error != null)
            return ServiceResult.Fail(error);

        existing.Title = book.Title.Trim();
        existing.Isbn = IsbnValidator.Normalize(book.Isbn);
        existing.AuthorId = book.AuthorId;
        existing.Type = book.Type;
        existing.Price = book.Price;
        existing.Stock = book.Stock;
        await _db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book == null)
            return ServiceResult.Fail("Книгу не знайдено");

        if (await _db.Orders.AnyAsync(o => o.BookId == id))
            return ServiceResult.Fail("Книгу не можна видалити, бо на неї є замовлення");

        _db.Books.Remove(book);
        await _db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    // спільні перевірки для створення і редагування
    private async Task<string?> CheckBookAsync(Book book)
    {
        if (!IsbnValidator.IsValid(book.Isbn))
            return "Некоректний ISBN: потрібно 13 цифр з правильною контрольною цифрою";

        var isbn = IsbnValidator.Normalize(book.Isbn);
        if (await _db.Books.AnyAsync(b => b.Isbn == isbn && b.Id != book.Id))
            return "Книга з таким ISBN уже є в каталозі";

        if (!await _db.Authors.AnyAsync(a => a.Id == book.AuthorId))
            return "Обраного автора не існує";

        return null;
    }
}
