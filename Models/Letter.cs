namespace LoveMemory.Models;

public class Letter
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime OpenDate { get; set; }
    public int? SpecialDateId { get; set; }
    public SpecialDate? SpecialDate { get; set; }
    public DateTime CreatedAt { get; set; }
}
