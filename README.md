# Api-SiteStore

نمونه‌ی فروشگاه API-First با ASP.NET Core که شامل دو پروژه است:

- `ApiSiteStore.Api`: ارائه API با JWT
- `ApiSiteStore.Mvc`: رابط کاربری MVC که از API استفاده می‌کند

## امکانات پیاده‌سازی‌شده

- معماری تمیز (لایه‌های Domain/Application/Infrastructure/Presentation)
- ثبت‌نام و ورود با JWT
- پروفایل کاربر (نیازمند توکن)
- لیست و جستجوی محصولات
- UI با سبک نزدیک به Digikala (هدر قرمز، کارت محصول، جستجو)

## Database Connection

Connection string پیش‌فرض API:

`Data Source=ALI\\ALINEWSQL;Initial Catalog=ApiSiteDb;Integrated Security=True;Encrypt=True;Trust Server Certificate=True`

> نکته امنیتی: برای محیط Production مقدار `Jwt:Key` را فقط از Secret Manager/Environment Variables تنظیم کنید و در صورت داشتن گواهی معتبر SQL مقدار `Trust Server Certificate` را `False` قرار دهید.

## اجرا

```bash
dotnet restore
dotnet build ApiSiteStore.sln
```

برای اجرای API:

```bash
dotnet run --project /tmp/workspace/Ali-GBaei/Api-SiteStore/src/ApiSiteStore.Api/ApiSiteStore.Api.csproj
```

برای اجرای MVC:

```bash
dotnet run --project /tmp/workspace/Ali-GBaei/Api-SiteStore/src/ApiSiteStore.Mvc/ApiSiteStore.Mvc.csproj
```
