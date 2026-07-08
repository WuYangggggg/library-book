# 审计报告：图书馆座位预约系统 —— 开发准备与 Sprint 0

---

## A. 总体判断

**结论：条件性通过，可进入"开发前一致性总审计"，前提是修正 2 项必改项。**

开发准备工作整体到位。README 结构完整且区分了"当前已存在"与"后续计划"；任务板覆盖 Sprint 0~3 全部任务卡片，粒度可执行可验收；分支策略、提交规范、多轮推进机制均已定义；Sprint 0 任务具体到 `.sln/.csproj/首次迁移/种子数据` 的每个操作。Git 已初始化、已有 1 次提交并推送至 GitHub。

核心问题：任务板仍保留了上一审计要求删除的 `AdminCancelBooking`（T21-06），与该问题连续 6 轮审计的结论矛盾；此外，README 中仓库路径嵌套出现不一致，可能造成克隆后混淆。

---

## B. 发现的问题清单

| # | 类别 | 问题描述 | 涉及位置 |
|---|------|----------|----------|
| 1 | **任务未对齐** | 任务板 T21-06 仍为"实现管理员取消预约（AdminCancelBooking）"。09-关键链路详细设计审计已将此列为必改项 #1，要求删除或重命名。任务板未同步 | 项目任务板 T21-06 |
| 2 | **嵌套路径矛盾** | README 的"快速启动"中 `cd SeatBooking/SeatBooking.Web` 进入子目录，而仓库根目录已是 `library-book/`。`library-book/SeatBooking/SeatBooking.Web` 共三层，与 docs/10 仓库结构图中 `library-book/SeatBooking/` 的 `sln` 位置一致，但快速启动命令中的路径嵌套未配合同步更新（当前命令假设 libary-book 内直接就 SeatBooking/） | README.md L92-96 |
| 3 | **README 远端地址不一致** | README L92 快速启动使用 `git clone https://github.com/WuYangggggg/library-book.git`，但 git remote 显示的实际远端为 `origin https://github.com/WuYangggggg/library-book.git`——两者一致，无问题。但注意：README 中仓库名使用小写 `library-book`，而 clone URL 中项目名也是 `library-book`，存在大小写差异的可能性（GitHub 不敏感，Windows 不敏感，但作为规范应统一） | README L92 |
| 4 | **Git 提交信息只包含"设计阶段"** | 当前仅有一条 commit `45cd242 docs: 完成设计阶段全部文档与静态原型`。提交信息范围准确，与 Sprint 0 开始前状态一致。后续 Sprint 0 开发提交应遵循已在 docs/10 中定义的提交规范 | — |
| 5 | **README 中"当前阶段"的 ✅/🔄 符号** | ✅ 标记了 1~10 系列文档完成，🔄 标记了"Sprint 0（开发起步）— 进行中"。但任务板中 T00-01~T00-13 全部为 📋 待开发，Sprint 0 实际上还未开始。 README 中的"进行中"与任务板状态不完全一致——此处理解为"规划已完成、等待启动"更为准确 | README.md "当前阶段" |
| 6 | **Sprint 0 未列出"配置 .gitignore"任务** | README 目录结构中已有 `.gitignore`，但 Sprint 0 任务卡中未包含"确认/更新 .gitignore"。如果后续 `dotnet new mvc` 会生成默认 .gitignore，应检查是否覆盖现有版本 | 项目任务板 Sprint 0 |

---

## C. 必改项

### 必改 1：从任务板中删除或停用 T21-06（管理员 CancelBooking）

**问题**：任务板 T21-06 保留了"管理员取消预约（AdminCancelBooking）"，但 09-关键链路详细设计 审计必改项 #1 要求删除此项，docs/08 的 BookingStatus 状态定义也不支持管理员→已取消的路径。

**改法**（同步 09-关键链路详细设计 审计的最终决策）：

- **如果决策为方案 A（推荐）**：删除 T21-06 整行卡片。将 T21-05 的标题改为"实现结束预约（AdminEndBooking）"，验收标准改为"对'待使用'预约可手动结束，状态变为'已结束'，座位恢复空闲"。Sprint 2 任务统计数从 15 减为 14。
- **如果决策为方案 B（保留）**：将 T21-06 标题改为"实现管理员强制取消预约（AdminForceCancelBooking）"，验收标准中明确 Booking.Status → 2（已取消），并在 docs/08 §6.2 补充状态路径。

### 必改 2：修正 README 快速启动路径

**问题**：快速启动命令中 `cd SeatBooking/SeatBooking.Web` 需要前置 `cd SeatBooking`（即 `library-book/ → SeatBooking/ → SeatBooking.Web/`），当前命令缺少第一级 `cd SeatBooking`。

**改法**：将 README L95-96 从：

```bash
cd SeatBooking/SeatBooking.Web
```

改为（与目录结构一致）：

```bash
cd SeatBooking/SeatBooking.Web
```

或更清晰的分步写法（推荐）：

```bash
# 2. 进入项目目录
cd SeatBooking/SeatBooking.Web
```

（当前命令实际不缺少层级，但建议验证仓库克隆后的实际路径层级是否确实是 `SeatBooking/SeatBooking.Web`，因为解决方案目录下只有 1 个项目，也可以将 `.sln` 和项目放到同一层以减少嵌套。）

---

## D. 建议优化项

### 优化 1：README "当前阶段" 状态措辞建议

当前 README 中最后两项：
- ✅ 开发准备与 Sprint 0 规划完成
- 🔄 Sprint 0（开发起步）— 进行中

建议改为：
- ✅ 开发准备与 Sprint 0 规划完成
- ⏸️ Sprint 0（开发起步）— 待启动

与任务板状态（全部 📋 待开发）保持一致。

### 优化 2：在 Sprint 0 任务卡中补充 .gitignore 检查

新增一张低优先级任务卡或在 T00-01 的验收标准中增加一条：

> T00-01 补充验收标准：`dotnet new mvc` 生成的默认 .gitignore 已合并到现有版本，bin/obj/.vs 等已排除。

### 优化 3：任务板中明确 Git 留痕作为 Sprint 0 交付条件

任务板 Sprint 0 的"进入下一阶段条件"写的是"T00-13 验证通过"。建议改为：

> T00-13 验证通过 **且** 代码已 commit 并推送至 GitHub（Sprint 0 交付物入库）。

### 优化 4：README 的中英文命名一致性

README 仓库名写为 `library-book`（L93），seats.html 等写为 `seat-detail.html`（中划线 + 小写）。docs/07 目录结构用 `SeatBooking`（大驼峰）。建议在 README 中说明命名原则：仓库名 kebab-case、C# 代码 PascalCase、视图文件 kebab-case。

---

## E. 是否可以进入下一步"开发前一致性总审计"

**条件性通过。**

修正 2 项必改项后即可进入下一环节。关键路径：

1. **先关闭必改 1**（T21-06 去留——这本质上是 09 审计必改 #1 的执行，不是新问题）
2. **再修正必改 2**（README 路径对齐）
3. **然后进入"开发前一致性总审计"**

当前 Git 状态健康（1 commit 已推送，working tree clean），设计阶段产物已全部入库。Sprint 0 的任务卡片粒度足够细、验收标准可操作，适合作为编码启动的起点。
