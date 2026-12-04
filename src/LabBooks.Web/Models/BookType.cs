using System.ComponentModel.DataAnnotations;

namespace LabBooks.Web.Models;

public enum BookType
{
    [Display(Name = "Художня")]
    Fiction = 1,

    [Display(Name = "Нехудожня")]
    NonFiction = 2
}
