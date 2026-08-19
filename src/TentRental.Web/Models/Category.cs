using System.ComponentModel.DataAnnotations;

namespace TentRental.Web.Models;

public class Category
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string NameAr { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string NameEn { get; set; } = string.Empty;

    [MaxLength(400)]
    public string? DescriptionAr { get; set; }

    [Required, MaxLength(80)]
    public string Slug { get; set; } = string.Empty;

    public ICollection<Tent> Tents { get; set; } = new List<Tent>();
}
