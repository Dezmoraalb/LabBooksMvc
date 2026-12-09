using System.ComponentModel.DataAnnotations;

namespace LabBooks.Web.Models;

public class Book
{
    public int Id { get; set; }

    [Display(Name = "Назва")]
    [Required(ErrorMessage = "Вкажіть назву книги")]
    [StringLength(200, ErrorMessage = "Назва – до 200 символів")]
    public string Title { get; set; } = "";

    [Display(Name = "ISBN")]
    [Required(ErrorMessage = "Вкажіть ISBN")]
    public string Isbn { get; set; } = "";

    [Display(Name = "Автор")]
    [Range(1, int.MaxValue, ErrorMessage = "Оберіть автора")]
    public int AuthorId { get; set; }

    public Author? Author { get; set; }

    [Display(Name = "Тип")]
    public BookType Type { get; set; } = BookType.Fiction;

    [Display(Name = "Ціна, грн")]
    [Required(ErrorMessage = "Вкажіть ціну")]
    [Range(0.01, 10000, ErrorMessage = "Ціна має бути від 0.01 до 10000 грн")]
    public decimal Price { get; set; }

    [Display(Name = "Залишок, шт.")]
    [Range(0, 1000, ErrorMessage = "Залишок має бути від 0 до 1000")]
    public int Stock { get; set; }

    public bool InStock => Stock > 0;
}
