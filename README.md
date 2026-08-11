# موقع المريخ — بوابة الأخبار والرياضة

<div dir="rtl">

موقع رياضي لنادي المريخ يشمل: الأخبار، الفئات، المباريات، الترتيب، الفرق، اللاعبين، ونظام تسجيل دخول مع لوحة تحكم للإدارة.

## الحسابات الجاهزة (تتولد تلقائياً عند أول تشغيل)

| الدور | البريد الإلكتروني | كلمة المرور | الصلاحيات |
|-------|-------------------|--------------|-----------|
| Admin | `admin@redcastle.com` | `Admin@123456` | الوصول الكامل لكل أقسام لوحة التحكم |
| Editor | أنشئه من لوحة التحكم | — | إدارة المحتوى (المقالات والمباريات وغيرها) |

> **ملاحظة:** حساب `Admin` يتولد تلقائياً عند أول تشغيل للتطبيق مع الأدوار `Admin` و `Editor`. لتسجيل مستخدم جديد استخدم رابط التسجيل، ثم امنحه دور `Editor` أو `Admin` من قاعدة البيانات مباشرةً (جدول `AspNetUserRoles`).

## المتطلبات

- [.NET SDK 10](https://dotnet.microsoft.com/download) أو أحدث
- [Node.js](https://nodejs.org/) (18+) مع `npm` — لبناء ملفات CSS عبر Tailwind
- MySQL (5.7+) — لإعداد الاتصال جرّب [XAMPP](https://www.apachefriends.org/) أو استخدم MySQL محلياً

## التشغيل محلياً (MacOS / Linux / Windows)

1. **إنشاء قاعدة البيانات:** تأكد أن MySQL يعمل وأنه موجود مستخدم `root`، ثم أنشئ قاعدة بيانات فارغة:

   ```sql
   CREATE DATABASE WelcomeApplication CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
   ```

2. **تعديل سلسلة الاتصال** في `WebApplication1/appsettings.json`:

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Port=3306;Database=WelcomeApplication;Uid=root;Pwd=12345678;"
   }
   ```

   > استبدل `Uid` و `Pwd` ببيانات مستخدم MySQL عندك. يمكنك أيضاً وضعها في `appsettings.Development.json` أو User Secrets لتجنب رفعها للـ Git.

3. **بناء ملفات CSS (Tailwind):**

   ```bash
   cd WebApplication1
   npm install
   npm run build
   ```

   - `npm run dev` لبناء تلقائي أثناء التطوير.
   - ملف `wwwroot/css/output.css` الناتج **لا يُرفع للـ Git** ويجب بناؤه قبل النشر.

4. **تشغيل التطبيق:**

   ```bash
   dotnet restore
   dotnet run --project WebApplication1
   ```

   - التطبيق يبدأ على: `http://localhost:5287`
   - عند أول تشغيل تُنفَّذ الهجرات (`MigrateAsync`) تلقائياً وتُبنى جداول قاعدة البيانات وتتولد الأدوار وحساب الأدمن.
   - لوحة التحكم: `http://localhost:5287/Admin`
   - لتسجيل الدخول: `http://localhost:5287/Identity/Account/Login`

## هيكل المشروع

```
WebApplication1/
├── Areas/Admin/            # لوحة التحكم (Controllers + Views)
│   ├── Controllers/        # Dashboard, Articles, Categories, Matches, Standings, Teams, Players
│   └── Views/
├── Controllers/            # صفحات الزوار (Home, Articles, Matches, ...)
├── Models/                 # Article, Category, Match, Standing, Team, Player
├── ViewModels/             # نماذج لوحة التحكم
├── Data/ApplicationDbContext.cs
├── Services/               # DbInitializer, FileService, SlugService, CategoryService
├── wwwroot/css/            # app.css (المصدر) + output.css (مبني بـ Tailwind)
└── Migrations/
```

## النشر (Deploy)

### 1) النشر على خادم Windows / Linux

```bash
# من جذر المشروع: بناء CSS أولاً
cd WebApplication1 && npm install && npm run build && cd ..

dotnet publish WebApplication1/WebApplication1.csproj -c Release -o ./publish
```

ثم انقل مجلد `publish` إلى الخادم وشغّل:

```bash
cd publish
# Linux / macOS:
ASPNETCORE_URLS="http://0.0.0.0:8080" ./WebApplication1
# Windows:
set ASPNETCORE_URLS=http://0.0.0.0:8080
WebApplication1.exe
```

مهم على الخادم:
- اضبط `DefaultConnection` في `appsettings.Production.json` أو عبر متغير بيئة:
  ```bash
  export ConnectionStrings__DefaultConnection="Server=...;Database=WelcomeApplication;Uid=...;Pwd=...;"
  ```
- حدد `AllowedHosts` باسم الدومين الخاص بك في إعدادات الإنتاج.
- تُنشأ قاعدة البيانات تلقائياً عند أول تشغيل — لا حاجة لتشغيل `dotnet ef database update` يدوياً.

### 2) النشر خلف Nginx / Apache (Linux)

- شغّل التطبيق مع `ASPNETCORE_URLS=http://127.0.0.1:5000` واعمل **Reverse Proxy** إلى المنفذ 5000.
- مثال Nginx:

  ```nginx
  server {
      listen 80;
      server_name example.com;
      location / {
          proxy_pass http://127.0.0.1:5000;
          proxy_set_header Host $host;
          proxy_set_header X-Real-IP $remote_addr;
          proxy_set_header X-Forwarded-Proto $scheme;
      }
  }
  ```

- لضمان استمرار التشغيل بعد إعادة تشغيل الخادم استخدم **systemd**:

  ```ini
  # /etc/systemd/system/redcastle.service
  [Unit]
  Description=Red Castle Web App
  After=network.target

  [Service]
  WorkingDirectory=/var/www/redcastle/publish
  ExecStart=/usr/bin/dotnet WebApplication1.dll
  Environment=ASPNETCORE_URLS=http://127.0.0.1:5000
  Restart=always

  [Install]
  WantedBy=multi-user.target
  ```

  ثم: `sudo systemctl enable --now redcastle`

### 3) ملاحظات النشر

- **الصور المرفوعة** تُحفظ في `wwwroot/uploads` — احرص على نسخها احتياطياً، وارفع صلاحيات الكتابة للمجلد في حال النشر على Linux.
- **HTTPS:** استخدم شهادة SSL (مثل Let's Encrypt عبر Certbot) مع Nginx؛ إذ لا يفرض التطبيق HTTPS تلقائياً.
- تحديث قاعدة البيانات عند وجود هجرات جديدة يتم تلقائياً عند كل تشغيل عبر `DbInitializer.InitializeAsync`.

## الأوامر المفيدة

| الأمر | الوصف |
|-------|--------|
| `npm run build` | بناء CSS للإنتاج (Tailwind minified) |
| `npm run dev` | مراقبة CSS وإعادة البناء عند كل تعديل |
| `dotnet build` | ترجمة المشروع |
| `dotnet run --project WebApplication1` | تشغيل التطبيق محلياً |
| `dotnet ef migrations add <Name>` | إنشاء هجرة جديدة |

</div>
