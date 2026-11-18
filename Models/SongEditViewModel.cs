using System.ComponentModel.DataAnnotations;

namespace LoveMemory.Models;

public class SongEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Şarkı adı zorunludur.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Sanatçı zorunludur.")]
    public string Artist { get; set; } = string.Empty;

    public string? Note { get; set; }
    public int SortOrder { get; set; }
}
