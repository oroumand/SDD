# Route Contract

| Route | Access | Behavior |
|---|---|---|
| `GET /health` | anonymous | `200 OK` و متن `Healthy` |
| `GET /` | anonymous | فهرست نوشته‌های قابل انتشار |
| `GET /Posts/{slug}` | anonymous | جزئیات published یا 404 |
| `GET /Admin` | authenticated | فهرست همه نوشته‌ها |
| `GET/POST /Admin/Login` | anonymous | ورود مدیر |
| `POST /Admin/Logout` | authenticated | پایان session |
| `GET/POST /Admin/Create` | authenticated | ایجاد |
| `GET/POST /Admin/Edit/{id}` | authenticated | ویرایش |
| `GET/POST /Admin/Delete/{id}` | authenticated | حذف |

