# Chinook 音乐商店 · SQL 练习

基于 **WinForms + SQLite + Dapper** 的入门练习项目。用经典 [Chinook](https://github.com/lerocha/chinook-database) 音乐商店样例库，通过点击按钮执行 SQL，在表格里看结果，并在底部阅读对应知识点说明。

> 学习路径：先点按钮看结果 → 再打开 `DatabaseManager.cs` 看同名方法里的 SQL 注释。

![主界面](docs/images/01-main.png)

---

## 功能一览

| 类型 | 内容 |
|------|------|
| 单表查询 | 全部艺术家、巴西客户、单价 > 0.99 的曲目 |
| 多表 JOIN | 专辑+艺术家、曲目+专辑+流派 |
| 聚合统计 | 流派曲目数、消费 TOP5 客户、专辑数 TOP10 艺人、最长曲目 TOP10 |
| 模糊搜索 | 按关键字搜艺术家专辑 / 客户消费 |
| 简单改库 | 编辑艺术家姓名、编辑客户信息，并 `UPDATE` 写回数据库 |

---

## 技术栈

- .NET Framework **4.7.2**（Windows Forms）
- **SQLite**（`Microsoft.Data.Sqlite`）
- **Dapper**（轻量 ORM / 微 ORM）
- 样例库：**Chinook**（Artist / Album / Track / Genre / Customer / Invoice …）

---

## 环境准备

### 1. 安装 Chinook 数据库

1. 下载 Chinook 的 SQLite 文件（常见文件名：`Chinook_Sqlite.db`）  
   - 可从 [chinook-database Releases](https://github.com/lerocha/chinook-database/releases) 获取  
2. 放到本机路径（与代码默认一致）：

```text
D:\Soft\Chinook_Sqlite.db
```

若你放在其他位置，请修改 `DataBase/DatabaseManager.cs` 中的连接字符串：

```csharp
private readonly string _connectionString = @"Data Source=D:\Soft\Chinook_Sqlite.db;";
```

### 2. 打开并运行项目

1. 用 Visual Studio 打开 `DataBase.slnx`（或解决方案）
2. 还原 NuGet 包（一般打开后会自动还原）
3. 按 `F5` 运行

启动成功后，右上角状态栏应显示「已连接」，表格默认加载全部艺术家。

---

## 界面说明

![界面分区示意](docs/images/02-layout.png)

| 区域 | 作用 |
|------|------|
| 顶部标题 / 状态栏 | 显示连接状态、查询行数、是否处于编辑模式 |
| 关键字栏 | 输入后可「搜艺术家专辑」「搜客户消费」；也可进入编辑并保存 |
| 查询按钮区 | 9 道只读练习题，一点即查 |
| 中间表格 | 展示查询结果；编辑模式下可改单元格 |
| 底部说明框 | 显示本次调用的方法名、SQL 与知识点 |

---

## 使用示例

### 只读查询

点击例如「4.专辑+艺术家」，表格显示 JOIN 结果，底部说明对应 SQL：

![JOIN 查询示例](docs/images/03-join-query.png)

再点「6.流派统计」可看到 `GROUP BY` + `COUNT` 的效果：

![分组统计示例](docs/images/04-group-by.png)

### 关键字搜索

1. 在「关键字」框输入 `Maiden`（默认已填）
2. 点「搜艺术家专辑」

![模糊搜索示例](docs/images/05-search.png)

### 编辑并保存（UPDATE）

1. 点「编辑艺术家」
2. 双击姓名列修改文字
3. 点绿色「保存到数据库」
4. 再点「1.全部艺术家」验证是否写回

![编辑保存示例](docs/images/06-edit-save.png)

---

## 练习题与 SQL 知识点对照

| 按钮 | 方法 | 主要知识点 |
|------|------|------------|
| 1.全部艺术家 | `GetAllArtists` | `SELECT` / `ORDER BY` / `AS` 别名 |
| 2.巴西客户 | `GetCustomersInBrazil` | `WHERE` 过滤、字符串拼接 |
| 3.单价>0.99曲目 | `GetTracksPricedAbove` | 参数化 `@Price`、`DESC` |
| 4.专辑+艺术家 | `GetAlbumsWithArtist` | `INNER JOIN` |
| 5.曲目+专辑+流派 | `GetTracksWithAlbumAndGenre` | 多表 JOIN、`LIMIT` |
| 6.流派统计 | `GetGenreTrackCounts` | `GROUP BY`、`COUNT` |
| 7.消费TOP5客户 | `GetTopCustomersBySpend` | `SUM`、`ROUND`、`LIMIT` |
| 8.专辑数TOP10艺人 | `GetTopArtistsByAlbumCount` | `LEFT JOIN` vs `INNER JOIN` |
| 9.最长曲目TOP10 | `GetLongestTracks` | 排序 + `LIMIT` 做排行榜 |
| 搜艺术家专辑 | `SearchAlbumsByArtistName` | `LIKE` 模糊匹配 |
| 搜客户消费 | `SearchCustomerSpend` | 模糊搜索 + 分组统计 |
| 编辑艺术家 / 客户 | `SaveArtistChanges` / `SaveCustomerChanges` | `UPDATE` + 主键 `WHERE` |

详细 SQL 与白话注释见：`DataBase/DatabaseManager.cs`。

---

## 项目结构

```text
DataBase/
├── DataBase.slnx                 # 解决方案
├── sql.sql                       # 手写练习用的零散 SQL
├── DataBase/
│   ├── Form1.cs                  # 主界面逻辑（按钮 → 查询 / 编辑）
│   ├── Form1.Designer.cs         # 窗体布局
│   ├── DatabaseManager.cs        # 全部 SQL 练习方法（重点阅读）
│   ├── Program.cs                # 程序入口
│   └── App.config
├── docs/images/                  # README 截图
└── README.md
```

---

## Chinook 表关系（速记）

```text
Artist（艺术家）  1 ── n  Album（专辑）
Album（专辑）     1 ── n  Track（曲目）
Genre（流派）     1 ── n  Track（曲目）
Customer（客户）  1 ── n  Invoice（订单）
```

---

## 常见问题

**启动提示无法打开数据库**  
确认 `D:\Soft\Chinook_Sqlite.db` 存在，或已改对连接字符串路径。

**保存按钮是灰的**  
当前是只读查询。先点「编辑艺术家」或「编辑客户」。

**改了格子但保存提示 0 行**  
可能没有真正改动内容，或仍在单元格内编辑——先点表格其他处或按回车结束编辑，再点保存。

---

## 许可证

本项目为个人 / 教学练习用途。Chinook 样例数据库请遵循其原仓库许可。
