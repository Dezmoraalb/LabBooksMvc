using LabBooks.Web.Models;
using LabBooks.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace LabBooks.Web.Controllers;

public class AuthorsController : Controller
{
    private readonly IAuthorService _authors;

    public AuthorsController(IAuthorService authors)
    {
        _authors = authors;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _authors.GetAllAsync());
    }

    public IActionResult Create()
    {
        return View(new Author());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Author author)
    {
        if (!ModelState.IsValid)
            return View(author);

        await _authors.CreateAsync(author);
        TempData["Message"] = $"Автора «{author.FullName}» додано";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var author = await _authors.GetByIdAsync(id);
        if (author == null)
            return NotFound();
        return View(author);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Author author)
    {
        if (id != author.Id)
            return BadRequest();
        if (!ModelState.IsValid)
            return View(author);

        var result = await _authors.UpdateAsync(author);
        if (!result.Success)
        {
            ModelState.AddModelError("", result.Error!);
            return View(author);
        }
        TempData["Message"] = "Зміни збережено";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var author = await _authors.GetByIdAsync(id);
        if (author == null)
            return NotFound();
        return View(author);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _authors.DeleteAsync(id);
        if (!result.Success)
            TempData["Error"] = result.Error;
        else
            TempData["Message"] = "Автора видалено";
        return RedirectToAction(nameof(Index));
    }
}
