using System.ComponentModel.DataAnnotations;

namespace BookStore.Web.Models;

public class Author
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Imię i nazwisko autora jest wymagane.")]
    [StringLength(120, MinimumLength = 2, ErrorMessage = "Imię i nazwisko musi mieć od 2 do 120 znaków.")]
    [Display(Name = "Imię i nazwisko")]
    public string Name { get; set; } = "";
}
