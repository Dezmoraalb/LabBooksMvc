using LabBooks.Web.Data;
using LabBooks.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace LabBooks.Web.Services;

public class OrderService : IOrderService
{
    public const int MaxQuantity = 5;

    private readonly AppDbContext _db;

    public OrderService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Order>> GetAllAsync()
    {
        var orders = await _db.Orders.Include(o => o.Book).ToListAsync();
        return orders.OrderByDescending(o => o.CreatedAt).ToList();
    }

    public async Task<Order?> GetByIdAsync(int id)
    {
        return await _db.Orders.Include(o => o.Book).FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<ServiceResult> CreateAsync(int bookId, string? customerName, int quantity)
    {
        if (string.IsNullOrWhiteSpace(customerName))
            return ServiceResult.Fail("Вкажіть ім'я покупця");

        if (quantity < 1 || quantity > MaxQuantity)
            return ServiceResult.Fail($"Кількість має бути від 1 до {MaxQuantity}");

        var book = await _db.Books.FindAsync(bookId);
        if (book == null)
            return ServiceResult.Fail("Книгу не знайдено");

        if (book.Stock == 0)
            return ServiceResult.Fail("Книги немає в наявності");

        if (quantity > book.Stock)
            return ServiceResult.Fail($"На складі лише {book.Stock} шт.");

        book.Stock -= quantity;
        _db.Orders.Add(new Order
        {
            BookId = bookId,
            CustomerName = customerName.Trim(),
            Quantity = quantity,
            CreatedAt = DateTime.Now
        });
        await _db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> UpdateCustomerNameAsync(int id, string? customerName)
    {
        if (string.IsNullOrWhiteSpace(customerName))
            return ServiceResult.Fail("Вкажіть ім'я покупця");

        var order = await _db.Orders.FindAsync(id);
        if (order == null)
            return ServiceResult.Fail("Замовлення не знайдено");

        order.CustomerName = customerName.Trim();
        await _db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> CancelAsync(int id)
    {
        var order = await _db.Orders.FindAsync(id);
        if (order == null)
            return ServiceResult.Fail("Замовлення не знайдено");

        // повертаємо книги на склад
        var book = await _db.Books.FindAsync(order.BookId);
        if (book != null)
            book.Stock += order.Quantity;

        _db.Orders.Remove(order);
        await _db.SaveChangesAsync();
        return ServiceResult.Ok();
    }
}
