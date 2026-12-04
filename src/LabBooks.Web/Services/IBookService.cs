using LabBooks.Web.Models;

namespace LabBooks.Web.Services;

public interface IBookService
{
    Task<List<Book>> GetAllAsync(string? search = null, BookType? type = null);
    Task<Book?> GetByIdAsync(int id);
    Task<ServiceResult> CreateAsync(Book book);
    Task<ServiceResult> UpdateAsync(Book book);
    Task<ServiceResult> DeleteAsync(int id);
}
