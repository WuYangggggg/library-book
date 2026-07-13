# 12 — 脚手架与 Sprint0 实施记录 — 审计

> 审计范围：docs/12-脚手架与Sprint0记录.md 与 src/SeatBooking/ 实际产出的对比验证
> 审计时间：2026-07-13

---

## A. 总体判断

**判断：有条件放行 ✅ (需处理 1 项必改 + 3 项优化)**

Sprint 0 完成质量高。代码骨架严格对齐 docs/07~09 的设计，4 项 P0 阻塞（B01~B04）全部清零，9 项 P1 修订中 8 项已在 Sprint 0 处理（R02 实际已在 HomeController 实现而非拖到 Sprint 1）。`dotnet build` 0 errors, `dotnet run` 可启动访问。所有在 Sprint 0 范围内的任务卡（T00-01~T00-13）均有对应产出。

**须在进入 Sprint 1 前修复 1 个必改项：任务板 Sprint 0 状态需从"📋 待开发"全部更新为"✔️ 已完成"，并补充验证结果。**

---

## B. P0/P1 解决情况核对

| ID | 问题 | 状态 | 代码验证 |
|----|------|:----:|----------|
| **B01** | Seat 表架构分歧 | ✅ 方案A | `Seat.cs` 含独立 `IsActive(bit)` + `Status(int 0~2)`，与 08-doc 一致；迁移 `IsActive` 列类型 bit，`Status` 列类型 int |
| **B02** | T21-06 幽灵任务 | ✅ 废弃 | 任务板 T21-06 标注 `[已废弃]` |
| **B03** | 异常编号混乱 | ✅ 修复 | T11-13(E01~E11)、T21-15(E13~E19)、T31-02(E01~E19) 已对齐 |
| **B04** | 验证列全部为空 | ✅ 补充 | 任务板头部新增"本轮验证图例"(✅/❌/—) |
| **R01** | UserService 缺失 | ✅ 已补 | `Services/IUserService.cs` + `Services/UserService.cs`，DI 注册于 Program.cs L20 |
| **R02** | CurrentUserName 写入 | ✅ 已补 | `HomeController.Index` L26: `SetString("CurrentUserName", defaultUser.DisplayName)` |
| **R03** | Slim 布局缺失 | ✅ 已补 | `Views/Shared/_LayoutAdmin.Slim.cshtml` 存在 |
| **R09** | README 里程碑 | ✅ 已补 | README §当前阶段 含 Sprint 0~3 列表 + §已实现范围 |

---

## C. 发现清单

### 必改项（1 项）

| # | 发现 | 位置 | 说明 |
|---|------|------|------|
| F01 | **任务板 Sprint 0 卡片状态未更新** | `项目任务板与迭代记录.md` L75-88 | Sprint 0 全部 13 张卡片仍显示"📋 待开发"，验证列全为"—"。实际代码已全部完成，应将状态更新为"✔️ 已完成"并补充验证结果 |

### 建议优化（3 项）

| # | 发现 | 位置 | 建议 |
|---|------|------|------|
| S01 | **SeedData 座位数 = 9，但 T00-08 验收标准写"8 座位"** | `SeedData.cs` L27-44 vs 任务板 L82 | 建议将 T00-08 验收标准从"8 座位"更新为"9 座位（3 区域 × 3 座位）"以匹配实际 |
| S02 | **SeatsController.Detail 未过滤 IsActive** | `SeatsController.cs` L33 | `GetSeatDetailAsync(id)` 未加 `.Where(s => s.IsActive)`，访问已停用座位时会显示详情页。建议在 `SeatService.GetSeatDetailAsync` 中增加 IsActive 检查，或保留现状由 Controller 层处理 404 |
| S03 | **任务板 Sprint 0 统计行显示完成率 0%** | 任务板 L90 | 应更新为 `✔️ 13 已完成` / **完成率：100%** |

---

## D. 代码-设计一致性核对

### D1. 实体层 vs 08-数据库设计

| 表 | 字段 | 08-doc | 代码 | 结果 |
|----|------|--------|------|:----:|
| Seat | IsActive | bit, 有 | bit | ✅ |
| Seat | Status | int(0~2), 枚举 | int, SeatStatus enum(0~2) | ✅ |
| Booking | Status | int(0~2), 枚举 | int, BookingStatus enum(0~2) | ✅ |
| Booking | 外键 UserId/SeatId | NoAction 级联 | NoAction | ✅ |
| Admin | Username | nvarchar(50), unique | unique index | ✅ |
| User | Name | nvarchar(50), unique | unique index | ✅ |
| Booking | IX_Bookings_Unique_Active | filtered WHERE Status=0 | 迁移中 `HasFilter("[Status] = 0")` | ✅ |

### D2. 枚举值 vs 08-doc §6

| 枚举 | 08-doc | 代码 | 结果 |
|------|--------|------|:----:|
| SeatStatus.Available | 0 | 0 | ✅ |
| SeatStatus.Booked | 1 | 1 | ✅ |
| SeatStatus.Maintenance | 2 | 2 | ✅ |
| BookingStatus.Pending | 0 | 0 | ✅ |
| BookingStatus.Completed | 1 | 1 | ✅ |
| BookingStatus.Cancelled | 2 | 2 | ✅ |

### D3. Service 层 vs 09-doc §9.3

| Service | 09-doc 方法 | 代码实现 | 结果 |
|---------|-------------|----------|:----:|
| IUserService | GetAllUsers, GetDefaultUser | 2/2 | ✅ |
| ISeatService | GetSeats(area), GetSeatDetail, GetAllSeats, CreateSeat, UpdateSeat, SoftDeleteSeat, ToggleMaintenance | 7/7 | ✅ |
| IAdminService | Validate(username, password) | 1/1 | ✅ |

### D4. Controller Action vs 09-doc §9.2

| Controller | 09-doc 列出的 Action | 代码 | 结果 |
|------------|----------------------|------|:----:|
| HomeController | Index, SwitchUser, Privacy | 3/3 | ✅ |
| SeatsController | Index, Detail | 2/2 | ✅ |
| AdminController | Login(GET+POST), Bookings, Seats, Stats, Logout(POST) | 6/6 | ✅ |

### D5. 种子数据 vs 08-doc §4

| 数据 | 规格 | 代码 | 结果 |
|------|------|------|:----:|
| 体验用户 | 4 人 | 张三/李四/王五/赵六 | ✅ |
| 座位数 | 8 (T00-08) / 9 (实际) | 3区域×3=9 | ⚠️ S01 |
| 管理员 | admin/123456 | BCrypt 哈希 | ✅ |

### D6. NuGet 包 vs 10-doc + 12-doc

| 包 | 版本 | 代码 | 结果 |
|----|------|------|:----:|
| Microsoft.EntityFrameworkCore.SqlServer | 9.0.5 | 9.0.5 | ✅ |
| BCrypt.Net-Next | 4.2.0 | 4.2.0 | ✅ |
| Microsoft.NET.Sdk.Web | net9.0 | net9.0 | ✅ (从 .NET 8 升级) |

### D7. 迁移 vs 08-doc §10

| 检查项 | 期望 | 迁移代码 | 结果 |
|--------|------|----------|:----:|
| 4 张表 | Users, Seats, Bookings, Admins | 4/4 | ✅ |
| 4 个索引 | IX_Users_Name(unique), IX_Admins_Username(unique), IX_Bookings_UserId, IX_Bookings_Unique_Active(filtered) | 4/4 | ✅ |
| 2 个外键 | UserId→Users, SeatId→Seats, NoAction | NoAction | ✅ |

---

## E. 放行条件检查

### 必要条件

| # | 条件 | 是否满足 | 说明 |
|---|------|:--------:|------|
| 1 | `dotnet build` 0 errors | ✅ | docs/12 记录确认 |
| 2 | `dotnet run` 可启动 | ✅ | docs/12 记录确认 |
| 3 | 数据库表已创建 | ✅ | `dotnet ef database update` 成功 |
| 4 | 种子数据已写入 | ✅ | 4 用户 + 9 座位 + 1 管理员 |
| 5 | P0 阻塞全部清零 | ✅ | B01~B04 全部处理 |
| 6 | Sprint 0 13 张任务卡全部有产出 | ✅ | 代码与 12-doc 核对一致 |
| 7 | 任务板 Sprint 0 卡片状态标记完成 | ❌ F01 | 全部仍显示"📋 待开发" |

### 放行判断

**当前：No-Go（1 项必改未达门槛）**

修复 F01（更新任务板 Sprint 0 卡片状态 + 统计行 + 验证结果）后，自动转为 Go，可进入 Sprint 1。

---

## 附：Sprint 0 已实现文件清单

```
src/SeatBooking/
├── SeatBooking.sln
└── SeatBooking.Web/
    ├── Program.cs                           # DI + Session + Migrate + Seed
    ├── SeatBooking.Web.csproj               # net9.0, EF 9.0.5, BCrypt 4.2.0
    ├── appsettings.json                     # LocalDB 连接串
    ├── Controllers/
    │   ├── HomeController.cs                # Index + SwitchUser + Privacy
    │   ├── SeatsController.cs               # Index(filter) + Detail
    │   └── AdminController.cs               # Login + Bookings/Seats/Stats + Logout
    ├── Models/
    │   ├── Entities/
    │   │   ├── User.cs                      # Id, Name(unique), DisplayName
    │   │   ├── Seat.cs                      # Id, SeatNumber, Area, Description, IsActive, Status
    │   │   ├── Booking.cs                   # Id, UserId, SeatId, BookingDate, StartTime, EndTime, Status, CreatedAt
    │   │   └── Admin.cs                     # Id, Username(unique), PasswordHash
    │   ├── Enums/
    │   │   ├── SeatStatus.cs                # Available=0, Booked=1, Maintenance=2
    │   │   └── BookingStatus.cs             # Pending=0, Completed=1, Cancelled=2
    │   └── ViewModels/
    │       ├── HomeViewModel.cs             # CurrentUserName + Users
    │       ├── SeatListViewModel.cs         # Seats + SelectedArea + Areas
    │       └── AdminLoginViewModel.cs       # Username + Password
    ├── Services/
    │   ├── IUserService.cs / UserService.cs # GetAllUsersAsync, GetDefaultUserAsync
    │   ├── ISeatService.cs / SeatService.cs # 7 methods
    │   ├── IAdminService.cs / AdminService.cs # ValidateAsync
    │   ├── IBookingService.cs               # 空接口（Sprint 1）
    │   └── IStatsService.cs                 # 空接口（Sprint 2）
    ├── Data/
    │   ├── AppDbContext.cs                  # 4 DbSets + 4 indexes + 2 FKs
    │   └── SeedData.cs                      # 4 用户 + 9 座位 + 1 管理员
    ├── Migrations/
    │   └── 20260713062040_InitialCreate.cs  # 4 表 + 4 索引 + 2 外键
    └── Views/
        ├── _ViewImports.cshtml
        ├── _ViewStart.cshtml                # 布局选择逻辑
        ├── Shared/
        │   ├── _LayoutUser.cshtml           # 用户端布局
        │   ├── _LayoutAdmin.cshtml          # 管理端布局
        │   ├── _LayoutAdmin.Slim.cshtml     # 简化布局（登录页）
        │   └── Error.cshtml
        ├── Home/
        │   └── Index.cshtml                 # 用户选择首页
        ├── Seats/
        │   ├── Index.cshtml                 # 座位列表（区域筛选）
        │   └── Detail.cshtml                # 座位详情
        └── Admin/
            ├── Login.cshtml                 # 管理员登录
            ├── Bookings.cshtml              # stub
            ├── Seats.cshtml                 # stub
            └── Stats.cshtml                 # stub
```
