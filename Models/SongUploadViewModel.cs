using System.ComponentModel.DataAnnotations;

namespace LoveMemory.Models;

public class SongUploadViewModel
{
    public IFormFile? File { get; set; }

    [Required(ErrorMessage = "Şarkı adı zorunludur.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Sanatçı zorunludur.")]
    public string Artist { get; set; } = string.Empty;

    public string? Note { get; set; }
}
