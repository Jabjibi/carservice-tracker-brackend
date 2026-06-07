# DEVLOG — Car Service Tracker Backend

บันทึกการพัฒนา backend ตามลำดับเวลา

---

## [2026-06-06] Project Setup

### สิ่งที่ทำ
- สร้าง ASP.NET Core 8 Web API project (`carservice-tracker-backend`)
- ตั้งค่า `.gitignore` ให้ครอบคลุม `bin/`, `obj/`, `appsettings.Development.json`
- สร้าง `CLAUDE.md` สำหรับให้ AI อ่าน context ของ project
- ติดตั้ง agent skills: `aspnet-core`, `dotnet-backend-patterns`

### การตัดสินใจ
- ใช้ Controller-based Web API (ไม่ใช้ Minimal API) เพราะ project มีหลาย endpoint
- Deploy บน Render.com (free tier)

---

## [2026-06-07] Environment & Database Setup

### สิ่งที่ทำ
- ตั้งค่า `appsettings.json` และ `appsettings.Development.json`
  - Connection string → Supabase PostgreSQL
  - JWT config (SecretKey, Issuer, Audience, ExpiryDays)
  - LINE Login config (ClientId, ClientSecret, CallbackUrl)
  - LINE Messaging API token
- เพิ่ม `appsettings.Development.json` ใน `.gitignore` ป้องกัน secret หลุด

### ติดตั้ง NuGet Packages
- `Npgsql.EntityFrameworkCore.PostgreSQL` 8.0.10
- `Microsoft.AspNetCore.Authentication.JwtBearer` 8.0.10

### สร้าง Models (ตรงกับ Supabase tables)
| File | Table | หมายเหตุ |
|------|-------|----------|
| `Models/User.cs` | `users` | LINE UID, notify settings |
| `Models/Car.cs` | `cars` | ข้อมูลรถ, soft delete ด้วย `is_active` |
| `Models/ServiceLog.cs` | `service_logs` | ประวัติซ่อม, next due date/mileage |
| `Models/NotificationLog.cs` | `notification_logs` | log การส่งแจ้งเตือน |

### สร้าง AppDbContext
- `Data/AppDbContext.cs` — register DbSet ทั้ง 4 tables
- กำหนด unique index บน `users.line_uid`
- กำหนด cascade delete ตาม schema

### แก้ไข Warnings (Qodana)
- เพิ่ม `[MaxLength]` บน string properties ทุกตัวเพื่อ performance
- ลบ redundant default value `= 0` บน `CurrentMileage` และ `Notified`

---

### สร้าง Extensions (Service Registration)
- `Extensions/DatabaseExtensions.cs` — register EF Core + Supabase connection
- `Extensions/JwtExtensions.cs` — register JWT Bearer authentication
- `Extensions/LineExtensions.cs` — register HttpClient สำหรับ LINE API (2 clients: LineAuth, LineOAuth)
- อัปเดต `Program.cs` ให้สะอาด เรียกผ่าน extension methods แทน

---

### สร้าง DTOs ครบทุก feature
- `DTOs/Auth/` — LineCallbackDto, TokenResponseDto
- `DTOs/Cars/` — CreateCarDto, UpdateCarDto, CarResponseDto
- `DTOs/ServiceLogs/` — CreateServiceLogDto, ServiceLogResponseDto
- `DTOs/Dashboard/` — DashboardSummaryDto, UpcomingServiceDto

### สร้าง Services
- `Services/JwtService.cs` — GenerateToken, GetUserIdFromToken
- `Services/LineAuthService.cs` — ExchangeCode, GetProfile, UpsertUser

### สร้าง AuthController
- `POST /api/auth/line/callback` — LINE OAuth → JWT
- `GET /api/auth/me` — ดูข้อมูล user (ต้อง auth)

### Helpers
- `Helpers/ApiResponse.cs` — standard response wrapper `{ success, message, data }`

---

## 📐 Coding Rules

### Naming
- **Controllers** — suffix `Controller`, route `api/[ชื่อ]` (lowercase)
- **Services** — suffix `Service`, register เป็น `Scoped`
- **DTOs** — suffix `Dto`, แยก folder ตาม feature
- **Models** — ตรงกับ table name, ใช้ `[Table]` และ `[Column]` attribute

### Pattern
- Controller → Service → DbContext (ห้าม Controller เรียก DbContext โดยตรง)
- Service รับ `userId` เป็น parameter ทุกครั้ง เพื่อป้องกัน user เข้าถึงข้อมูลคนอื่น
- Response ทุก endpoint ใช้ `ApiResponse<T>` เสมอ

### Validation
- ใช้ `[Required]`, `[MaxLength]` บน DTO ทุกตัว
- Controller ไม่ต้องเช็ค `ModelState` เองเพราะมี `[ApiController]` จัดการให้

### Error Handling
- Service return `null` เมื่อหาข้อมูลไม่เจอ
- Controller เช็ค null แล้ว return `NotFound(ApiResponse<T>.Fail(...))`

### Database
- ทุก query กรอง `userId` ก่อนเสมอ (RLS อยู่ใน Supabase แต่ filter ใน code ด้วย)
- Soft delete ด้วย `is_active = false` (ไม่ลบจริง)
- `CreatedAt` / `UpdatedAt` set ใน Service ไม่ใช่ใน Controller

---

## TODO ถัดไป

- [x] Register `AppDbContext` ใน `Program.cs`
- [x] Test database connection
- [x] สร้าง DTOs (Auth, Cars, ServiceLogs)
- [x] สร้าง `JwtService`
- [x] สร้าง `LineAuthService`
- [x] สร้าง `AuthController`
- [ ] สร้าง `CarService` + `CarsController`
- [ ] สร้าง `ServiceLogService` + `ServiceLogsController`
- [ ] สร้าง `DashboardService` + `DashboardController`
- [ ] ลบ `WeatherForecastController` ที่ไม่ได้ใช้
- [ ] git commit
