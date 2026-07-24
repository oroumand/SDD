# SimpleBlog

نمونه آموزشی کتاب «توسعه مبتنی بر مشخصات در عصر هوشواره» نوشته علیرضا ارومند.

## پیش‌نیاز

- .NET SDK 10

## راه‌اندازی

```powershell
dotnet restore SimpleBlog.slnx
dotnet build SimpleBlog.slnx --no-restore
dotnet user-secrets set "Admin:Email" "admin@example.com" --project src/SimpleBlog
dotnet user-secrets set "Admin:Password" "<A-Strong-Local-Password>" --project src/SimpleBlog
dotnet run --project src/SimpleBlog
```

نوشته‌ها به‌صورت اتمیک در `App_Data/posts.json` ذخیره می‌شوند. دو فرمان
`user-secrets` فقط برای محیط توسعه محلی‌اند و نباید با credential واقعی
production جایگزین شوند.

## آزمون

```powershell
dotnet test SimpleBlog.slnx
```

## مسیرها

- `/` سایت عمومی
- `/Admin/Login` ورود مدیر
- `/Admin` مدیریت نوشته‌ها
- `/health` بررسی سلامت
