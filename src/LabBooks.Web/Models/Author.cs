using System.ComponentModel.DataAnnotations;

namespace LabBooks.Web.Models;

public class Author
{
    public int Id { get; set; }

    [Display(Name = "Ім'я автора")]
    [Required(ErrorMessage = "Вкажіть ім'я автора")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Ім'я має містити від 2 до 100 символів")]
    public string FullName { get; set; } = "";

    [Display(Name = "Країна")]
    [StringLength(60, ErrorMessage = "Назва країни – до 60 символів")]
    public string? Country { get; set; }

    public List<Book> Books { get; set; } = new();
}
