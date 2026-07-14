# 数据库说明 — 图书馆座位预约系统

## 技术选型

| 项目 | 内容 |
|------|------|
| 数据库 | SQL Server LocalDB (`MSSQLLocalDB`) |
| ORM | Entity Framework Core 9.0.5 |
| 策略 | **Code First**（从 C# 实体类生成数据库表） |
| 迁移工具 | `dotnet-ef` CLI |

## 数据库连接串

定义于 `src/SeatBooking/SeatBooking.Web/appsettings.json`：

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=SeatBooking;Trusted_Connection=True;TrustServerCertificate=True"
}
```

## 实体关系

| 表名 | 说明 | 主要字段 |
|------|------|----------|
| `Users` | 体验学生用户 | Id (PK), Name (unique), DisplayName |
| `Seats` | 座位 | Id (PK), SeatNumber, Area, Description, IsActive (bit), Status (int 0~2) |
| `Bookings` | 预约记录 | Id (PK), UserId (FK→Users), SeatId (FK→Seats), BookingDate, StartTime, EndTime, Status (int 0~2), CreatedAt |
| `Admins` | 管理员 | Id (PK), Username (unique), PasswordHash (BCrypt) |
| `OperationLogs` | 操作日志 (Sprint 4 新增) | Id (PK), AdminName, Action, TargetType, TargetId, Detail, CreatedAt |

### SeatStatus 枚举

| 值 | 名称 | 含义 |
|:--:|------|------|
| 0 | Available | 空闲 |
| 1 | Booked | 已预约 |
| 2 | Maintenance | 维护中 |

### BookingStatus 枚举

| 值 | 名称 | 含义 |
|:--:|------|------|
| 0 | Pending | 待使用 |
| 1 | Completed | 已完成 / 已结束 |
| 2 | Cancelled | 已取消 |

## 首次建库建表

### 前提

- 已安装 .NET 9 SDK
- 已安装 SQL Server LocalDB（Visual Studio 可选组件，或单独安装）

### 步骤

```bash
# 1. 安装 dotnet-ef 全局工具（首次）
dotnet tool install --global dotnet-ef

# 2. 进入项目目录
cd src/SeatBooking/SeatBooking.Web

# 3. 应用迁移（自动建库 + 建表 + 种子数据）
dotnet ef database update
```

### 自动迁移机制

项目启动时 (`Program.cs` 第 46~50 行) 自动调用：

```csharp
context.Database.Migrate();          // 应用所有未执行的迁移
await SeedData.InitializeAsync(...); // 写入种子数据
```

因此，直接执行 `dotnet run` 也会自动完成建库和种子数据初始化。

## 种子数据

### 数据来源

`src/SeatBooking/SeatBooking.Web/Data/SeedData.cs`

### 体验学生账号（4 个）

| 登录名 | 显示名 | 说明 |
|--------|--------|------|
| zs001 | 张三 | 首页下拉切换，无需密码 |
| ls002 | 李四 | 同上 |
| ww003 | 王五 | 同上 |
| zl004 | 赵六 | 同上 |

### 座位（9 个）

3 个区域各 3 个座位：

| 区域 | 座位编号 | 描述 |
|------|----------|------|
| 二楼自习区 | A-01, A-02, A-03 | 靠窗 / 有电源 / 标准座位 |
| 三楼阅览区 | B-01, B-02, B-03 | 靠窗 / 有电源 / 标准座位 |
| 四楼电脑区 | C-01, C-02, C-03 | 靠窗 / 有电源 / 标准座位 |

所有座位初始状态：`IsActive = true, Status = Available(0)`

### 管理员账号（1 个）

| 用户名 | 密码 | 说明 |
|--------|------|------|
| admin | 123456 | BCrypt 哈希存储，访问 `/Admin/Login` 登录 |

## 迁移历史

| 迁移名称 | 创建时间 | 说明 |
|----------|----------|------|
| `InitialCreate` | 2026-07-13 | 4 表 (Users/Seats/Bookings/Admins) + 4 索引 + 2 外键 |
| `AddOperationLog` | 2026-07-13 | 新增 OperationLogs 表 |
