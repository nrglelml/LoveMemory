using System.ComponentModel.DataAnnotations;

namespace LoveMemory.Models;

public class PlaceFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad zorunludur.")]
    public string Name { get; set; } = string.Empty;

    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateOnly? VisitDate { get; set; }
    public string? Note { get; set; }
    public string? Emoji { get; set; }
}
