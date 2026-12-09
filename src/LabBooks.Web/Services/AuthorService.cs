using LabBooks.Web.Data;
using LabBooks.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace LabBooks.Web.Services;

public class AuthorService : IAuthorService
{
    private readonly AppDbContext _db;

    public AuthorService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Author>> GetAllAsync()
    {
        var authors = await _db.Authors.Include(a => a.Books).ToListAsync();
        return authors.OrderBy(a => a.FullName).ToList();
    }

    public async Task<Author?> GetByIdAsync(int id)
    {
        return await _db.Authors.Include(a => a.Books).FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<ServiceResult> CreateAsync(Author author)
    {
        author.FullName = author.FullName.Trim();
        _db.Authors.Add(author);
        await _db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> UpdateAsync(Author author)
    {
        var existing = await _db.Authors.FindAsync(author.Id);
        if (existing == null)
            return ServiceResult.Fail("Автора не знайдено");

        existing.FullName = author.FullName.Trim();
        existing.Country = author.Country;
        await _db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var author = await _db.Authors.FindAsync(id);
        if (author == null)
            return ServiceResult.Fail("Автора не знайдено");

        if (await _db.Books.AnyAsync(b => b.AuthorId == id))
            return ServiceResult.Fail("Автора не можна видалити, бо в каталозі є його книги");

        _db.Authors.Remove(author);
        await _db.SaveChangesAsync();
        return ServiceResult.Ok();
    }
}
