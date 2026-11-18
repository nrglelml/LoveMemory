using System.ComponentModel.DataAnnotations;

namespace LoveMemory.Models;

public class LetterFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Başlık zorunludur.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "İçerik zorunludur.")]
    public string Content { get; set; } = string.Empty;

    public DateTime OpenDate { get; set; }
    public int? SpecialDateId { get; set; }
}
