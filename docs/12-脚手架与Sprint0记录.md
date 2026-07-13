# 12 — 脚手架与 Sprint0 实施记录

## 概述
- **日期**: 2026-07-13
- **任务**: Sprint 0 代码生成 — 搭建 ASP.NET Core MVC 项目骨架、创建 EF Core 数据模型和种子，验证构建和启动
- **基于**: docs/07-目录结构设计.md、docs/09-关键链路详细设计.md

## 实施步骤

### 步骤 1: 安装 NuGet 包
```
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package BCrypt.Net-Next
```
- EF Core 9.0.5 (匹配 .NET 9 SDK 9.0.312)
- BCrypt.Net-Next 4.2.0 (用于管理员密码哈希)

### 步骤 2: 创建数据模型
| 文件 | 说明 |
|------|------|
| `Models/Enums/SeatStatus.cs` | Available=0, Booked=1, Maintenance=2 |
| `Models/Enums/BookingStatus.cs` | Pending=0, Completed=1, Cancelled=2 |
| `Models/Entities/User.cs` | Id, Name (unique), DisplayName, Bookings nav |
| `Models/Entities/Seat.cs` | Id, SeatNumber, Area, Description, IsActive, Status, Bookings nav |
| `Models/Entities/Booking.cs` | Id, UserId, SeatId, BookingDate, StartTime, EndTime, Status, CreatedAt |
| `Models/Entities/Admin.cs` | Id, Username (unique), PasswordHash |

### 步骤 3: 创建 DbContext
- `Data/AppDbContext.cs` — DbSet for 4 entities
- 配置了 4 个索引: IX_Users_Name (unique), IX_Admins_Username (unique), IX_Bookings_UserId, IX_Bookings_Unique_Active (filtered WHERE Status=0)
- Booking ↔ User 和 Booking ↔ Seat 的外键关系

### 步骤 4: 创建 SeedData (`Data/SeedData.cs`)
- 4 个体验用户: zs001(张三), ls002(李四), ww003(王五), zl004(赵六)
- 9 个座位: 3 个区域 × 3 个座位，编号 A-01~C-03
- 1 个管理员: admin / 123456 (BCrypt 哈希)

### 步骤 5: Service 层
| 接口 | 实现 | 方法 |
|------|------|------|
| IUserService | UserService | GetAllUsersAsync, GetDefaultUserAsync |
| ISeatService | SeatService | GetSeatsAsync(area), GetSeatDetailAsync, GetAllSeatsAsync, CreateSeat, UpdateSeat, SoftDelete, ToggleMaintenance |
| IAdminService | AdminService | ValidateAsync(username, password) |
| IBookingService | — | stub (Sprint 1) |
| IStatsService | — | stub (Sprint 2) |

### 步骤 6: ViewModel 层
- `HomeViewModel` — CurrentUserName + Users 列表
- `SeatListViewModel` — Seats + SelectedArea + Areas
- `AdminLoginViewModel` — Username + Password + 验证注解

### 步骤 7: Controller 层
- `HomeController` — Index (自动选首个用户), SwitchUser (POST)
- `SeatsController` — Index (按区域筛选), Detail
- `AdminController` — Login (GET/POST), Bookings, Seats, Stats, Logout (POST)

### 步骤 8: View 层
| 布局 | 说明 |
|------|------|
| `_LayoutUser.cshtml` | 用户端导航栏 + 用户切换下拉框 |
| `_LayoutAdmin.cshtml` | 管理端导航栏 (预约/座位/统计) + 退出按钮 |
| `_LayoutAdmin.Slim.cshtml` | 简化版布局 (仅用于 P06 登录页) |

| 页面 | 路由 |
|------|------|
| Home/Index | `/` — 体验用户选择卡 |
| Seats/Index | `/Seats` — 座位列表 (区域筛选, 状态徽章) |
| Seats/Detail | `/Seats/Detail/{id}` — 座位详情卡 |
| Admin/Login | `/Admin/Login` — 管理员登录表 |
| Admin/Bookings | `/Admin/Bookings` — stub |
| Admin/Seats | `/Admin/Seats` — stub |
| Admin/Stats | `/Admin/Stats` — stub |

### 步骤 9: 布局选择逻辑 (`_ViewStar t.cshtml`)
- Admin + Login + 未登录 → `_LayoutAdmin.Slim`
- Admin (已登录) → `_LayoutAdmin`
- 其他 → `_LayoutUser`

### 步骤 10: Program.cs 配置
- `AddDbContext<AppDbContext>` — SQL Server LocalDB
- `AddDistributedMemoryCache` + `AddSession` (30 分钟超时)
- DI 注入: IUserService, ISeatService, IAdminService
- 启动时自动执行 `Database.Migrate()` + `SeedData.InitializeAsync()`

### 步骤 11: EF Core 迁移
```
dotnet ef migrations add InitialCreate
```
创建了 4 张表、4 个索引、2 个外键，包含 IX_Bookings_Unique_Active 的过滤索引 clause `WHERE [Status] = 0`。

### 步骤 12: 数据库创建
```
dotnet ef database update
```
LocalDB `SeatBooking` 库创建成功，所有表和索引验证通过。

### 步骤 13: 运行验证
```
dotnet run
```
- 迁移: "No migrations were applied. The database is already up to date."
- 种子: 4 users + 9 seats + 1 admin 成功插入
- 监听: `http://localhost:5126`
- 构建: 0 warnings, 0 errors

## 基准配置

### 连接字符串
```
Server=(localdb)\MSSQLLocalDB;Database=SeatBooking;Trusted_Connection=True;TrustServerCertificate=True
```

### 种子数据
| 用户 | 登录名 | 展示名 |
|------|--------|--------|
| 张三 | zs001 | 张三 |
| 李四 | ls002 | 李四 |
| 王五 | ww003 | 王五 |
| 赵六 | zl004 | 赵六 |

| 座位 | 区域 | 描述 | 初始状态 |
|------|------|------|----------|
| A-01~A-03 | 二楼自习区 | 靠窗/有电源/标准 | 空闲 |
| B-01~B-03 | 三楼阅览区 | 靠窗/有电源/标准 | 空闲 |
| C-01~C-03 | 四楼电脑区 | 靠窗/有电源/标准 | 空闲 |

### 管理员
| 账号 | 密码 |
|------|------|
| admin | 123456 |

## 已知的骨架偏差
1. **IBookingService / IStatsService**: 仅创建了空接口，Sprint 1/2 实现
2. **Admin 后台 stub 页面**: Bookings/Seats/Stats 仅显示占位文本
3. **Bootstrap CDN**: 使用 CDN 而非本地 lib 目录 (减少初始模板体积)
4. **Session 认证**: Admin 使用 Session 而非 Identity，匹配设计
