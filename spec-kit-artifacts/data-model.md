# Data Model: SimpleBlog

## Post

| Field | Type | Rule |
|---|---|---|
| Id | int | primary key |
| Title | string | required, 3..160 |
| Slug | string | required, 3..180, normalized, unique |
| Summary | string | optional, max 320 |
| Content | string | required, 1..20000 |
| IsPublished | bool | default false |
| PublishedAtUtc | DateTimeOffset? | required for public visibility |
| CreatedAtUtc | DateTimeOffset | set on create |
| UpdatedAtUtc | DateTimeOffset | set on create/update |

## Admin credential

admin یک entity دامنه نیست. email و password فقط از configuration امن محیط
خوانده می‌شوند و cookie شامل claimهای Name و Role است.

## Invariants

1. `Slug == SlugPolicy.Normalize(Slug)`
2. slug در فایل store بدون حساسیت به بزرگی حروف یکتا است.
3. public visibility فقط با published flag و زمان رسیده برقرار است.
4. `UpdatedAtUtc >= CreatedAtUtc`
5. هیچ credential خامی در فایل Post یا log ذخیره نمی‌شود.
6. تغییر فایل JSON با write-to-temp و atomic replace انجام می‌شود.
