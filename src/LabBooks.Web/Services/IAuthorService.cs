using LabBooks.Web.Models;

namespace LabBooks.Web.Services;

public interface IAuthorService
{
    Task<List<Author>> GetAllAsync();
    Task<Author?> GetByIdAsync(int id);
    Task<ServiceResult> CreateAsync(Author author);
    Task<ServiceResult> UpdateAsync(Author author);
    Task<ServiceResult> DeleteAsync(int id);
}
