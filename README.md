# خيام الملك — متجر تأجير الخيام ثلاثي الأبعاد

موقع ASP.NET Core MVC لتأجير الخيام الفاخرة:

- فيديو مقدمة سينمائي يظهر أول ما تفتح الصفحة الرئيسية
- مشهد صحراوي ثلاثي الأبعاد (Three.js) تقدر تلفّه بالموس
- كتالوج خيام مع عارض 3D لكل موديل
- نظام حجز مربوط بـ **SQL Server** عبر Entity Framework Core

## التشغيل

من Visual Studio: افتح `TentRental.sln` ثم F5.

من التيرمينال:

```bash
cd src/TentRental.Web
dotnet restore
dotnet run
```

الموقع يفتح على `http://localhost:5057`. أول فتح للرئيسية بيشغّل فيديو المقدمة تلقائياً، وبعده مشهد الخيام ثلاثي الأبعاد.

أول تشغيل بيستخدم قاعدة **InMemory** عشان الموقع يشتغل من غير SQL Server. عشان تربطه بـ SQL Server:

1. نفّذ السكربت `database/TentRental.sql` من SQL Server Management Studio
2. عدّل `src/TentRental.Web/appsettings.json`:

```json
"UseSqlServer": true,
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=TentRental;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
}
```

لو السيرفر بمستخدم `sa`:

```
Server=.;Database=TentRental;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True;MultipleActiveResultSets=true
```

## هيكل المشروع

| المسار | الوظيفة |
| --- | --- |
| `src/TentRental.Web` | تطبيق MVC (C# / .NET 8) |
| `Controllers` | الرئيسية، الكتالوج، الحجز |
| `Models` + `Data` | الكيانات و `AppDbContext` |
| `database/TentRental.sql` | جداول SQL Server والبيانات الأولية |
| `wwwroot/videos/intro.mp4` | فيديو الافتتاح |
| `wwwroot/js/scene-3d.js` | المشهد الثلاثي في الهوم |
| `wwwroot/js/tent-viewer.js` | عارض الخيمة في صفحة التفاصيل |

## الصفحات

- `/` مشهد 3D + فيديو المقدمة
- `/Catalog` كل الخيام مع فلترة بالتصنيف
- `/Catalog/Details/{id}` عارض ثلاثي الأبعاد + المواصفات
- `/Booking/Create` طلب حجز (يمنع تعارض المواعيد)
- `/Home/About` و `/Home/Contact`
