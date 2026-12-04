using LabBooks.Web.Models;
using LabBooks.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LabBooks.Web.Controllers;

public class BooksController : Controller
{
    private readonly IBookService _books;
    private readonly IAuthorService _authors;

    public BooksController(IBookService books, IAuthorService authors)
    {
        _books = books;
        _authors = authors;
    }

    // GET /Books?search=...&type=...
    public async Task<IActionResult> Index(string? search, BookType? type)
    {
        ViewBag.Search = search;
        ViewBag.Type = type;
        var books = await _books.GetAllAsync(search, type);
        return View(books);
    }

    public async Task<IActionResult> Details(int id)
    {
        var book = await _books.GetByIdAsync(id);
        if (book == null)
            return NotFound();
        return View(book);
    }

    public async Task<IActionResult> Create()
    {
        await FillAuthorsAsync();
        return View(new Book());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Book book)
    {
        if (ModelState.IsValid)
        {
            var result = await _books.CreateAsync(book);
            if (result.Success)
            {
                TempData["Message"] = $"Книгу «{book.Title}» додано";
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", result.Error!);
        }
        await FillAuthorsAsync();
        return View(book);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var book = await _books.GetByIdAsync(id);
        if (book == null)
            return NotFound();
        await FillAuthorsAsync();
        return View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Book book)
    {
        if (id != book.Id)
            return BadRequest();

        if (ModelState.IsValid)
        {
            var result = await _books.UpdateAsync(book);
            if (result.Success)
            {
                TempData["Message"] = "Зміни збережено";
                return RedirectToAction(nameof(Details), new { id });
            }
            ModelState.AddModelError("", result.Error!);
        }
        await FillAuthorsAsync();
        return View(book);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var book = await _books.GetByIdAsync(id);
        if (book == null)
            return NotFound();
        return View(book);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _books.DeleteAsync(id);
        if (!result.Success)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Details), new { id });
        }
        TempData["Message"] = "Книгу видалено";
        return RedirectToAction(nameof(Index));
    }

    private async Task FillAuthorsAsync()
    {
        var authors = await _authors.GetAllAsync();
        ViewBag.Authors = new SelectList(authors, nameof(Author.Id), nameof(Author.FullName));
    }
}
