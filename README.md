# 图书馆座位预约系统 — SeatBooking v1.0

基于 ASP.NET Core MVC (.NET 9) + SQL Server LocalDB 的轻量图书馆座位预约系统。学生可在线查看座位、预约座位、取消预约；管理员可管理座位和预约记录、查看统计图表、追溯操作日志。

## 技术栈

| 技术 | 版本 | 用途 |
|------|------|------|
| ASP.NET Core MVC | .NET 9 | Web 框架 |
| Razor | .NET 9 | 视图引擎 |
| Entity Framework Core | 9.0.5 | ORM (Code First) |
| SQL Server LocalDB | 本地版 | 数据库 |
| Bootstrap | 5.3 (CDN) | 前端 UI |
| Chart.js | 4.4 (CDN) | 统计图表 |
| BCrypt.Net-Next | 4.2.0 | 密码哈希 |
| Playwright | 1.61.1 | 自动化测试 |

## 功能清单

### 用户端（学生）

| 功能 | 页面 | 说明 |
|------|------|------|
| 首页与用户切换 | `/` | 显示今日预约数/空闲座位/可用座位，下拉切换体验账号 |
| 座位列表 | `/Seats` | 按区域筛选，显示 9 座位状态 |
| 座位详情 | `/Seats/Detail/{id}` | 座位编号、区域、描述、当前状态 |
| 提交预约 | `/Bookings/Create/{seatId}` | 选日期（当天起）+ 上午/下午/晚上 3 时段，冲突检测 |
| 我的预约 | `/Bookings/MyBookings` | 当前用户预约卡片列表，状态色标，可取消 |
| 取消预约 | — | Modal 确认 → 取消 → 座位释放 |

### 管理端（管理员）

| 功能 | 页面 | 说明 |
|------|------|------|
| 管理员登录 | `/Admin/Login` | BCrypt 密码验证，Session 登录 |
| 预约管理 | `/Admin/Bookings` | 全部预约 + 日期/状态/区域筛选 + 结束操作 |
| 座位管理 | `/Admin/Seats` | 新增/编辑/停用/切换维护，编号查重，停用检查 |
| 统计看板 | `/Admin/Stats` | 4 数字卡片 + Chart.js 柱状图/环形图 + 日期范围筛选 |
| 操作日志 | `/Admin/Logs` | 6 种操作记录，按操作类型/管理员/日期筛选 + 分页 |

### 异常场景覆盖

E01~E19（E12 已废弃）：座位不存在、预约冲突、维护中、软删除、预约不存在、权限校验、重复取消、时段/日期校验、DB 异常、默认用户、登录失败、未登录拦截、结束已取消、停用预约检查、编号重复、切换维护已预约、无数据。

## 页面清单

| 编号 | 页面 | 路由 | 角色 |
|:----:|------|------|:----:|
| P01 | 首页 | `/` | 用户 |
| P02 | 座位列表 | `/Seats` | 用户 |
| P03 | 座位详情 | `/Seats/Detail/{id}` | 用户 |
| P04 | 预约表单 | `/Bookings/Create/{seatId}` | 用户 |
| P05 | 我的预约 | `/Bookings/MyBookings` | 用户 |
| P06 | 管理员登录 | `/Admin/Login` | 管理员 |
| P07 | 预约管理 | `/Admin/Bookings` | 管理员 |
| P08 | 座位管理 | `/Admin/Seats` | 管理员 |
| P09 | 统计看板 | `/Admin/Stats` | 管理员 |
| P10 | 操作日志 | `/Admin/Logs` | 管理员 |
| — | 隐私政策 | `/Home/Privacy` | 公开 |

## 运行步骤

### 前提条件

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) (SDK 9.0.312)
- SQL Server LocalDB（Visual Studio 可选组件，或[单独安装](https://learn.microsoft.com/zh-cn/sql/database-engine/configure-windows/sql-server-express-localdb)）
- Git

### 快速启动

```bash
# 1. 克隆
git clone https://github.com/WuYangggggg/library-book.git
cd library-book

# 2. 进入项目目录
cd src/SeatBooking/SeatBooking.Web

# 3. 还原依赖
dotnet restore

# 4. 安装 EF 工具（首次）
dotnet tool install --global dotnet-ef

# 5. 应用迁移（自动建库 + 种子数据）
dotnet ef database update

# 6. 启动
dotnet run
```

访问 `http://localhost:5126`。

### 自动化测试（可选）

```bash
# 安装 Playwright（首次）
npm install -D @playwright/test

# 运行自动点击烟雾测试（需先启动服务器或使用 playwright.config.js webServer）
npx playwright test --reporter=list
```

## 数据库说明

详见 `database/README.md`。

**策略**：EF Core Code First。启动时自动执行迁移和种子数据。

**连接串**：`Server=(localdb)\MSSQLLocalDB;Database=SeatBooking;Trusted_Connection=True;TrustServerCertificate=True`

**迁移**：`InitialCreate` (4 表) + `AddOperationLog` (OperationLogs 表)

## 项目目录结构

```
library-book/
├── README.md                       ← 本文件
├── database/                       ← 数据库说明
│   └── README.md
├── docs/                           ← 项目文档（32+ 份 .md，含审计报告）
│   ├── 01~10/                     ← 设计阶段文档
│   ├── 11-开发前一致性总审计.md    ← 门禁审计
│   ├── 12~16/                     ← Sprint 0~5 阶段记录 + 审计
│   ├── 17-交付说明与项目复盘.md    ← 本交付文档
│   └── 项目任务板与迭代记录.md
├── prototype/                      ← 静态原型
│   └── static-v1/                 ← 9 个 HTML 页面 + CSS
├── src/
│   └── SeatBooking/
│       ├── SeatBooking.sln
│       └── SeatBooking.Web/
│           ├── Controllers/       ← Home, Seats, Bookings, Admin
│           ├── Models/
│           │   ├── Entities/      ← User, Seat, Booking, Admin, OperationLog
│           │   ├── ViewModels/    ← 9 个 ViewModel
│           │   └── Enums/         ← SeatStatus, BookingStatus
│           ├── Services/          ← 接口+实现（6 个 Service）
│           ├── Filters/           ← AdminAuthorizeAttribute
│           ├── Data/              ← AppDbContext + SeedData
│           ├── Migrations/        ← 2 次迁移
│           ├── Views/             ← Razor 视图
│           ├── wwwroot/           ← 静态资源
│           └── Program.cs         ← 入口
├── e2e/                            ← Playwright 测试
│   └── smoke.spec.js              ← 7 条自动点击烟雾测试
├── scripts/                        ← 辅助脚本
│   └── smoke-test.ps1             ← 5 条 HTTP 200 校验
├── playwright.config.js            ← Playwright 配置 (msedge)
├── package.json                    ← npm 依赖
└── .gitignore
```

## 演示账号

| 角色 | 账号/方式 | 说明 |
|------|-----------|------|
| 学生 | 张三 / 李四 / 王五 / 赵六 | 首页下拉切换，无需密码 |
| 管理员 | admin / 123456 | 访问 `/Admin/Login` 登录 |

## 已知限制

1. **学生无真实密码体系** — 使用体验账号 Session 切换，适用于教学演示
2. **Session 内存存储** — 服务重启后管理员需重新登录
3. **统计数据实时查询** — 海量数据时考虑预聚合或缓存
4. **本地 LocalDB** — 仅适用于开发/演示环境，生产需配置 SQL Server
5. **管理员 Logout 设计** — 仅清除管理端 Session (`IsAdminLoggedIn`, `AdminName`)，保留用户端 `CurrentUserId`，退出后访问用户端不会自动重置
6. **BaseController 冗余查询** — 管理端页面也执行了 `GetAllUsersAsync()`（约 4ms），不影响功能
7. **未覆盖预约提交流程端到端测试** — Playwright 当前 7 条测试未覆盖"选座→提约→验证"完整链路
8. **GitHub 推送不稳定** — 已知网络问题，Gitee 推送正常

## 最终提交

| 项目 | 内容 |
|------|------|
| 最终提交 | `004c2c8` (docs: delivery handover - README final, database/ init guide, docs/17 project retrospective) |
| 最终标签 | `v1.0-final` |
| 构建状态 | `dotnet build` 0 errors, 0 warnings |
| 测试结果 | Playwright 7/7 PASS, HTTP Smoke 5/5 PASS, 兼容性测试 PASS |
