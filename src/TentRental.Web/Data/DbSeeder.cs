using Microsoft.EntityFrameworkCore;
using TentRental.Web.Models;

namespace TentRental.Web.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Categories.AnyAsync())
        {
            return;
        }

        var wedding = new Category
        {
            NameAr = "أفراح ومناسبات",
            NameEn = "Weddings",
            Slug = "weddings",
            DescriptionAr = "خيام ملكية للأفراح والمؤتمرات والاستقبالات."
        };
        var glamping = new Category
        {
            NameAr = "جلامبينج ومخيمات",
            NameEn = "Glamping",
            Slug = "glamping",
            DescriptionAr = "تجربة تخييم فاخرة تحت النجوم."
        };
        var heritage = new Category
        {
            NameAr = "تراث بدوي",
            NameEn = "Bedouin",
            Slug = "bedouin",
            DescriptionAr = "خيام عربية أصيلة للمجالس والضيافة."
        };
        var vip = new Category
        {
            NameAr = "كبار الشخصيات",
            NameEn = "VIP",
            Slug = "vip",
            DescriptionAr = "صالات خاصة بتشطيبات ذهبية وإضاءة سينمائية."
        };

        db.Categories.AddRange(wedding, glamping, heritage, vip);
        await db.SaveChangesAsync();

        db.Tents.AddRange(
            new Tent
            {
                CategoryId = wedding.Id,
                NameAr = "الخيمة الملكية",
                NameEn = "Royal Wedding Tent",
                DescriptionAr = "خيمة زفاف ملكية بستائر حريرية وثريات كريستال ومدخل مذهّب. مناسبة للأفراح الكبرى والحفلات الرسمية.",
                Capacity = 400,
                DailyRate = 18500,
                Size = "20 × 30 م",
                ModelColorHex = "#e8c872",
                ModelStyle = "royal",
                ImageUrl = "/images/tents/tent-royal.jpg",
                Features = "تكييف,إضاءة كريستال,منصة عروس,سجاد أحمر,مولد كهرباء",
                IsFeatured = true
            },
            new Tent
            {
                CategoryId = wedding.Id,
                NameAr = "قاعة الولائم المتنقلة",
                NameEn = "Banquet Hall Tent",
                DescriptionAr = "قاعة ولائم مكيّفة بطاولات مستديرة وكراسي ذهبية وتنسيق ورود، جاهزة لحفلات العشاء والاستقبال.",
                Capacity = 280,
                DailyRate = 14200,
                Size = "18 × 24 م",
                ModelColorHex = "#f3e6c4",
                ModelStyle = "marquee",
                ImageUrl = "/images/tents/tent-banquet.jpg",
                Features = "تكييف,طاولات وكراسي,أرضيات خشب,إضاءة دافئة,خدمة تركيب",
                IsFeatured = true
            },
            new Tent
            {
                CategoryId = wedding.Id,
                NameAr = "خيمة المناسبات البيضاء",
                NameEn = "White Event Marquee",
                DescriptionAr = "ماركي أبيض أنيق بسلسلة إضاءة وأرضية خشبية، مثالي لحفلات الحدائق والشركات.",
                Capacity = 180,
                DailyRate = 7800,
                Size = "12 × 20 م",
                ModelColorHex = "#f7f1e3",
                ModelStyle = "marquee",
                ImageUrl = "/images/tents/tent-event.jpg",
                Features = "إضاءة سلسلة,أرضية خشب,جدران شفافة اختيارية,تركيب في نفس اليوم",
                IsFeatured = true
            },
            new Tent
            {
                CategoryId = heritage.Id,
                NameAr = "المجلس البدوي",
                NameEn = "Bedouin Majlis",
                DescriptionAr = "خيمة عربية تراثية بقماش أحمر وذهبي، فرش مجالس، فوانيس نحاسية، وأجواء ضيافة أصيلة.",
                Capacity = 60,
                DailyRate = 5400,
                Size = "8 × 12 م",
                ModelColorHex = "#8b1e1e",
                ModelStyle = "bedouin",
                ImageUrl = "/images/tents/tent-bedouin.jpg",
                Features = "فرش مجالس,فوانيس,سجاد تراثي,قهوة عربية,تدفئة",
                IsFeatured = true
            },
            new Tent
            {
                CategoryId = glamping.Id,
                NameAr = "قبة الجلامبينج",
                NameEn = "Glamping Dome",
                DescriptionAr = "قبة جيوديسية شفافة للمبيت الفاخر تحت النجوم، مع إضاءة ناعمة وإطلالة بانورامية.",
                Capacity = 8,
                DailyRate = 3200,
                Size = "قطر 6 م",
                ModelColorHex = "#7eb6d9",
                ModelStyle = "dome",
                ImageUrl = "/images/tents/tent-glamping.jpg",
                Features = "إضاءة نجوم,سرير كينج,تدفئة,نوافذ بانورامية",
                IsFeatured = true
            },
            new Tent
            {
                CategoryId = vip.Id,
                NameAr = "لاونج كبار الشخصيات",
                NameEn = "VIP Lounge Pagoda",
                DescriptionAr = "خيمة باغودا سوداء وذهبية مع جلسات لاونج وإضاءة سينمائية لكبار الضيوف والعلامات التجارية.",
                Capacity = 40,
                DailyRate = 9600,
                Size = "8 × 8 م",
                ModelColorHex = "#111111",
                ModelStyle = "pagoda",
                ImageUrl = "/images/tents/tent-vip.jpg",
                Features = "جلسات لاونج,إضاءة LED,نظام صوت,حراسة مدخل,ستائر عازلة",
                IsFeatured = true
            });

        await db.SaveChangesAsync();
    }
}
