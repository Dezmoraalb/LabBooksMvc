using LabBooks.Web.Models;
using LabBooks.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace LabBooks.Web.Controllers;

public class OrdersController : Controller
{
    private readonly IOrderService _orders;
    private readonly IBookService _books;

    public OrdersController(IOrderService orders, IBookService books)
    {
        _orders = orders;
        _books = books;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _orders.GetAllAsync());
    }

    // GET /Orders/Create?bookId=5
    public async Task<IActionResult> Create(int bookId)
    {
        var book = await _books.GetByIdAsync(bookId);
        if (book == null)
            return NotFound();
        return View(new Order { BookId = bookId, Book = book, Quantity = 1 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Order order)
    {
        if (ModelState.IsValid)
        {
            var result = await _orders.CreateAsync(order.BookId, order.CustomerName, order.Quantity);
            if (result.Success)
            {
                TempData["Message"] = "Замовлення оформлено";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", result.Error!);
        }
        order.Book = await _books.GetByIdAsync(order.BookId);
        if (order.Book == null)
            return NotFound();
        return View(order);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var order = await _orders.GetByIdAsync(id);
        if (order == null)
            return NotFound();
        return View(order);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, string? customerName)
    {
        var result = await _orders.UpdateCustomerNameAsync(id, customerName);
        if (result.Success)
        {
            TempData["Message"] = "Зміни збережено";
            return RedirectToAction(nameof(Index));
        }

        var order = await _orders.GetByIdAsync(id);
        if (order == null)
            return NotFound();
        order.CustomerName = customerName ?? "";
        ModelState.AddModelError("", result.Error!);
        return View(order);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var order = await _orders.GetByIdAsync(id);
        if (order == null)
            return NotFound();
        return View(order);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _orders.CancelAsync(id);
        if (result.Success)
            TempData["Message"] = "Замовлення скасовано";
        else
            TempData["Error"] = result.Error;
        return RedirectToAction(nameof(Index));
    }
}
