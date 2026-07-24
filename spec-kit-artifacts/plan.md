# Implementation Plan: وبلاگ ساده آموزشی

**Spec**: `specs/002-simple-blog/spec.md`  
**Date**: 2026-07-24  
**Amended**: 2026-07-24 — offline dependency decision

## Technical Context

- .NET SDK 10.0.300، target `net10.0`
- ASP.NET Core Razor Pages از shared framework
- cookie authentication با credential موجود در user-secrets/environment
- JSON persistence اتمیک با `System.Text.Json`
- xUnit برای unit/contract tests
- یک production project و یک test project

## Architecture

```text
HTTP/Razor Pages
├── Public Pages
│   ├── Index
│   └── Posts/Details
├── Admin Pages [AuthorizeFolder]
│   ├── Login / Logout
│   └── CRUD Posts
├── Application
│   ├── IClock / SystemClock
│   ├── SlugPolicy
│   └── AdminCredentialValidator
└── Persistence
    ├── IPostRepository
    └── JsonPostRepository
```

این ساختار عمداً تک‌پروژه‌ای است. repository در این مثال برای جداکردن contract
از storage و آزمون invariantهای انتشار ارزش واقعی دارد. `JsonPostRepository`
نوشتن را با lock و فایل موقت انجام می‌دهد و سپس فایل target را اتمیک جایگزین
می‌کند.

## Research Decision: EF/SQLite rejected for this artifact

طرح نخست EF Core 10، SQLite و ASP.NET Core Identity بود. restore بسته‌های NuGet
در محیط کنترل‌شده به‌دلیل نبود اتصال به `api.nuget.org` قابل تکرار نبود. از آنجا
که درخواست محصول «وبلاگ بسیار ساده و اولیه» است و database technology جزء intent
نیست، راه‌حل به اجزای درون shared framework .NET 10 تغییر کرد.

مزیت تصمیم تازه:

- clone تازه با SDK 10 و packageهای test موجود قابل build است؛
- فصل بر Spec، boundary، test و evidence متمرکز می‌ماند؛
- storage contract بعداً بدون تغییر UI با SQLite جایگزین می‌شود.

محدودیت:

- JSON store برای چند instance یا load تولیدی مناسب نیست؛
- credential پیکربندی‌شده جای identity provider سازمانی را نمی‌گیرد؛
- این trade-off باید در متن فصل صریح باشد.

## Data and Query Rules

- slug در repository بدون حساسیت به بزرگی حروف یکتا است.
- query عمومی همیشه شرط published و زمان رسیده را اعمال می‌کند.
- زمان‌ها UTC هستند.
- cloneهای entity از repository برگردانده می‌شوند تا mutation بیرون lock رخ ندهد.

## Security

- cookie authentication با HttpOnly و SameSite=Lax
- registration عمومی ندارد
- `/Admin` با convention محافظت می‌شود؛ Login anonymous
- credential از `Admin:Email` و `Admin:Password`
- مقایسه credential با SHA-256 و fixed-time equality انجام می‌شود
- anti-forgery پیش‌فرض Razor Pages
- content plain text و بدون `Html.Raw`

## Project Structure

```text
examples/SimpleBlog/
├── SimpleBlog.slnx
├── src/SimpleBlog/
│   ├── Data/
│   ├── Models/
│   ├── Services/
│   ├── Pages/Admin/
│   ├── Pages/Posts/
│   └── Program.cs
└── tests/SimpleBlog.Tests/
```

## Test Strategy

- unit tests برای SlugPolicy
- repository contract tests برای draft/future/public
- repository tests برای uniqueness، update و delete
- HTTP smoke test واقعی برای health، redirect admin، login و public behavior

## Constitution Check

- [x] امنیت پنل و secret management طراحی شده است.
- [x] scope ساده و آموزشی باقی مانده است.
- [x] requirements به test/smoke gate متصل‌اند.
- [x] pivot معماری با دلیل و محدودیت ثبت شده است.
- [x] build/test evidence پیش از نگارش فصل الزامی است.
