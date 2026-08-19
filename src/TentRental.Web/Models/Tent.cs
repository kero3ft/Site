using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TentRental.Web.Models;

public class Tent
{
    public int Id { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    [Required, MaxLength(150)]
    public string NameAr { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string NameEn { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? DescriptionAr { get; set; }

    public int Capacity { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal DailyRate { get; set; }

    [MaxLength(40)]
    public string Size { get; set; } = string.Empty;

    [MaxLength(20)]
    public string ModelColorHex { get; set; } = "#c9a227";

    [MaxLength(20)]
    public string ModelStyle { get; set; } = "royal";

    [MaxLength(250)]
    public string ImageUrl { get; set; } = string.Empty;

    [MaxLength(400)]
    public string Features { get; set; } = string.Empty;

    public bool IsAvailable { get; set; } = true;

    public bool IsFeatured { get; set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
