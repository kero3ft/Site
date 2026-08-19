-- خيام الملك | قاعدة بيانات متجر تأجير الخيام
-- SQL Server 2019+
-- شغّل السكربت من SQL Server Management Studio أو sqlcmd

IF DB_ID(N'TentRental') IS NULL
BEGIN
    CREATE DATABASE TentRental COLLATE Arabic_CI_AS;
END
GO

USE TentRental;
GO

IF OBJECT_ID(N'dbo.Bookings', N'U') IS NOT NULL DROP TABLE dbo.Bookings;
IF OBJECT_ID(N'dbo.Customers', N'U') IS NOT NULL DROP TABLE dbo.Customers;
IF OBJECT_ID(N'dbo.Tents', N'U') IS NOT NULL DROP TABLE dbo.Tents;
IF OBJECT_ID(N'dbo.Categories', N'U') IS NOT NULL DROP TABLE dbo.Categories;
GO

CREATE TABLE dbo.Categories
(
    Id            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Categories PRIMARY KEY,
    NameAr        NVARCHAR(100) NOT NULL,
    NameEn        NVARCHAR(100) NOT NULL,
    DescriptionAr NVARCHAR(400) NULL,
    Slug          NVARCHAR(80)  NOT NULL,
    CONSTRAINT UQ_Categories_Slug UNIQUE (Slug)
);

CREATE TABLE dbo.Tents
(
    Id             INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Tents PRIMARY KEY,
    CategoryId     INT NOT NULL,
    NameAr         NVARCHAR(150) NOT NULL,
    NameEn         NVARCHAR(150) NOT NULL,
    DescriptionAr  NVARCHAR(2000) NULL,
    Capacity       INT NOT NULL,
    DailyRate      DECIMAL(10,2) NOT NULL,
    Size           NVARCHAR(40) NOT NULL,
    ModelColorHex  NVARCHAR(20) NOT NULL CONSTRAINT DF_Tents_Color DEFAULT (N'#c9a227'),
    ModelStyle     NVARCHAR(20) NOT NULL CONSTRAINT DF_Tents_Style DEFAULT (N'royal'),
    ImageUrl       NVARCHAR(250) NOT NULL,
    Features       NVARCHAR(400) NOT NULL,
    IsAvailable    BIT NOT NULL CONSTRAINT DF_Tents_Available DEFAULT (1),
    IsFeatured     BIT NOT NULL CONSTRAINT DF_Tents_Featured DEFAULT (0),
    CONSTRAINT FK_Tents_Categories FOREIGN KEY (CategoryId) REFERENCES dbo.Categories (Id)
);

CREATE TABLE dbo.Customers
(
    Id        INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Customers PRIMARY KEY,
    FullName  NVARCHAR(150) NOT NULL,
    Phone     NVARCHAR(30)  NOT NULL,
    Email     NVARCHAR(150) NULL,
    City      NVARCHAR(80)  NULL,
    CreatedAt DATETIME2(0)  NOT NULL CONSTRAINT DF_Customers_CreatedAt DEFAULT (SYSUTCDATETIME())
);

CREATE INDEX IX_Customers_Phone ON dbo.Customers (Phone);

CREATE TABLE dbo.Bookings
(
    Id             INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Bookings PRIMARY KEY,
    CustomerId     INT NOT NULL,
    TentId         INT NOT NULL,
    StartDate      DATE NOT NULL,
    EndDate        DATE NOT NULL,
    EventLocation  NVARCHAR(250) NOT NULL,
    EventType      NVARCHAR(80)  NOT NULL,
    GuestsCount    INT NOT NULL,
    Notes          NVARCHAR(1000) NULL,
    Status         NVARCHAR(30) NOT NULL CONSTRAINT DF_Bookings_Status DEFAULT (N'Pending'),
    TotalAmount    DECIMAL(12,2) NOT NULL,
    CreatedAt      DATETIME2(0) NOT NULL CONSTRAINT DF_Bookings_CreatedAt DEFAULT (SYSUTCDATETIME()),
    CONSTRAINT FK_Bookings_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Id),
    CONSTRAINT FK_Bookings_Tents FOREIGN KEY (TentId) REFERENCES dbo.Tents (Id),
    CONSTRAINT CK_Bookings_Dates CHECK (EndDate >= StartDate),
    CONSTRAINT CK_Bookings_Status CHECK (Status IN (N'Pending', N'Confirmed', N'Cancelled', N'Completed'))
);

CREATE INDEX IX_Bookings_TentDates ON dbo.Bookings (TentId, StartDate, EndDate);
GO

SET IDENTITY_INSERT dbo.Categories ON;
INSERT INTO dbo.Categories (Id, NameAr, NameEn, DescriptionAr, Slug) VALUES
(1, N'أفراح ومناسبات', N'Weddings', N'خيام ملكية للأفراح والمؤتمرات والاستقبالات.', N'weddings'),
(2, N'جلامبينج ومخيمات', N'Glamping', N'تجربة تخييم فاخرة تحت النجوم.', N'glamping'),
(3, N'تراث بدوي', N'Bedouin', N'خيام عربية أصيلة للمجالس والضيافة.', N'bedouin'),
(4, N'كبار الشخصيات', N'VIP', N'صالات خاصة بتشطيبات ذهبية وإضاءة سينمائية.', N'vip');
SET IDENTITY_INSERT dbo.Categories OFF;
GO

SET IDENTITY_INSERT dbo.Tents ON;
INSERT INTO dbo.Tents
(Id, CategoryId, NameAr, NameEn, DescriptionAr, Capacity, DailyRate, Size, ModelColorHex, ModelStyle, ImageUrl, Features, IsAvailable, IsFeatured)
VALUES
(1, 1, N'الخيمة الملكية', N'Royal Wedding Tent',
 N'خيمة زفاف ملكية بستائر حريرية وثريات كريستال ومدخل مذهّب.',
 400, 18500, N'20 × 30 م', N'#e8c872', N'royal', N'/images/tents/tent-royal.jpg',
 N'تكييف,إضاءة كريستال,منصة عروس,سجاد أحمر,مولد كهرباء', 1, 1),
(2, 1, N'قاعة الولائم المتنقلة', N'Banquet Hall Tent',
 N'قاعة ولائم مكيّفة بطاولات مستديرة وكراسي ذهبية.',
 280, 14200, N'18 × 24 م', N'#f3e6c4', N'marquee', N'/images/tents/tent-banquet.jpg',
 N'تكييف,طاولات وكراسي,أرضيات خشب,إضاءة دافئة,خدمة تركيب', 1, 1),
(3, 1, N'خيمة المناسبات البيضاء', N'White Event Marquee',
 N'ماركي أبيض أنيق بسلسلة إضاءة وأرضية خشبية.',
 180, 7800, N'12 × 20 م', N'#f7f1e3', N'marquee', N'/images/tents/tent-event.jpg',
 N'إضاءة سلسلة,أرضية خشب,جدران شفافة اختيارية,تركيب في نفس اليوم', 1, 1),
(4, 3, N'المجلس البدوي', N'Bedouin Majlis',
 N'خيمة عربية تراثية بقماش أحمر وذهبي وفوانيس نحاسية.',
 60, 5400, N'8 × 12 م', N'#8b1e1e', N'bedouin', N'/images/tents/tent-bedouin.jpg',
 N'فرش مجالس,فوانيس,سجاد تراثي,قهوة عربية,تدفئة', 1, 1),
(5, 2, N'قبة الجلامبينج', N'Glamping Dome',
 N'قبة جيوديسية شفافة للمبيت الفاخر تحت النجوم.',
 8, 3200, N'قطر 6 م', N'#7eb6d9', N'dome', N'/images/tents/tent-glamping.jpg',
 N'إضاءة نجوم,سرير كينج,تدفئة,نوافذ بانورامية', 1, 1),
(6, 4, N'لاونج كبار الشخصيات', N'VIP Lounge Pagoda',
 N'خيمة باغودا سوداء وذهبية مع جلسات لاونج.',
 40, 9600, N'8 × 8 م', N'#111111', N'pagoda', N'/images/tents/tent-vip.jpg',
 N'جلسات لاونج,إضاءة LED,نظام صوت,حراسة مدخل,ستائر عازلة', 1, 1);
SET IDENTITY_INSERT dbo.Tents OFF;
GO
