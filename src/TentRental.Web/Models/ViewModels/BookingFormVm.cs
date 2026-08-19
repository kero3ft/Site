using System.ComponentModel.DataAnnotations;

namespace TentRental.Web.Models.ViewModels;

public class BookingFormVm
{
    public int TentId { get; set; }

    public string? TentName { get; set; }
    public decimal DailyRate { get; set; }

    [Display(Name = "الاسم الكامل")]
    [Required(ErrorMessage = "من فضلك اكتب اسمك")]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "رقم الهاتف")]
    [Required(ErrorMessage = "رقم الهاتف مطلوب")]
    [MaxLength(30)]
    public string Phone { get; set; } = string.Empty;

    [Display(Name = "البريد الإلكتروني")]
    [EmailAddress(ErrorMessage = "البريد غير صحيح")]
    public string? Email { get; set; }

    [Display(Name = "المدينة")]
    [MaxLength(80)]
    public string? City { get; set; }

    [Display(Name = "تاريخ البداية")]
    [Required(ErrorMessage = "حدد تاريخ البداية")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime StartDate { get; set; } = DateTime.Today.AddDays(7);

    [Display(Name = "تاريخ النهاية")]
    [Required(ErrorMessage = "حدد تاريخ النهاية")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime EndDate { get; set; } = DateTime.Today.AddDays(8);

    [Display(Name = "مكان المناسبة")]
    [Required(ErrorMessage = "حدد مكان المناسبة")]
    [MaxLength(250)]
    public string EventLocation { get; set; } = string.Empty;

    [Display(Name = "نوع المناسبة")]
    [Required(ErrorMessage = "حدد نوع المناسبة")]
    [MaxLength(80)]
    public string EventType { get; set; } = "فرح";

    [Display(Name = "عدد الضيوف")]
    [Range(1, 5000, ErrorMessage = "عدد الضيوف غير صحيح")]
    public int GuestsCount { get; set; } = 50;

    [Display(Name = "ملاحظات")]
    [MaxLength(1000)]
    public string? Notes { get; set; }

    public IReadOnlyList<Tent> AvailableTents { get; set; } = Array.Empty<Tent>();
}

public class HomeIndexVm
{
    public IReadOnlyList<Tent> FeaturedTents { get; set; } = Array.Empty<Tent>();
    public IReadOnlyList<Category> Categories { get; set; } = Array.Empty<Category>();
}

public class CatalogIndexVm
{
    public IReadOnlyList<Tent> Tents { get; set; } = Array.Empty<Tent>();
    public IReadOnlyList<Category> Categories { get; set; } = Array.Empty<Category>();
    public string? SelectedSlug { get; set; }
}

public class ContactFormVm
{
    [Required(ErrorMessage = "الاسم مطلوب")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "الهاتف مطلوب")]
    public string Phone { get; set; } = string.Empty;

    [EmailAddress]
    public string? Email { get; set; }

    [Required(ErrorMessage = "اكتب رسالتك")]
    public string Message { get; set; } = string.Empty;
}
