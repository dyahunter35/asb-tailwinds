Choose authentication method

سأستكشف بنية المشروع الحالية أولاً قبل وضع الخطة.

# خطة مشروع RedCastle — صحيفة فريق المريخ السوداني

## الوضع الحالي للمشروع
- ASP.NET Core 10 (MVC + Razor Pages Identity)
- قاعدة بيانات MySQL عبر EF Core، مع مصادقة Identity افتراضية
- Tailwind CSS 4.3.3 يعمل بالفعل عبر `@tailwindcss/cli` (`app.css` ← `output.css`)

---

## 1) بنية المشروع المقترحة

```
WebApplication1/
├── Models/
│   ├── Article.cs          # خبر/مقال
│   ├── Category.cs         # قسم
│   ├── Tag.cs / ArticleTag # وسوم
│   ├── Comment.cs          # تعليقات
│   ├── Match.cs            # مباراة
│   ├── Team.cs             # نادٍ/فريق (المريخ والمنافسون)
│   ├── Player.cs           # لاعب
│   └── Standing.cs         # ترتيب الدوري
├── ViewModels/
├── Controllers/
│   ├── HomeController.cs   # الرئيسية
│   ├── NewsController.cs   # الأخبار + التفاصيل + التصنيفات
│   ├── MatchesController.cs
│   ├── PlayersController.cs
│   ├── StandingsController.cs
│   ├── Admin/ (Area)       # لوحة الإدارة (CRUD كامل)
├── Views/ (RTL بالكامل)
└── wwwroot/ (output.css, images, uploads)
```

## 2) نماذج البيانات (EF Core)

| الكيان | الحقول الرئيسية |
|---|---|
| **Article** | Title, Slug, Summary, Body (HTML), CoverImage, CategoryId, Tags, IsFeatured, IsPublished, PublishDate, AuthorId |
| **Category** | Name (e.g. الفريق الأول، الناشئين، الانتقالات، المنتخبات، تقارير) |
| **Tag** | Name, Slug |
| **Comment** | ArticleId, UserId, Body, CreatedAt, IsApproved |
| **Match** | HomeTeamId, AwayTeamId, Date, Competition, Result (1-0), Status (قادمة/مؤجلة/انتهت) |
| **Player** | Name, Position, Number, Nationality, Photo, TeamId |
| **Standing** | TeamId, Played, Won, Drawn, Lost, GF, GA, Points, Season |
| **Team** | Name, Logo, HomeStadium |

## 3) الأدوار والصلاحيات
- **Admin** — إدارة كاملة (مقالات، مباريات، لاعبين، أقسام، موافقة التعليقات)
- **Editor/كاتب** — نشر المقالات فقط
- **مشترك** — تعليقات فقط
- تخصيص `ApplicationUser` (الاسم، الصورة) بدل `IdentityUser`

## 4) الصفحات والمسارات

| المسار | الصفحة |
|---|---|
| `/` | الرئيسية: الخبر الرئيسي + عاجل + أحدث الأخبار + ترتيب الدوري + المباراة القادمة |
| `/news/{slug}` | تفاصيل الخبر مع التعليقات ومشاركة اجتماعية |
| `/category/{slug}` | أرشيف قسم مع ترقيم صفحات |
| `/matches` / `/standings` | جدول المباريات والنتائج + ترتيب الدوري |
| `/players` | قائمة لاعبي المريخ |
| `/search?q=` | بحث في العناوين والنصوص |
| `/Admin/*` | لوحة إدارة (رابط منفصل) |

## 5) التصميم (Tailwind 4)
- **الهوية**: الأحمر المريخي (القلعة الحمراء) على أساس أسود/أبيض — عبر `@theme` في `app.css`
- **RTL كامل**: `dir="rtl"` + `lang="ar"`، خط عربي (مثل Cairo/Tajawal من Google Fonts)
- ترويسة علوية (logo + قائمة أقسام)، شريط عاجل (ticker)، كرت أخبار، سايدبار
- **ملاحظة**: فئات RTL منطقية جاهزة في Tailwind 4 (`ms-`, `me-`, `ps-`, `pe-`)

## 6) خطة التنفيذ على مراحل

| المرحلة | المهام |
|---|---|
| **1. التأسيس** | تهيئة نموذج `Article`/`Category` + Migrations + Seed بيانات أولية (أقسام) |
| **2. الواجهة العامة** | إعادة بناء `_Layout.cshtml` بهوية RedCastle + RTL + الصفحة الرئيسية |
| **3. الأخبار** | قائمة + تفاصيل + تصنيفات + بحث + ترقيم صفحات |
| **4. الرياضة** | المباريات، النتائج، الترتيب، اللاعبون |
| **5. التعليقات** | إضافة + موافقة مشرف + Anti-forgery |
| **6. لوحة الإدارة** | Area باسم Admin + CRUD + رفع صور + تفويض بالأدوار |
| **7. تحسينات** | Image uploads (IFormFile→wwwroot/uploads)، Validation، SEO (Slug/Meta)، ثم اختبار وتشغيل Tailwind build |

## 7) خطوة البداية
المرحلة الأولى: إنشاء النماذج والـ Migration الخاصة بالأقسام والأخبار، ثم بناء الهيكل والـ Layout.

هل تريد أن أبدأ بتنفيذ المرحلة الأولى الآن؟