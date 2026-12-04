using LabBooks.Web.Models;

namespace LabBooks.Web.Services;

public interface IOrderService
{
    Task<List<Order>> GetAllAsync();
    Task<Order?> GetByIdAsync(int id);
    Task<ServiceResult> CreateAsync(int bookId, string? customerName, int quantity);
    Task<ServiceResult> UpdateCustomerNameAsync(int id, string? customerName);
    Task<ServiceResult> CancelAsync(int id);
}
