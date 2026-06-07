# 🚗 Car Service Tracker — Backend Context

> ไฟล์นี้สำหรับให้ AI อ่านเพื่อเข้าใจ context ของ backend project ทั้งหมด
> อัปเดตล่าสุด: มิถุนายน 2569

---

## 📌 Project Overview

| รายการ | รายละเอียด |
|--------|------------|
| ชื่อ Project | Car Service Tracker |
| วัตถุประสงค์ | REST API สำหรับระบบติดตามประวัติซ่อมบำรุงรถยนต์ |
| ภาษา | C# |
| Framework | ASP.NET Core 8 Web API |
| Pattern | Controller → Service → Repository (EF Core) |
| Database | Supabase (PostgreSQL) |
| Auth | LINE Login OAuth 2.0 + JWT |
| Notification | LINE Messaging API (Flex Message) |
| Background Jobs | AWS Lambda + EventBridge |
| Deploy | Render.com (Free tier) |

---

## 🛠 Tech Stack

```
Framework   : .NET 8 (ASP.NET Core Web API)
ORM         : Entity Framework Core 8
Database    : Supabase PostgreSQL (Npgsql)
Auth        : LINE Login OAuth 2.0 → JWT Bearer Token
Notification: LINE Messaging API
Export      : QuestPDF (PDF generation)
Deploy      : Render.com
```

### NuGet Packages

```
Npgsql.EntityFrameworkCore.PostgreSQL     8.0.10
Microsoft.AspNetCore.Authentication.JwtBearer  8.0.10
Swashbuckle.AspNetCore                    6.8.1
Microsoft.Extensions.Http
QuestPDF                                  (Phase 2)
Amazon.Lambda.Core                        (Lambda only)
```

---

## 📁 Folder Structure

```
carservice-tracker-backend/
├── Controllers/
│   ├── AuthController.cs          # LINE OAuth + JWT
│   ├── CarsController.cs          # CRUD รถ
│   ├── ServiceLogsController.cs   # CRUD ประวัติซ่อม
│   ├── DashboardController.cs     # สรุป stats
│   ├── NotificationsController.cs # ตั้งค่าแจ้งเตือน
│   └── ExportController.cs        # PDF, CSV
│
├── Models/                        # ตรงกับ Supabase tables
│   ├── User.cs
│   ├── Car.cs
│   ├── ServiceLog.cs
│   └── NotificationLog.cs
│
├── DTOs/                          # รับ/ส่งข้อมูลกับ Frontend
│   ├── Auth/
│   │   ├── LineCallbackDto.cs
│   │   └── TokenResponseDto.cs
│   ├── Cars/
│   │   ├── CreateCarDto.cs
│   │   ├── UpdateCarDto.cs
│   │   └── CarResponseDto.cs
│   ├── ServiceLogs/
│   │   ├── CreateServiceLogDto.cs
│   │   └── ServiceLogResponseDto.cs
│   └── Dashboard/
│       └── DashboardSummaryDto.cs
│
├── Services/                      # Business logic
│   ├── LineAuthService.cs         # LINE OAuth flow
│   ├── JwtService.cs              # สร้าง/ตรวจสอบ JWT
│   ├── CarService.cs              # logic รถ
│   ├── ServiceLogService.cs       # logic ประวัติซ่อม
│   ├── DashboardService.cs        # aggregate queries
│   └── ExportService.cs           # QuestPDF
│
├── Data/
│   └── AppDbContext.cs            # EF Core DbContext
│
├── Middleware/
│   └── JwtMiddleware.cs           # validate JWT ทุก request
│
├── Helpers/
│   └── ApiResponse.cs             # standard response format
│
├── appsettings.json               # production config (ค่าว่าง)
├── appsettings.Development.json   # local config (ใส่ใน .gitignore)
└── Program.cs                     # entry point + DI + middleware
```

---

## 🗄 Database Schema

### Table: users
```sql
id                  uuid        PK default gen_random_uuid()
line_uid            text        UNIQUE NOT NULL
display_name        text
picture_url         text
phone               text
line_messaging_uid  text
notify_enabled      boolean     default true
notify_days_before  int         default 7
role                text        default 'user'
created_at          timestamptz default now()
updated_at          timestamptz default now()
```

### Table: cars
```sql
id              uuid        PK default gen_random_uuid()
user_id         uuid        FK → users.id ON DELETE CASCADE
brand           text        NOT NULL
model           text        NOT NULL
year            int
car_type        text        NOT NULL  -- sedan|pickup|van|motorcycle
fuel_type       text        NOT NULL  -- gasoline|hybrid|ev
color_hex       text        NOT NULL  -- #RRGGBB
color_name      text        NOT NULL
license_plate   text
province        text
current_mileage int         default 0
is_active       boolean     default true
created_at      timestamptz default now()
updated_at      timestamptz default now()
```

### Table: service_logs
```sql
id                  uuid          PK default gen_random_uuid()
car_id              uuid          FK → cars.id ON DELETE CASCADE
service_type        text          NOT NULL
-- oil|tire|brake|filter|battery|electrical|inspection|other
service_date        date          NOT NULL
mileage_at_service  int
cost                decimal(10,2)
garage_name         text
notes               text
receipt_url         text
next_due_date       date
next_due_mileage    int
notified            boolean       default false
created_at          timestamptz   default now()
updated_at          timestamptz   default now()
```

### Table: notification_logs
```sql 
id              uuid        PK default gen_random_uuid()
user_id         uuid        FK → users.id ON DELETE CASCADE
car_id          uuid        FK → cars.id ON DELETE SET NULL
service_log_id  uuid        FK → service_logs.id ON DELETE SET NULL
channel         text        NOT NULL  -- line|email
message         text
sent_at         timestamptz default now()
status          text        default 'sent'  -- sent|failed
```

### RLS Policy
ทุก table เปิด Row Level Security
user เข้าถึงได้เฉพาะข้อมูลของตัวเองผ่าน `current_setting('app.user_id', true)`

---

## 🔐 Authentication Flow

```
1. Frontend redirect → LINE OAuth URL
   GET https://access.line.me/oauth2/v2.1/authorize
     ?response_type=code
     &client_id={LINE_CLIENT_ID}
     &redirect_uri={CALLBACK_URL}
     &scope=profile openid
     &state={RANDOM_STATE}

2. LINE redirect กลับมา → /auth/callback?code=xxx&state=xxx

3. Frontend ส่ง code มาที่ .NET
   POST /api/auth/line/callback
   { "code": "xxx", "state": "xxx" }

4. .NET แลก code → LINE access token
   POST https://api.line.me/oauth2/v2.1/token

5. .NET ดึง LINE profile
   GET https://api.line.me/v2/profile

6. .NET upsert user ลง Supabase

7. .NET สร้าง JWT แล้วส่งกลับ Frontend
   { "accessToken": "eyJ...", "expiresIn": 604800 }

8. Frontend เก็บ JWT ใน httpOnly cookie หรือ localStorage
   ส่งทุก request ใน Header: Authorization: Bearer {token}

9. JwtMiddleware ตรวจสอบ token ทุก request
```

---

## 🔗 API Endpoints

### Auth
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | /api/auth/line/callback | ❌ | LINE OAuth callback |
| POST | /api/auth/refresh | ❌ | Refresh JWT |
| GET | /api/auth/me | ✅ | ดูข้อมูล user |
| PUT | /api/auth/me | ✅ | แก้ไขข้อมูล user |

### Cars
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | /api/cars | ✅ | รายการรถทั้งหมด |
| POST | /api/cars | ✅ | เพิ่มรถใหม่ |
| GET | /api/cars/:id | ✅ | รายละเอียดรถ |
| PUT | /api/cars/:id | ✅ | แก้ไขรถ |
| DELETE | /api/cars/:id | ✅ | ลบรถ (soft delete) |
| GET | /api/cars/:id/services | ✅ | ประวัติซ่อมของรถ |

### Service Logs
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | /api/services | ✅ | บันทึกซ่อมใหม่ |
| GET | /api/services/:id | ✅ | รายละเอียด log |
| PUT | /api/services/:id | ✅ | แก้ไข log |
| DELETE | /api/services/:id | ✅ | ลบ log |

### Dashboard & Others
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | /api/dashboard/summary | ✅ | สรุป dashboard |
| GET | /api/settings/notifications | ✅ | ดูตั้งค่าแจ้งเตือน |
| PUT | /api/settings/notifications | ✅ | อัปเดตตั้งค่า |
| POST | /api/settings/notifications/test | ✅ | ทดสอบส่ง LINE |
| GET | /api/export/pdf/:carId | ✅ | Export PDF |
| GET | /api/export/csv/:carId | ✅ | Export CSV |

---

## 📦 Standard Response Format

### Success
```json
{
  "success": true,
  "data": { },
  "message": "สำเร็จ"
}
```

### Error
```json
{
  "success": false,
  "error": "ข้อความ error",
  "code": "ERROR_CODE"
}
```

### HTTP Status Codes
| Status | ความหมาย |
|--------|----------|
| 200 | สำเร็จ |
| 201 | สร้างสำเร็จ |
| 400 | ข้อมูลไม่ถูกต้อง |
| 401 | ไม่มี / token หมดอายุ |
| 403 | ไม่มีสิทธิ์ |
| 404 | ไม่พบข้อมูล |
| 500 | Server error |

---

## 🌿 Environment Variables

### appsettings.Development.json (local)
```json
{
  "ConnectionStrings": {
    "Supabase": "Host=db.xxxx.supabase.co;Database=postgres;Username=postgres;Password=PASSWORD;SSL Mode=Require;Trust Server Certificate=true"
  },
  "Jwt": {
    "Secret": "minimum-32-characters-secret-key",
    "Issuer": "car-service-tracker",
    "Audience": "car-service-tracker-client",
    "ExpiryDays": 7
  },
  "Line": {
    "ClientId": "LINE_CHANNEL_ID",
    "ClientSecret": "LINE_CHANNEL_SECRET",
    "CallbackUrl": "http://localhost:3000/auth/callback",
    "ChannelAccessToken": "MESSAGING_API_TOKEN"
  },
  "Supabase": {
    "Url": "https://xxxx.supabase.co",
    "ServiceRoleKey": "eyJ..."
  },
  "AllowedOrigins": ["http://localhost:3000"]
}
```

### Render.com Environment Variables (production)
```
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=http://+:10000
ConnectionStrings__Supabase=Host=...
Jwt__Secret=...
Jwt__Issuer=car-service-tracker
Jwt__Audience=car-service-tracker-client
Jwt__ExpiryDays=7
Line__ClientId=...
Line__ClientSecret=...
Line__CallbackUrl=https://your-app.vercel.app/auth/callback
Line__ChannelAccessToken=...
Supabase__Url=https://xxxx.supabase.co
Supabase__ServiceRoleKey=eyJ...
AllowedOrigins__0=https://your-app.vercel.app
```

---

## 📋 Coding Conventions

### Naming
```
Controllers   : PascalCase + "Controller" suffix
Services      : PascalCase + "Service" suffix
DTOs          : PascalCase + "Dto" suffix
Models        : PascalCase (ตรงกับ table แต่ใช้ PascalCase)
Variables     : camelCase
Constants     : UPPER_SNAKE_CASE
```

### Model ↔ Database Mapping
```csharp
// Model property → Database column
public string DisplayName { get; set; }  → display_name
public Guid UserId { get; set; }         → user_id
public bool IsActive { get; set; }       → is_active
```

### Service Pattern
```csharp
// Controller รับ request → validate → ส่งต่อ Service
// Service มี business logic → เรียก DbContext
// DbContext คุย PostgreSQL

public class CarService
{
    private readonly AppDbContext _db;
    public CarService(AppDbContext db) { _db = db; }

    public async Task<Car?> GetByIdAsync(Guid id, Guid userId)
    {
        return await _db.Cars
            .Where(c => c.Id == id && c.UserId == userId && c.IsActive)
            .FirstOrDefaultAsync();
    }
}
```

### Dependency Injection (Program.cs)
```csharp
builder.Services.AddScoped<ILineAuthService, LineAuthService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<ICarService, CarService>();
builder.Services.AddScoped<IServiceLogService, ServiceLogService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
```

---

## ⚠️ ข้อควรระวัง

1. **RLS Supabase** — ทุก query ต้อง filter ด้วย `user_id` เสมอ ป้องกัน user เห็นข้อมูลกัน
2. **Soft Delete** — ลบรถใช้ `is_active = false` ไม่ลบจริง เพราะ service_logs อ้างอิงอยู่
3. **JWT Secret** — ต้องยาวอย่างน้อย 32 ตัวอักษร เก็บใน env variable เท่านั้น
4. **Render.com Free** — service sleep หลังไม่มี traffic 15 นาที ใช้ Lambda ping `/health` ทุก 14 นาที
5. **LINE ChannelAccessToken** — ใช้ Long-lived token สำหรับ Messaging API ไม่ใช่ short-lived
6. **appsettings.Development.json** — อยู่ใน `.gitignore` ห้าม commit ขึ้น git เด็ดขาด
7. **CORS** — อนุญาตเฉพาะ origin ที่กำหนดใน `AllowedOrigins` เท่านั้น

---

## 🔨 ลำดับการพัฒนา

```
✅ Step 1: Supabase setup + Database schema
🔨 Step 2: Folder structure + NuGet packages
⬜ Step 3: appsettings + Program.cs
⬜ Step 4: Models + AppDbContext
⬜ Step 5: JwtService + JwtMiddleware
⬜ Step 6: LineAuthService + AuthController
⬜ Step 7: CarService + CarsController
⬜ Step 8: ServiceLogService + ServiceLogsController
⬜ Step 9: DashboardService + DashboardController
⬜ Step 10: NotificationsController
⬜ Step 11: ExportService + ExportController (Phase 2)
⬜ Step 12: Deploy to Render.com
```

---

## 🚀 การรัน Project

```bash
# Development
cd carservice-tracker-backend
dotnet run

# URL
http://localhost:5000
http://localhost:5000/swagger  ← Swagger UI

# Build
dotnet build

# Test
dotnet test
```

---

*Last updated: June 2026 | Version 1.0*