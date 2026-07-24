# Feature Specification: وبلاگ ساده آموزشی

**Feature Directory**: `002-simple-blog`  
**Created**: 2026-07-24  
**Status**: Approved

## Intent

ساخت یک وبلاگ ساده و قابل اجرا برای نشان‌دادن چرخه کامل SDD با Codex، Spec Kit
و .NET 10. محصول دو سطح دارد: سایت عمومی برای مطالعه نوشته‌های منتشرشده و پنل
مدیریت احراز هویت‌شده برای مدیریت چرخه عمر نوشته.

## Out of Scope

- ثبت‌نام عمومی کاربر
- دیدگاه، دسته‌بندی، برچسب و جست‌وجو
- ویرایشگر rich text و بارگذاری تصویر
- چندمستاجری، workflow تأیید چندمرحله‌ای و API عمومی
- deployment ابری و مقیاس تولیدی

## User Story 1 — مطالعه نوشته منتشرشده (P1)

کاربر ناشناس فهرست نوشته‌های منتشرشده را به‌ترتیب جدیدترین زمان انتشار می‌بیند و
می‌تواند جزئیات هر نوشته را با slug باز کند.

### Acceptance Scenarios

1. **Given** نوشته `IsPublished=true` و `PublishedAtUtc <= now` دارد،
   **When** فهرست عمومی باز می‌شود، **Then** عنوان، خلاصه و تاریخ آن دیده می‌شود.
2. **Given** نوشته draft است، **When** فهرست یا slug عمومی درخواست می‌شود،
   **Then** نوشته نمایش داده نمی‌شود و جزئیات آن 404 برمی‌گرداند.
3. **Given** زمان انتشار در آینده است، **When** کاربر عمومی سایت را می‌بیند،
   **Then** نوشته تا رسیدن زمان انتشار مخفی می‌ماند.

## User Story 2 — ورود مدیر (P1)

مدیر با credential پیکربندی‌شده وارد می‌شود و فقط پس از authentication به
صفحات `/Admin` دسترسی دارد.

### Acceptance Scenarios

1. **Given** کاربر ناشناس، **When** `/Admin` را درخواست می‌کند، **Then** به صفحه
   ورود با return URL هدایت می‌شود.
2. **Given** credential نادرست، **When** فرم ورود ارسال می‌شود، **Then** ورود رد
   و پیام عمومی نمایش داده می‌شود.
3. **Given** credential معتبر، **When** مدیر وارد می‌شود، **Then** session cookie
   امن ایجاد و dashboard نمایش داده می‌شود.
4. **Given** مدیر واردشده، **When** logout می‌کند، **Then** session پایان می‌یابد.

## User Story 3 — مدیریت نوشته (P1)

مدیر می‌تواند نوشته را بسازد، ویرایش کند، منتشر یا از انتشار خارج کند و حذف کند.

### Acceptance Scenarios

1. **Given** فرم معتبر، **When** مدیر نوشته را ذخیره می‌کند، **Then** نوشته با
   زمان ایجاد و به‌روزرسانی UTC ثبت می‌شود.
2. **Given** slug تکراری یا نامعتبر، **When** فرم ارسال می‌شود، **Then** ذخیره رد
   و validation message روشن نمایش داده می‌شود.
3. **Given** مدیر draft را منتشر می‌کند، **When** ذخیره کامل می‌شود، **Then**
   `IsPublished=true` و در صورت خالی‌بودن، `PublishedAtUtc=now` می‌شود.
4. **Given** نوشته منتشرشده، **When** از انتشار خارج می‌شود، **Then** از سایت
   عمومی ناپدید می‌شود.
5. **Given** درخواست حذف، **When** مدیر تأیید می‌کند، **Then** رکورد حذف می‌شود.

## Edge Cases

- عنوان و content خالی
- slug با فاصله، حروف بزرگ، کاراکتر غیرمجاز یا خط تیره‌های پی‌درپی
- slug تکراری بدون حساسیت به case
- زمان انتشار آینده
- دسترسی مستقیم ناشناس به create/edit/delete
- seed admin با password ضعیف یا config ناقص
- درخواست slug ناموجود
- ارسال هم‌زمان و violation index یکتا

## Functional Requirements

- **FR-001**: سیستم MUST فقط نوشته‌ای را عمومی کند که published و زمان آن رسیده باشد.
- **FR-002**: فهرست عمومی MUST نزولی بر اساس `PublishedAtUtc` مرتب شود.
- **FR-003**: جزئیات عمومی MUST draft و future post را 404 کند.
- **FR-004**: مسیر `/Admin` MUST به authentication نیاز داشته باشد.
- **FR-005**: صفحه login و logout MUST بدون authorization loop در دسترس باشند.
- **FR-006**: registration عمومی MUST وجود نداشته باشد.
- **FR-007**: credential مدیر MUST از configuration/secret خوانده شود.
- **FR-008**: Title MUST بین ۳ و ۱۶۰ کاراکتر باشد.
- **FR-009**: Slug MUST بین ۳ و ۱۸۰ کاراکتر، lowercase و شامل حروف/عدد/خط‌تیره باشد.
- **FR-010**: Slug MUST یکتا باشد.
- **FR-011**: Summary MUST حداکثر ۳۲۰ کاراکتر باشد.
- **FR-012**: Content MUST بین ۱ و ۲۰۰۰۰ کاراکتر باشد.
- **FR-013**: زمان‌های persistence MUST با UTC ذخیره شوند.
- **FR-014**: خروجی content MUST به‌صورت HTML-encoded نمایش داده شود.
- **FR-015**: mutationهای مدیریت MUST anti-forgery protection داشته باشند.
- **FR-016**: برنامه MUST روی .NET 10 build شود.
- **FR-017**: persistence MUST در یک فایل JSON محلی، thread-safe و با جایگزینی
  اتمیک فایل انجام شود.
- **FR-018**: مسیر ذخیره‌سازی MUST از configuration قابل تغییر و setup آن
  بدون migration یا سرویس بیرونی تکرارپذیر باشد.
- **FR-019**: رفتارهای draft leakage و admin protection MUST آزمون خودکار داشته باشند.
- **FR-020**: برنامه MUST health endpoint ساده برای smoke verification داشته باشد.

## Success Criteria

- `dotnet build` بدون خطا پایان می‌یابد.
- همه آزمون‌های خودکار موفق‌اند.
- smoke test مسیرهای `/health`, `/`, `/Admin`, login، create، publish و detail را
  پوشش می‌دهد.
- هیچ draft یا future post از مسیر عمومی قابل مشاهده نیست.
- هیچ مسیر mutation مدیریت برای ناشناس قابل دسترسی نیست.
- quickstart روی clone تازه قابل اجراست.

## Clarification Outcome

| سؤال | تصمیم |
|---|---|
| فرمت content | plain text؛ Razor آن را encode می‌کند |
| حذف | hard delete برای ساده‌ماندن مثال |
| نقش‌ها | فقط یک مدیر seedشده؛ registration عمومی ندارد |
| زمان‌بندی | future `PublishedAtUtc` پشتیبانی و تا موعد مخفی است |
| slug | مدیر وارد می‌کند، normalize و validate می‌شود، پس از انتشار هم قابل تغییر است |
| معماری | یک Razor Pages app؛ بدون لایه‌های نمایشی اضافی |
