using System.ComponentModel.DataAnnotations;

namespace LoveMemory.Models;

public class SettingsViewModel
{
    [Required(ErrorMessage = "Site başlığı zorunludur.")]
    public string SiteTitle { get; set; } = string.Empty;

    public string CoupleNames { get; set; } = string.Empty;

    public DateOnly RelationshipStartDate { get; set; }
}

public class ChangePinViewModel
{
    [Required(ErrorMessage = "Yeni PIN zorunludur.")]
    [StringLength(4, MinimumLength = 4, ErrorMessage = "PIN 4 haneli olmalıdır.")]
    public string NewPin { get; set; } = string.Empty;
}

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "Mevcut şifre zorunludur.")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yeni şifre zorunludur.")]
    [MinLength(8, ErrorMessage = "Yeni şifre en az 8 karakter olmalıdır.")]
    public string NewPassword { get; set; } = string.Empty;
}
