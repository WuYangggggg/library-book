# 图书馆座位预约系统 — SeatBook v1.0

基于 ASP.NET Core MVC (.NET 9) 的轻量图书馆座位预约系统，学生可在线查看座位、预约座位、取消预约；管理员可管理座位和预约记录、查看基础统计数据。

## 技术栈

| 技术 | 版本 | 用途 |
|------|------|------|
| ASP.NET Core MVC | .NET 9 | Web 框架 |
| Razor | .NET 9 | 视图引擎 |
| Entity Framework Core | 9.0.5 | ORM |
| SQL Server LocalDB | 本地版 | 数据库 |
| Bootstrap | 5.3 (CDN) | 前端 UI |
| BCrypt.Net-Next | 4.2.0 | 密码哈希 |

## 运行前提

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) (当前 SDK 9.0.312)
- SQL Server LocalDB（Visual Studio 安装时可选，或单独安装 [SQL Server Express LocalDB](https://learn.microsoft.com/zh-cn/sql/database-engine/configure-windows/sql-server-express-localdb)）
- Git

## 目录结构

```
library-book/
├── README.md
├── docs/                        ← 项目文档 (12 份)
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
│   ├── 11-开发前一致性总审计.md
│   ├── 12-脚手架与Sprint0记录.md
│   └── 项目任务板与迭代记录.md
├── prototype/                   ← 静态原型（开发参考）
│   └── static-v1/ (9 个页面 + CSS)
├── src/
│   └── SeatBooking/
│       ├── SeatBooking.sln
│       └── SeatBooking.Web/
│           ├── Controllers/     ← Home, Seats, Admin（Bookings 待 Sprint 1）
│           ├── Models/
│           │   ├── Entities/    ← User, Seat, Booking, Admin
│           │   ├── ViewModels/  ← Home, SeatList, AdminLogin
│           │   └── Enums/       ← SeatStatus, BookingStatus
│           ├── Services/        ← IUser/ISeat/IAdmin 接口+实现
│           ├── Data/
│           │   ├── AppDbContext.cs
│           │   └── SeedData.cs
│           ├── Migrations/      ← InitialCreate (2026-07-13)
│           ├── Views/
│           │   ├── Home/        ← Index.cshtml
│           │   ├── Seats/       ← Index.cshtml, Detail.cshtml
│           │   ├── Admin/       ← Login/Bookings/Seats/Stats
│           │   └── Shared/      ← _LayoutUser, _LayoutAdmin, _LayoutAdmin.Slim
│           ├── appsettings.json
│           └── Program.cs
└── .gitignore
```

## 快速启动

```bash
# 1. 克隆仓库
git clone https://github.com/WuYangggggg/library-book.git
cd library-book

# 2. 进入项目目录
cd src/SeatBooking/SeatBooking.Web

# 3. 还原依赖
dotnet restore

# 4. 创建并更新数据库（首次需安装 dotnet-ef）
dotnet tool install --global dotnet-ef
dotnet ef database update

# 5. 启动
dotnet run
```

访问 `http://localhost:5126` 进入首页。

## 演示账号

| 角色 | 账号 | 说明 |
|------|------|------|
| 学生 | 张三 / 李四 / 王五 / 赵六 | 体验账号，首页下拉切换，无需密码 |
| 管理员 | admin / 123456 | 访问 /Admin/Login 登录 |

## 当前阶段

- ✅ 项目立项 — docs/01
- ✅ 需求分析与 MVP 确认 — docs/02
- ✅ PRD Lite — docs/03
- ✅ 页面树与业务流程 — docs/04
- ✅ 页面卡与 UI 规范 — docs/05
- ✅ 静态原型 — prototype/static-v1/
- ✅ 系统设计 — docs/07
- ✅ 数据库设计 — docs/08
- ✅ 关键链路详细设计 — docs/09
- ✅ 开发准备与 Sprint 0 规划 — docs/10
- ✅ 开发前一致性审计 — docs/11 (47 项检查，含 4 项 P0 修复)
- ✅ Sprint 0（脚手架完成）— docs/12
- 🔜 Sprint 1（预约 + 管理端 CRUD）
- 🔜 Sprint 2（座位管理 + 统计）
- 🔜 Sprint 3（打磨 + 部署）

## 已实现范围

Sprint 0 (当前)：
- 项目脚手架搭建、EF Core Code First 数据模型、首次迁移
- 4 张表 (Users, Seats, Bookings, Admins) + 4 个索引
- 种子数据：4 名体验用户、9 个座位（3 区域 × 3 座位）、1 名管理员
- 用户端 3 个页面（首页、座位列表、座位详情）
- 管理端 4 个页面（登录、预约管理 stub、座位管理 stub、统计 stub）
- 体验用户 Session 切换 / 管理员 Session 登录

待 Sprint 1-3 实现：预约 CRUD、管理端 CRUD、统计看板、部署优化。

## 已知限制

- 用户端使用体验账号切换，无真实密码体系
- 管理端 Session 内存存储，服务重启后需重新登录
- 统计数据实时查询，不做预聚合
- 不涉及扫码签到、消息推送、支付等扩展功能
- 本地 LocalDB 运行，未配置服务器部署
