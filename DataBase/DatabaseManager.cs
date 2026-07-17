using System;
using System.Data;
using Microsoft.Data.Sqlite;
using Dapper;

namespace DataBase
{
    /// <summary>
    /// Chinook 数据库访问类（给小白看的学习版）。
    ///
    /// 【先记住这几句】
    /// 1. 数据库 = 很多张「表」（像 Excel 工作表）
    /// 2. 表里有很多「行」（一条记录）和「列」（字段）
    /// 3. SQL = 用英文关键词向数据库提问的语言
    /// 4. 本类每个方法 = 一道练习题 = 一条（或一类）SQL
    ///
    /// Chinook 常用表关系（记这张图就够了）：
    ///   Artist（艺术家） 1对多 Album（专辑）
    ///   Album（专辑）     1对多 Track（曲目）
    ///   Genre（流派）     1对多 Track（曲目）
    ///   Customer（客户）  1对多 Invoice（订单）
    /// </summary>
    public class DatabaseManager
    {
        // Data Source = SQLite 数据库文件路径
        // 注意：路径前的 @ 表示字符串里的 \ 不用再写两遍
        private readonly string _connectionString = @"Data Source=D:\Soft\Chinook_Sqlite.db;";

        /// <summary>
        /// 测试连接：打开数据库，随便数一下 Artist 表有多少行。
        ///
        /// 用到的 SQL：
        ///   SELECT COUNT(*) FROM Artist;
        ///
        /// 白话：从 Artist 表数一共有多少行，返回一个数字。
        /// COUNT(*) = 计数；* 在这里表示「所有行」。
        /// </summary>
        public void TestConnection()
        {
            // using：用完自动关闭连接，防止数据库文件被锁死
            using (IDbConnection db = new SqliteConnection(_connectionString))
            {
                db.Open();
                db.ExecuteScalar<int>("SELECT COUNT(*) FROM Artist;");
            }
        }

        /// <summary>
        /// 通用执行入口：把 SQL 发给数据库，把结果装进 DataTable（表格）。
        /// 界面上的 DataGridView 可以直接显示 DataTable。
        ///
        /// 参数：
        ///   sql        —— 要执行的 SQL 文本
        ///   parameters —— 可选。把 @Price、@Keyword 这类占位符换成真正的值
        ///                 （安全写法，避免 SQL 注入）
        /// </summary>
        public DataTable QueryAsTable(string sql, object parameters = null)
        {
            using (IDbConnection db = new SqliteConnection(_connectionString))
            {
                // ExecuteReader：执行查询，得到「逐行读取」的结果
                using (var reader = db.ExecuteReader(sql, parameters))
                {
                    DataTable table = new DataTable();
                    table.Load(reader); // 把结果整表装进内存表格
                    return table;
                }
            }
        }

        // =====================================================================
        // 第 1 组：单表查询（只查一张表，最简单）
        // 固定句式：SELECT 列 FROM 表 WHERE 条件 ORDER BY 排序;
        // =====================================================================

        /// <summary>
        /// 【按钮1】查询全部艺术家
        ///
        /// ========== 完整 SQL ==========
        /// SELECT ArtistId AS 编号, Name AS 艺术家
        /// FROM Artist
        /// ORDER BY Name;
        ///
        /// ========== 逐词解释 ==========
        /// SELECT ...... 要取出哪些列（字段）
        /// ArtistId ...... 艺术家编号列
        /// AS 编号 ...... 给列起个别名，表格表头显示「编号」更好懂
        /// Name ...... 艺术家姓名列
        /// FROM Artist ...... 从哪张表取（Artist = 艺术家表）
        /// ORDER BY Name ...... 按姓名字母顺序排列
        ///
        /// ========== 白话 ==========
        /// 「把艺术家表里的编号和姓名都拿出来，按姓名排好。」
        /// </summary>
        public DataTable GetAllArtists()
        {
            const string sql = @"
                SELECT ArtistId AS 编号, Name AS 艺术家
                FROM Artist
                ORDER BY Name;";
            return QueryAsTable(sql);
        }

        /// <summary>
        /// 【按钮2】查询巴西客户
        ///
        /// ========== 完整 SQL ==========
        /// SELECT CustomerId AS 编号,
        ///        FirstName || ' ' || LastName AS 姓名,
        ///        City AS 城市,
        ///        Email AS 邮箱
        /// FROM Customer
        /// WHERE Country = 'Brazil'
        /// ORDER BY LastName;
        ///
        /// ========== 逐词解释 ==========
        /// FROM Customer ...... 客户表
        /// WHERE Country = 'Brazil' ...... 只要国家是巴西的行（过滤条件）
        /// FirstName || ' ' || LastName ...... 把名和姓拼成「名 姓」
        ///                                   （SQLite 里 || 是字符串拼接）
        /// ORDER BY LastName ...... 按姓排序
        ///
        /// ========== 白话 ==========
        /// 「找出所有巴西客户，显示编号、姓名、城市、邮箱。」
        /// </summary>
        public DataTable GetCustomersInBrazil()
        {
            const string sql = @"
                SELECT CustomerId AS 编号,
                       FirstName || ' ' || LastName AS 姓名,
                       City AS 城市,
                       Email AS 邮箱
                FROM Customer
                WHERE Country = 'Brazil'
                ORDER BY LastName;";
            return QueryAsTable(sql);
        }

        /// <summary>
        /// 【按钮3】查询单价大于指定金额的曲目
        ///
        /// ========== 完整 SQL ==========
        /// SELECT TrackId AS 编号, Name AS 曲目, UnitPrice AS 单价
        /// FROM Track
        /// WHERE UnitPrice > @Price
        /// ORDER BY UnitPrice DESC, Name;
        ///
        /// ========== 逐词解释 ==========
        /// FROM Track ...... 曲目表
        /// WHERE UnitPrice > @Price ...... 单价大于某个值
        /// @Price ...... 参数占位符（真正的数字由 C# 传入，例如 0.99）
        /// ORDER BY UnitPrice DESC ...... 按单价从高到低（DESC = 降序）
        /// , Name ...... 单价相同时再按曲名排
        ///
        /// ========== 为什么用 @Price，不直接写数字？ ==========
        /// 好习惯：条件值用参数传，不要拼进 SQL 字符串。
        /// 以后处理用户输入时，这样能防止「SQL 注入」攻击。
        ///
        /// ========== 白话 ==========
        /// 「找出单价高于 XX 的歌，贵的排前面。」
        /// </summary>
        public DataTable GetTracksPricedAbove(decimal price)
        {
            const string sql = @"
                SELECT TrackId AS 编号,
                       Name AS 曲目,
                       UnitPrice AS 单价
                FROM Track
                WHERE UnitPrice > @Price
                ORDER BY UnitPrice DESC, Name;";

            // new { Price = price }：把 C# 变量 price 填进 SQL 的 @Price
            // 名字要对应：属性名 Price ↔ SQL 里的 @Price
            return QueryAsTable(sql, new { Price = price });
        }

        // =====================================================================
        // 第 2 组：JOIN 多表查询（一张表信息不够，要「拼表」）
        // 固定思路：A表 JOIN B表 ON A.外键 = B.主键
        // INNER JOIN = 两边都匹配上才保留；对不上的行不要
        // =====================================================================

        /// <summary>
        /// 【按钮4】专辑 + 艺术家（两表 JOIN）
        ///
        /// ========== 完整 SQL ==========
        /// SELECT Album.AlbumId AS 专辑编号,
        ///        Album.Title AS 专辑名,
        ///        Artist.Name AS 艺术家
        /// FROM Album
        /// INNER JOIN Artist ON Album.ArtistId = Artist.ArtistId
        /// ORDER BY Artist.Name, Album.Title;
        ///
        /// ========== 为什么要 JOIN？ ==========
        /// Album 表只有 ArtistId（数字编号），没有艺术家名字。
        /// 名字在 Artist 表里。所以要用 ArtistId 把两张表拼起来。
        ///
        /// ========== 逐词解释 ==========
        /// FROM Album ...... 先以专辑表为主
        /// INNER JOIN Artist ...... 再拼上艺术家表
        /// ON Album.ArtistId = Artist.ArtistId ...... 拼接条件：编号相等才是一对
        /// Album.Title ...... 表名.列名，避免两表有同名列时搞混
        ///
        /// ========== 白话 ==========
        /// 「列出每张专辑，并带上这张专辑属于哪位艺术家。」
        /// </summary>
        public DataTable GetAlbumsWithArtist()
        {
            const string sql = @"
                SELECT Album.AlbumId AS 专辑编号,
                       Album.Title AS 专辑名,
                       Artist.Name AS 艺术家
                FROM Album
                INNER JOIN Artist ON Album.ArtistId = Artist.ArtistId
                ORDER BY Artist.Name, Album.Title;";
            return QueryAsTable(sql);
        }

        /// <summary>
        /// 【按钮5】曲目 + 专辑 + 流派（三表 JOIN）
        ///
        /// ========== 完整 SQL ==========
        /// SELECT Track.Name AS 曲目,
        ///        Album.Title AS 专辑,
        ///        Genre.Name AS 流派,
        ///        Track.UnitPrice AS 单价
        /// FROM Track
        /// INNER JOIN Album ON Track.AlbumId = Album.AlbumId
        /// INNER JOIN Genre ON Track.GenreId = Genre.GenreId
        /// ORDER BY Track.Name
        /// LIMIT @Limit;
        ///
        /// ========== 拼表过程（按顺序想） ==========
        /// 1) Track JOIN Album ：用 AlbumId，给每首歌找到所属专辑名
        /// 2) 再 JOIN Genre ：用 GenreId，给每首歌找到流派名
        ///
        /// ========== 额外关键词 ==========
        /// LIMIT @Limit ...... 只返回前 N 行（这里默认 200）
        ///                     曲目有 3000+ 首，全取出来表格会很卡
        ///
        /// ========== 白话 ==========
        /// 「列出歌曲，并同时显示它属于哪张专辑、哪个流派。」
        /// </summary>
        public DataTable GetTracksWithAlbumAndGenre(int limit = 200)
        {
            const string sql = @"
                SELECT Track.Name AS 曲目,
                       Album.Title AS 专辑,
                       Genre.Name AS 流派,
                       Track.UnitPrice AS 单价
                FROM Track
                INNER JOIN Album ON Track.AlbumId = Album.AlbumId
                INNER JOIN Genre ON Track.GenreId = Genre.GenreId
                ORDER BY Track.Name
                LIMIT @Limit;";
            return QueryAsTable(sql, new { Limit = limit });
        }

        // =====================================================================
        // 第 3 组：聚合统计（不是列出每一行，而是「算总数/求和」）
        // 常用：COUNT 计数、SUM 求和、AVG 平均
        // 常搭配：GROUP BY 分组（按谁分组就对谁统计）
        // =====================================================================

        /// <summary>
        /// 【按钮6】各流派有多少首歌
        ///
        /// ========== 完整 SQL ==========
        /// SELECT Genre.Name AS 流派,
        ///        COUNT(Track.TrackId) AS 曲目数
        /// FROM Genre
        /// INNER JOIN Track ON Genre.GenreId = Track.GenreId
        /// GROUP BY Genre.GenreId
        /// ORDER BY 曲目数 DESC;
        ///
        /// ========== 逐词解释 ==========
        /// COUNT(Track.TrackId) ...... 数一数这个流派下有多少首曲目
        /// GROUP BY Genre.GenreId ...... 按流派分组；每组算一次 COUNT
        /// ORDER BY 曲目数 DESC ...... 曲目多的流派排前面
        ///
        /// ========== 对比一下 ==========
        /// 不加 GROUP BY：得到很多行「每一首歌」
        /// 加了 GROUP BY：得到较少行「每一个流派的统计结果」
        ///
        /// ========== 白话 ==========
        /// 「按流派分组，统计每个流派有多少首歌。」
        /// </summary>
        public DataTable GetGenreTrackCounts()
        {
            const string sql = @"
                SELECT Genre.Name AS 流派,
                       COUNT(Track.TrackId) AS 曲目数
                FROM Genre
                INNER JOIN Track ON Genre.GenreId = Track.GenreId
                GROUP BY Genre.GenreId
                ORDER BY 曲目数 DESC;";
            return QueryAsTable(sql);
        }

        /// <summary>
        /// 【按钮7】消费最高的客户 TOP N（默认前 5 名）
        ///
        /// ========== 完整 SQL ==========
        /// SELECT Customer.FirstName || ' ' || Customer.LastName AS 客户,
        ///        Customer.Country AS 国家,
        ///        ROUND(SUM(Invoice.Total), 2) AS 累计消费
        /// FROM Customer
        /// INNER JOIN Invoice ON Customer.CustomerId = Invoice.CustomerId
        /// GROUP BY Customer.CustomerId
        /// ORDER BY 累计消费 DESC
        /// LIMIT @Top;
        ///
        /// ========== 逐词解释 ==========
        /// Invoice ...... 订单表，Total 是这一单的金额
        /// SUM(Invoice.Total) ...... 把该客户所有订单金额加起来
        /// ROUND(..., 2) ...... 四舍五入保留 2 位小数（钱常用）
        /// GROUP BY Customer.CustomerId ...... 按客户分组后才能 SUM
        /// ORDER BY 累计消费 DESC ...... 花得多的排前面
        /// LIMIT @Top ...... 只取前 N 名
        ///
        /// ========== 白话 ==========
        /// 「算每个客户一共花了多少钱，取出消费最高的几个人。」
        /// </summary>
        public DataTable GetTopCustomersBySpend(int top = 5)
        {
            const string sql = @"
                SELECT Customer.FirstName || ' ' || Customer.LastName AS 客户,
                       Customer.Country AS 国家,
                       ROUND(SUM(Invoice.Total), 2) AS 累计消费
                FROM Customer
                INNER JOIN Invoice ON Customer.CustomerId = Invoice.CustomerId
                GROUP BY Customer.CustomerId
                ORDER BY 累计消费 DESC
                LIMIT @Top;";
            return QueryAsTable(sql, new { Top = top });
        }

        /// <summary>
        /// 【按钮8】专辑数量最多的艺术家 TOP N
        ///
        /// ========== 完整 SQL ==========
        /// SELECT Artist.Name AS 艺术家,
        ///        COUNT(Album.AlbumId) AS 专辑数
        /// FROM Artist
        /// LEFT JOIN Album ON Artist.ArtistId = Album.ArtistId
        /// GROUP BY Artist.ArtistId
        /// ORDER BY 专辑数 DESC
        /// LIMIT @Top;
        ///
        /// ========== INNER JOIN vs LEFT JOIN（重点） ==========
        /// INNER JOIN：两边都有匹配才保留
        /// LEFT JOIN ：左边（Artist）全部保留；右边没有匹配时，右边列是空
        ///
        /// 这里用 LEFT JOIN 的原因：
        /// 即使某艺术家一张专辑都没有，也会出现在结果里（专辑数 = 0）
        /// 若用 INNER JOIN，没有专辑的艺术家会被直接丢掉
        ///
        /// ========== 白话 ==========
        /// 「统计每位艺术家有多少张专辑，取出最多的前几名。」
        /// </summary>
        public DataTable GetTopArtistsByAlbumCount(int top = 10)
        {
            const string sql = @"
                SELECT Artist.Name AS 艺术家,
                       COUNT(Album.AlbumId) AS 专辑数
                FROM Artist
                LEFT JOIN Album ON Artist.ArtistId = Album.ArtistId
                GROUP BY Artist.ArtistId
                ORDER BY 专辑数 DESC
                LIMIT @Top;";
            return QueryAsTable(sql, new { Top = top });
        }

        /// <summary>
        /// 【按钮9】时长最长的曲目 TOP N
        ///
        /// ========== 完整 SQL ==========
        /// SELECT Track.Name AS 曲目,
        ///        Album.Title AS 专辑,
        ///        ROUND(Track.Milliseconds / 60000.0, 2) AS 分钟,
        ///        Track.Milliseconds AS 毫秒
        /// FROM Track
        /// INNER JOIN Album ON Track.AlbumId = Album.AlbumId
        /// ORDER BY Track.Milliseconds DESC
        /// LIMIT @Top;
        ///
        /// ========== 逐词解释 ==========
        /// Milliseconds ...... 时长（毫秒），数据库里原始单位
        /// / 60000.0 ...... 毫秒 ÷ 60000 = 分钟（写 60000.0 是为了得到小数）
        /// ORDER BY ... DESC + LIMIT ...... 典型「排行榜」写法
        ///
        /// ========== 白话 ==========
        /// 「按歌曲时长从长到短排序，取出前 N 首，并显示所属专辑。」
        /// </summary>
        public DataTable GetLongestTracks(int top = 10)
        {
            const string sql = @"
                SELECT Track.Name AS 曲目,
                       Album.Title AS 专辑,
                       ROUND(Track.Milliseconds / 60000.0, 2) AS 分钟,
                       Track.Milliseconds AS 毫秒
                FROM Track
                INNER JOIN Album ON Track.AlbumId = Album.AlbumId
                ORDER BY Track.Milliseconds DESC
                LIMIT @Top;";
            return QueryAsTable(sql, new { Top = top });
        }

        // =====================================================================
        // 第 4 组：模糊查询 LIKE（按关键字搜索）
        // LIKE '%关键字%' 表示：前面随便、后面随便，中间包含关键字
        // 注意：% 和关键字一起作为参数传入，不要直接拼进 SQL 文本
        // =====================================================================

        /// <summary>
        /// 【搜艺术家专辑】按艺术家姓名模糊搜索，列出其专辑
        ///
        /// ========== 完整 SQL ==========
        /// SELECT Artist.Name AS 艺术家,
        ///        Album.Title AS 专辑
        /// FROM Artist
        /// INNER JOIN Album ON Artist.ArtistId = Album.ArtistId
        /// WHERE Artist.Name LIKE @Keyword
        /// ORDER BY Artist.Name, Album.Title;
        ///
        /// ========== LIKE 怎么用 ==========
        /// 假设你输入 Maiden，C# 会传出 '%Maiden%'
        /// WHERE Name LIKE '%Maiden%'
        /// 含义：名字里「包含」Maiden 的都算（例如 Iron Maiden）
        ///
        /// ========== 危险写法（千万别学） ==========
        /// sql = "WHERE Name LIKE '%" + keyword + "%'"  ← 用户乱输入可能破坏 SQL
        ///
        /// ========== 正确写法（本方法） ==========
        /// WHERE Name LIKE @Keyword
        /// 然后 parameters: Keyword = "%" + keyword + "%"
        ///
        /// ========== 白话 ==========
        /// 「名字里带有某某字样的艺术家，把他的专辑都列出来。」
        /// </summary>
        public DataTable SearchAlbumsByArtistName(string keyword)
        {
            const string sql = @"
                SELECT Artist.Name AS 艺术家,
                       Album.Title AS 专辑
                FROM Artist
                INNER JOIN Album ON Artist.ArtistId = Album.ArtistId
                WHERE Artist.Name LIKE @Keyword
                ORDER BY Artist.Name, Album.Title;";

            // "%" + keyword + "%" → 例如输入 Maiden，实际匹配 %Maiden%
            return QueryAsTable(sql, new { Keyword = "%" + keyword + "%" });
        }

        /// <summary>
        /// 【搜客户消费】按客户姓名模糊搜索，并汇总其订单消费
        ///
        /// ========== 完整 SQL ==========
        /// SELECT Customer.FirstName || ' ' || Customer.LastName AS 客户,
        ///        Customer.Country AS 国家,
        ///        COUNT(Invoice.InvoiceId) AS 订单数,
        ///        ROUND(SUM(Invoice.Total), 2) AS 累计消费
        /// FROM Customer
        /// LEFT JOIN Invoice ON Customer.CustomerId = Invoice.CustomerId
        /// WHERE Customer.FirstName LIKE @Keyword
        ///    OR Customer.LastName LIKE @Keyword
        /// GROUP BY Customer.CustomerId
        /// ORDER BY 累计消费 DESC;
        ///
        /// ========== 这题综合了什么 ==========
        /// 1) LIKE：按名或姓模糊匹配（OR = 满足一个就行）
        /// 2) LEFT JOIN：客户即使没有订单也显示（订单数可能是 0）
        /// 3) COUNT / SUM + GROUP BY：统计订单数和总消费
        ///
        /// ========== 白话 ==========
        /// 「搜索名字像某某的客户，并算出他们下了几单、一共花了多少钱。」
        /// </summary>
        public DataTable SearchCustomerSpend(string keyword)
        {
            const string sql = @"
                SELECT Customer.FirstName || ' ' || Customer.LastName AS 客户,
                       Customer.Country AS 国家,
                       COUNT(Invoice.InvoiceId) AS 订单数,
                       ROUND(SUM(Invoice.Total), 2) AS 累计消费
                FROM Customer
                LEFT JOIN Invoice ON Customer.CustomerId = Invoice.CustomerId
                WHERE Customer.FirstName LIKE @Keyword
                   OR Customer.LastName LIKE @Keyword
                GROUP BY Customer.CustomerId
                ORDER BY 累计消费 DESC;";

            return QueryAsTable(sql, new { Keyword = "%" + keyword + "%" });
        }

        // =====================================================================
        // 第 5 组：改数据（UPDATE）—— 界面改完后写回数据库
        // 固定句式：UPDATE 表名 SET 列=@新值 WHERE 主键=@Id;
        // 注意：WHERE 一定要带主键，否则可能改到整张表！
        // =====================================================================

        /// <summary>
        /// 【编辑艺术家】查出可编辑的艺术家列表（列名与数据库字段一致，方便 UPDATE）
        ///
        /// ========== 完整 SQL ==========
        /// SELECT ArtistId, Name
        /// FROM Artist
        /// ORDER BY Name;
        ///
        /// 说明：这里不用 AS 中文别名，是为了保存时列名能直接对应 SQL 参数。
        /// </summary>
        public DataTable GetArtistsForEdit()
        {
            const string sql = @"
                SELECT ArtistId, Name
                FROM Artist
                ORDER BY Name;";
            return QueryAsTable(sql);
        }

        /// <summary>
        /// 【编辑客户】查出可编辑的客户列表
        ///
        /// ========== 完整 SQL ==========
        /// SELECT CustomerId, FirstName, LastName, City, Country, Email
        /// FROM Customer
        /// ORDER BY LastName, FirstName;
        /// </summary>
        public DataTable GetCustomersForEdit()
        {
            const string sql = @"
                SELECT CustomerId, FirstName, LastName, City, Country, Email
                FROM Customer
                ORDER BY LastName, FirstName;";
            return QueryAsTable(sql);
        }

        /// <summary>
        /// 把表格里改过的艺术家姓名，写回 Artist 表。
        ///
        /// ========== 完整 SQL（每一行改过的数据执行一次）==========
        /// UPDATE Artist
        /// SET Name = @Name
        /// WHERE ArtistId = @ArtistId;
        ///
        /// ========== 逐词解释 ==========
        /// UPDATE Artist ...... 要改的是 Artist 表
        /// SET Name = @Name ...... 把 Name 列改成新值
        /// WHERE ArtistId = @ArtistId ...... 只改这一行（用主键定位）
        ///
        /// ========== 白话 ==========
        /// 「找到编号是 XX 的艺术家，把他的名字改成新的。」
        ///
        /// 返回值：成功更新了多少行。
        /// </summary>
        public int SaveArtistChanges(DataTable table)
        {
            const string sql = @"
                UPDATE Artist
                SET Name = @Name
                WHERE ArtistId = @ArtistId;";

            int updated = 0;
            using (IDbConnection db = new SqliteConnection(_connectionString))
            {
                db.Open();
                foreach (DataRow row in table.Rows)
                {
                    // 只处理「被改过」的行，没动的跳过
                    if (row.RowState != DataRowState.Modified)
                        continue;

                    updated += db.Execute(sql, new
                    {
                        ArtistId = Convert.ToInt32(row["ArtistId"]),
                        Name = Convert.ToString(row["Name"])
                    });
                }
            }

            // 告诉 DataTable：这些改动已经存盘，RowState 恢复成 Unchanged
            table.AcceptChanges();
            return updated;
        }

        /// <summary>
        /// 把表格里改过的客户信息，写回 Customer 表。
        ///
        /// ========== 完整 SQL ==========
        /// UPDATE Customer
        /// SET FirstName = @FirstName,
        ///     LastName  = @LastName,
        ///     City      = @City,
        ///     Country   = @Country,
        ///     Email     = @Email
        /// WHERE CustomerId = @CustomerId;
        ///
        /// ========== 白话 ==========
        /// 「找到编号是 XX 的客户，把他的姓名/城市/国家/邮箱改成新的。」
        /// </summary>
        public int SaveCustomerChanges(DataTable table)
        {
            const string sql = @"
                UPDATE Customer
                SET FirstName = @FirstName,
                    LastName  = @LastName,
                    City      = @City,
                    Country   = @Country,
                    Email     = @Email
                WHERE CustomerId = @CustomerId;";

            int updated = 0;
            using (IDbConnection db = new SqliteConnection(_connectionString))
            {
                db.Open();
                foreach (DataRow row in table.Rows)
                {
                    if (row.RowState != DataRowState.Modified)
                        continue;

                    updated += db.Execute(sql, new
                    {
                        CustomerId = Convert.ToInt32(row["CustomerId"]),
                        FirstName = Convert.ToString(row["FirstName"]),
                        LastName = Convert.ToString(row["LastName"]),
                        City = Convert.ToString(row["City"]),
                        Country = Convert.ToString(row["Country"]),
                        Email = Convert.ToString(row["Email"])
                    });
                }
            }

            table.AcceptChanges();
            return updated;
        }

        // =====================================================================
        // 第 5 组：增 / 删（INSERT / DELETE）
        // 和 UPDATE 一样，用 Execute，不需要 ExecuteReader
        // =====================================================================

        /// <summary>
        /// 【增】新增一位艺术家
        ///
        /// ========== 完整 SQL ==========
        /// INSERT INTO Artist (Name) VALUES (@Name);
        /// SELECT last_insert_rowid();
        ///
        /// ========== 逐词解释 ==========
        /// INSERT INTO Artist ...... 往 Artist 表插入新行
        /// (Name) ...... 要填写的列（ArtistId 由数据库自动生成，不用写）
        /// VALUES (@Name) ...... 具体值用参数传入
        /// last_insert_rowid() ...... SQLite：刚才插入那一行的自增主键
        ///
        /// ========== 白话 ==========
        /// 「在艺术家表里加一个新人，名字叫 XX，编号自动分配。」
        ///
        /// 返回值：新艺术家的 ArtistId。
        /// </summary>
        public int InsertArtist(string name)
        {
            const string sql = @"
                INSERT INTO Artist (Name) VALUES (@Name);
                SELECT last_insert_rowid();";

            using (IDbConnection db = new SqliteConnection(_connectionString))
            {
                db.Open();
                return db.ExecuteScalar<int>(sql, new { Name = name });
            }
        }

        /// <summary>
        /// 【删】按主键删除一位艺术家
        ///
        /// ========== 完整 SQL ==========
        /// DELETE FROM Artist
        /// WHERE ArtistId = @ArtistId;
        ///
        /// ========== 逐词解释 ==========
        /// DELETE FROM Artist ...... 从 Artist 表删除行
        /// WHERE ArtistId = @ArtistId ...... 必须带条件！否则会删光整表
        ///
        /// ========== 注意（外键） ==========
        /// 如果这位艺术家还有专辑（Album.ArtistId 指向他），
        /// 数据库会拒绝删除（外键约束），防止留下「孤儿专辑」。
        /// 练习建议：先 INSERT 一个新艺术家，再立刻 DELETE 他（没有专辑，能删掉）。
        ///
        /// ========== 白话 ==========
        /// 「找到编号是 XX 的艺术家，把他这一行删掉。」
        ///
        /// 返回值：删除了多少行（成功一般是 1，找不到是 0）。
        /// </summary>
        public int DeleteArtist(int artistId)
        {
            const string sql = @"
                DELETE FROM Artist
                WHERE ArtistId = @ArtistId;";

            using (IDbConnection db = new SqliteConnection(_connectionString))
            {
                db.Open();
                return db.Execute(sql, new { ArtistId = artistId });
            }
        }
    }
}
