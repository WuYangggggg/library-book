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
├── docs/                        ← 项目文档（32 份 .md，含审计报告）
│   ├── 01~10                ← 设计阶段文档（各 1 份主文档 + 1 份审计）
│   ├── 11-开发前一致性总审计.md  + 复核
│   ├── 12-脚手架与Sprint0记录.md + 审计
│   ├── 13-用户端主链路开发记录.md + 审计
│   ├── 14-管理端全部功能.md       + 审计
│   ├── 15-集成打磨与演示准备.md    + 审计
│   ├── 16-功能完善与体验优化记录.md + 审计
│   └── 项目任务板与迭代记录.md
├── prototype/                   ← 静态原型（开发参考）
│   └── static-v1/ (9 个页面 + CSS)
├── src/
│   └── SeatBooking/
│       ├── SeatBooking.sln
│       └── SeatBooking.Web/
│           ├── Controllers/     ← Home, Seats, Bookings, Admin
│           ├── Models/
│           │   ├── Entities/    ← User, Seat, Booking, Admin
│           │   ├── ViewModels/  ← Home, SeatList, BookingCreate, MyBookings, AdminLogin, AdminBookings, AdminSeats, AdminStats, SeatEdit
│           │   └── Enums/       ← SeatStatus, BookingStatus
│           ├── Services/        ← IUser/ISeat/IAdmin/IBooking/IStats 接口+实现
│           ├── Filters/         ← AdminAuthorizeAttribute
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
- ✅ Sprint 0 审计放行 — docs/12-审计
- ✅ Sprint 1 实现 + 审计放行 — docs/13 + docs/13-审计
- ✅ Sprint 2 实现 + 审计放行 — docs/14-管理端全部功能 + docs/14-管理端与权限开发-审计
- ✅ Sprint 3 实现 + 审计放行 — docs/15 + docs/15-审计
- ✅ Sprint 4 实现 + 审计放行 — docs/16-功能完善与体验优化记录 + docs/16-审计
- ✅ Sprint 5 联调测试与缺陷闭环 — docs/16-联调测试与缺陷闭环

## 已实现范围

### Sprint 0（已完成）
- 项目脚手架搭建、EF Core Code First 数据模型、首次迁移
- 4 张表 (Users, Seats, Bookings, Admins) + 4 个索引
- 种子数据：4 名体验用户、9 个座位（3 区域 × 3 座位）、1 名管理员
- 用户端 3 个页面（首页、座位列表、座位详情）
- 管理端 4 个页面（登录、预约管理 stub、座位管理 stub、统计 stub）
- 体验用户 Session 切换 / 管理员 Session 登录

### Sprint 1（已完成）
- **预约表单页** P04：座位摘要卡片 + 日期选择（默认当天）+ 3 个固定时段（上午/下午/晚上）
- **预约提交**：冲突校验（Service 层双重检测 + 数据库唯一索引）+ 事务写入（Booking INSERT + Seat UPDATE）
- **我的预约页** P05：当前用户预约卡片列表（座位号/区域/时段/状态标签）；空状态引导文案"去选座"；**取消预约**（确认弹窗 → Booking→Cancelled + Seat→Available）
- **BaseController**：统一注入 ViewBag.Users 供导航栏下拉使用
- **时段定义**：上午 08:00~12:00 / 下午 13:00~17:00 / 晚上 18:00~21:00（3 个固定时段）
- **异常场景**：E01~E11 全覆盖（座位不存在/冲突/维护中/软删除、预约不存在/权限/重复取消、时段/日期校验、DB 异常、默认用户）

### Sprint 2（已完成）
- **管理端 Session 拦截器** `AdminAuthorizeAttribute`：未登录访问 `/Admin/*` 自动跳转登录页
- **预约管理页** P07：全部预约表格 + 日期/状态/区域组合筛选 + 管理员"结束"操作（Booking→已结束 + Seat→空闲）
- **座位管理页** P08：全部座位表格（含已停用）；弹窗新增/编辑；停用软删除（待使用预约检查）；维护状态切换（空闲↔维护中）
- **统计看板页** P09：今日预约总数 / 待使用数 / 已结束数 / 已取消数（4 个统计卡片）+ 座位利用率（带进度条）+ 区域预约分布表 + 时段预约分布表
- **管理员登录/退出**：Session 认证 + BCrypt 密码验证
- **异常场景**：E13~E19 全覆盖（登录失败、未登录拦截、结束已取消、停用有预约座位、编号重复、切换维护已预约、无数据）

### Sprint 3（已完成）
- **全链路回归测试**：立项单 12 条验收标准逐条通过
- **异常场景验证**：E01~E19 全部 19 条覆盖（18 条活跃 + E12 已废弃）
- **种子数据确认**：4 用户 + 9 座位 + 1 管理员写入正确
- **页面 UI 微调**：预约时段切换为 Bootstrap btn-check 按钮样式；座位管理区域字段改为下拉选择
- **空状态页面**：新用户"我的预约"显示引导文案 + 去选座按钮
- **未登录拦截/账号隔离**：已验证通过

### Sprint 4（已完成）
- **Admin Logout Session 修正**：`Session.Clear()` → `Session.Remove()`，退出后保留用户端 CurrentUserId
- **状态颜色统一**：用户端/管理端预约状态 3 色区分（待使用=蓝、已完成/已结束=绿、已取消=灰）
- **文档-代码对齐**：docs/14 默认补足项与实际代码一致化
- **确认弹窗 Bootstrap Modal**：替换浏览器原生 `confirm()`，中文编码兼容所有浏览器
- **Toast 通知系统**：TempData 消息以自动消失 Toast 展示（成功 3s/错误 5s），替换静态 alert 警告栏
- **管理端结束操作确认**：EndBooking 操作复用确认弹窗机制
- **表单提交加载保护**：提交后按钮置灰 + spinner + "处理中..."，防重复提交，覆盖全部 8 种表单场景
- **管理端手机端卡片布局**：预约管理 + 座位管理在 <768px 自动切换为卡片展示，筛选栏全宽适配，操作按钮等宽排列
- **统计页图表化**：Chart.js 柱状图（区域分布）+ 环形图（时段分布），替代纯数字表格
- **页面标题统一**：全站 `<title>` 中文化，Admin Login 标签去冗余
- **管理端操作日志**：OperationLog 实体 + EF Migration + 6 种操作自动记录，可审计追溯
- **统计页日期范围筛选**：自定义日期区间查询，数字卡片 + 图表联动更新
- **操作日志筛选分页**：按操作类型/管理员/日期筛选，分页导航
- **首页统计概览**：今日预约数/空闲座位/可用座位总数数字卡片

## 自动化测试

### 前置要求

- Node.js (>=18) + npm
- Microsoft Edge（系统已安装）

### 安装

```bash
npm install -D @playwright/test
```

### 运行 Playwright 自动点击烟雾测试

```bash
npx playwright test --reporter=list
```

覆盖 7 条测试：用户端 3 条（首页/座位列表/用户切换+我的预约）+ 管理端 3 条（登录页/登录提交/未登录拦截）+ 关键规则 1 条（座位详情）。

### 运行脚本烟雾测试

```bash
# PowerShell（内联）
powershell -ExecutionPolicy Bypass -Command "try { $r = Invoke-WebRequest -Uri 'http://localhost:5126/' -UseBasicParsing -TimeoutSec 10; if ($r.StatusCode -eq 200) { Write-Host 'PASS' } } catch { Write-Host 'FAIL' }"
```

覆盖 5 条 HTTP 200 校验：首页/隐私政策/座位列表/我的预约/管理员登录。

### 测试报告

详细测试结果见 `docs/16-联调测试与缺陷闭环.md`。

## 已知限制

- 用户端使用体验账号切换，无真实密码体系
- 管理端 Session 内存存储，服务重启后需重新登录
- 统计数据实时查询，不做预聚合
- 不涉及扫码签到、消息推送、支付等扩展功能
- 本地 LocalDB 运行，未配置服务器部署
- BaseController 统一设置 ViewBag.Users 增加了管理端页面的冗余查询（不影响功能，后续可优化）
