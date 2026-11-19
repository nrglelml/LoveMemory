using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace LoveMemory.Models;

public class PlaceFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad zorunludur.")]
    public string Name { get; set; } = string.Empty;

    [Range(-90, 90, ErrorMessage = "Haritadan bir konum seçmelisin.")]
    public double Latitude { get; set; }

    [Range(-180, 180, ErrorMessage = "Haritadan bir konum seçmelisin.")]
    public double Longitude { get; set; }

    public DateOnly? VisitDate { get; set; }
    public string? Note { get; set; }

    [MaxLength(16, ErrorMessage = "Emoji çok uzun.")]
    public string? Emoji { get; set; }

    // Bu yere doğrudan eklenecek yeni fotoğraflar
    public List<IFormFile> NewPhotos { get; set; } = new();
    public bool NewPhotosPublic { get; set; }

    // Düzenleme ekranında gösterilen mevcut fotoğraflar (formdan geri okunmaz)
    [ValidateNever]
    public List<Photo> ExistingPhotos { get; set; } = new();
}
