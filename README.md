# 图书馆座位预约系统 — SeatBook v1.0

基于 ASP.NET Core MVC (.NET 8) 的轻量图书馆座位预约系统，学生可在线查看座位、预约座位、取消预约；管理员可管理座位和预约记录、查看基础统计数据。

## 技术栈

| 技术 | 版本 | 用途 |
|------|------|------|
| ASP.NET Core MVC | .NET 8 | Web 框架 |
| Razor | .NET 8 | 视图引擎 |
| Entity Framework Core | 8.x | ORM |
| SQL Server LocalDB | 本地版 | 数据库 |
| Bootstrap | 5.3 | 前端 UI |

## 运行前提

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server LocalDB（Visual Studio 安装时可选，或单独安装 [SQL Server Express LocalDB](https://learn.microsoft.com/zh-cn/sql/database-engine/configure-windows/sql-server-express-localdb)）
- Git
- （可选）Visual Studio 2022 或 VS Code

## 目录结构

### 当前已存在（本阶段产物）

```
library-book/
├── README.md                    ← 本文件
├── docs/                        ← 项目文档
│   ├── 01-项目立项单.md
│   ├── 02-需求分析与MVP确认.md
│   ├── 03-PRD-Lite.md
│   ├── 04-页面树与业务流程.md
│   ├── 05-页面卡与UI规范.md
│   ├── 06-静态原型与原型评审.md
│   ├── 07-系统设计说明.md
│   ├── 08-数据库设计.md
│   ├── 09-关键链路详细设计.md
│   ├── 10-开发准备与Sprint0.md
│   └── 项目任务板与迭代记录.md
├── prototype/                   ← 静态原型（开发参考）
│   └── static-v1/
│       ├── index.html
│       ├── seats.html
│       ├── seat-detail.html
│       ├── booking-create.html
│       ├── my-bookings.html
│       ├── admin-login.html
│       ├── admin-bookings.html
│       ├── admin-seats.html
│       ├── admin-stats.html
│       └── css/style.css
└── .gitignore
```

### 后续计划 / 待生成（Sprint 0~3 逐步创建）

```
SeatBooking/                     ← 解决方案根目录（待 .sln）
├── SeatBooking.Web/             ← Web 项目（待 .csproj）
│   ├── Controllers/
│   │   ├── HomeController.cs
│   │   ├── SeatsController.cs
│   │   ├── BookingsController.cs
│   │   └── AdminController.cs
│   ├── Models/
│   │   ├── Entities/ (User.cs, Seat.cs, Booking.cs, Admin.cs)
│   │   ├── ViewModels/ (9 个)
│   │   └── Enums/ (SeatStatus.cs, BookingStatus.cs)
│   ├── Services/ (接口 + 实现，共 8 文件)
│   ├── Data/
│   │   ├── AppDbContext.cs
│   │   └── SeedData.cs
│   ├── Views/
│   │   ├── Home/Index.cshtml
│   │   ├── Seats/ (Index.cshtml, Detail.cshtml)
│   │   ├── Bookings/ (Create.cshtml, MyBookings.cshtml)
│   │   ├── Admin/ (Login.cshtml, Bookings.cshtml, Seats.cshtml, Stats.cshtml)
│   │   └── Shared/ (_LayoutUser.cshtml, _LayoutAdmin.cshtml)
│   ├── wwwroot/
│   │   ├── css/site.css
│   │   └── js/site.js
│   ├── appsettings.json
│   └── Program.cs
└── SeatBooking.sln
```

## 快速启动（Sprint 0 完成后可用）

```bash
# 1. 克隆仓库
git clone https://github.com/WuYangggggg/library-book.git
cd library-book

# 2. 进入项目目录（待创建）
cd SeatBooking/SeatBooking.Web

# 3. 还原依赖
dotnet restore

# 4. 更新数据库（首次迁移）
dotnet ef database update

# 5. 启动
dotnet run
```

访问 `http://localhost:5000` 进入用户端首页。

## 演示账号

| 角色 | 账号 | 说明 |
|------|------|------|
| 学生 | 张三 / 李四 / 王五 / 赵六 | 体验账号，首页下拉切换，无需密码 |
| 管理员 | admin / 123456 | 访问 /Admin/Login 登录 |

## 当前阶段

- ✅ 项目立项完成
- ✅ 需求分析与 MVP 确认完成
- ✅ PRD Lite 完成
- ✅ 页面树与业务流程完成
- ✅ 页面卡与 UI 规范完成
- ✅ 静态原型完成
- ✅ 系统设计完成
- ✅ 数据库设计完成
- ✅ 关键链路详细设计完成
- ✅ 开发准备与 Sprint 0 规划完成
- 🔄 Sprint 0（开发起步）— 进行中

## 已实现范围

*本段落将在 Sprint 0~3 开发过程中持续更新。*

Sprint 0 前：完成全部设计文档与静态原型。
Sprint 0 目标：项目脚手架搭建、EF Core 数据层、首次迁移建库。

## 数据库初始化方式

采用 EF Core Code First 迁移。首次运行时执行：

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

SeedData 在 `AppDbContext` 的 `OnModelCreating` 或 `Program.cs` 中调用，随首次迁移自动写入初始用户、座位和管理员数据。

## 已知限制

- 用户端使用体验账号切换，无真实密码体系
- 管理端 Session 内存存储，服务重启后需重新登录
- 统计数据实时查询，不做预聚合
- 不涉及扫码签到、消息推送、支付等扩展功能
- 本地 LocalDB 运行，未配置服务器部署

---

*本文档在后续开发阶段按实际实现结果持续更新。*
