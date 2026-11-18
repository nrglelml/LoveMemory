using System.ComponentModel.DataAnnotations;

namespace LoveMemory.Models;

public class SpecialDateFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad zorunludur.")]
    public string Name { get; set; } = string.Empty;

    public DateOnly Date { get; set; }
    public bool RepeatsYearly { get; set; }
    public string? Emoji { get; set; }
}
