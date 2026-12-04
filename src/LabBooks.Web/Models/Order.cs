using System.ComponentModel.DataAnnotations;

namespace LabBooks.Web.Models;

public class Order
{
    public int Id { get; set; }

    [Display(Name = "Книга")]
    public int BookId { get; set; }

    public Book? Book { get; set; }

    [Display(Name = "Ім'я покупця")]
    [Required(ErrorMessage = "Вкажіть ім'я покупця")]
    [StringLength(100, ErrorMessage = "Ім'я – до 100 символів")]
    public string CustomerName { get; set; } = "";

    [Display(Name = "Кількість")]
    [Range(1, 5, ErrorMessage = "Кількість має бути від 1 до 5")]
    public int Quantity { get; set; } = 1;

    [Display(Name = "Дата")]
    public DateTime CreatedAt { get; set; }
}
