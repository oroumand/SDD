# Implementation Evidence: SimpleBlog

**Date**: 2026-07-24  
**SDK**: .NET 10.0.300  
**Runtime**: ASP.NET Core 10.0.8

## Restore

آفلاین و فقط از cache محلی:

```text
dotnet restore SimpleBlog.slnx --configfile NuGet.Config
Result: succeeded for application and test projects
```

## Build

```text
dotnet build SimpleBlog.slnx --no-restore
Build succeeded.
0 Warning(s)
0 Error(s)
```

## Automated tests

```text
dotnet test SimpleBlog.slnx --no-build
Passed: 10
Failed: 0
Skipped: 0
```

پوشش رفتاری:

- canonical slug و validation
- uniqueness بدون حساسیت به case
- create/update/delete در JSON repository
- draft visibility
- future post visibility
- public post visibility

## HTTP smoke test

برنامه واقعی روی `http://127.0.0.1:5267` اجرا شد.

| Check | Result |
|---|---|
| `GET /health` | 200, `Healthy` |
| anonymous `GET /Admin` | 302 به `/Admin/Login?ReturnUrl=%2FAdmin` |
| login با credential محیطی | موفق؛ مقصد نهایی 200 |
| create + publish با anti-forgery token | موفق؛ مقصد نهایی 200 |
| عنوان در home | دیده شد |
| `GET /posts/published-smoke-post-2` | 200 |
| محتوای نوشته در detail | دیده شد |

## Environment-specific finding

Data Protection پیش‌فرض Windows تلاش کرد key ring پروفایل کاربر را بخواند و در
sandbox با DPAPI/EventLog ناسازگار بود. plan اصلاح شد تا key ring محلی پروژه در
`App_Data/keys` و logging کنسول استفاده شود. keyهای local-development بدون
encryptor ذخیره می‌شوند؛ این تنظیم برای نمونه local است و در production باید با
key store و encryption مناسب جایگزین شود.

## Conclusion

Example meets build, test and main smoke gates. Production-scale database,
distributed locking and external identity provider remain explicitly out of scope.

