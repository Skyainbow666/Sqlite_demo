using System;
using System.Data;
using System.Windows.Forms;

namespace DataBase
{
    /// <summary>
    /// 主界面：查询练习 + 增删改（INSERT / UPDATE / DELETE）练习。
    /// 学习建议：先点按钮看结果 → 再打开 DatabaseManager.cs 看同名方法注释。
    /// </summary>
    public partial class Form1 : Form
    {
        /// <summary>当前表格是否处于「可编辑并保存」模式</summary>
        private enum EditMode
        {
            None,       // 只读查询
            Artist,     // 可改艺术家姓名
            Customer    // 可改客户信息
        }

        private DatabaseManager _dbManager;
        private EditMode _editMode = EditMode.None;
        private DataTable _boundTable; // 当前绑在表格上的那份数据（保存时要用）

        public Form1()
        {
            InitializeComponent();
            SetupGridCopyMenu();
            dataGridView1.DataError += dataGridView1_DataError;
        }

        private void SetupGridCopyMenu()
        {
            var menu = new ContextMenuStrip();
            var copyItem = new ToolStripMenuItem("复制单元格 (Ctrl+C)");
            copyItem.Click += (s, e) => CopySelectedCellText();
            menu.Items.Add(copyItem);
            dataGridView1.ContextMenuStrip = menu;
        }

        private void CopySelectedCellText()
        {
            if (dataGridView1.CurrentCell == null || dataGridView1.CurrentCell.Value == null)
                return;

            string text = dataGridView1.CurrentCell.Value.ToString();
            if (!string.IsNullOrEmpty(text))
            {
                Clipboard.SetText(text);
                lblStatus.Text = "已复制: " + text;
            }
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            // 正在单元格里打字时，不要拦截 Ctrl+C
            if (dataGridView1.IsCurrentCellInEditMode)
                return;

            if (e.Control && e.KeyCode == Keys.C)
            {
                CopySelectedCellText();
                e.Handled = true;
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // 编辑模式下：双击用来改字，不要复制
            if (_editMode != EditMode.None)
                return;

            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;
            dataGridView1.CurrentCell = dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex];
            CopySelectedCellText();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                _dbManager = new DatabaseManager();
                _dbManager.TestConnection();
                lblStatus.Text = @"已连接: D:\Soft\Chinook_Sqlite.db";

                RunQuery(
                    "启动默认查询 → GetAllArtists()\n" +
                    "SQL：SELECT ArtistId AS 编号, Name AS 艺术家 FROM Artist ORDER BY Name;\n" +
                    "提示：若要改名字并写回数据库，请点「编辑艺术家」",
                    () => _dbManager.GetAllArtists(),
                    EditMode.None);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "连接失败";
                MessageBox.Show(
                    "无法打开 Chinook 数据库。\n请确认文件存在：D:\\Soft\\Chinook_Sqlite.db\n\n" + ex.Message,
                    "连接错误",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// RunQuery =「跑一次查询」的公共流程（自己起的方法名，不是系统关键字）。
        ///
        /// 为什么要单独写它？
        ///   每个按钮点下去，后面要做的事其实一样：
        ///     1) 去数据库查数据
        ///     2) 把结果放到表格里显示
        ///     3) 更新状态栏 / 底部说明文字
        ///   如果不抽成 RunQuery，每个按钮都要重复写一遍这些代码。
        ///
        /// 三个参数分别是什么？
        ///   hint     —— 底部文本框要显示的说明（给人看的）
        ///   query    —— 「怎么查」：传入一个会返回 DataTable 的方法
        ///               例如 () => _dbManager.GetAllArtists()
        ///               意思是：到时候请执行 GetAllArtists，把查到的表还给我
        ///   editMode —— 这次是只读，还是允许编辑艺术家/客户
        ///
        /// 你可以把它理解成餐厅服务员：
        ///   按钮 = 顾客点菜
        ///   query = 具体那道菜怎么做（哪条 SQL）
        ///   RunQuery = 上菜流程（端盘子、摆桌上、告诉你菜名）
        /// </summary>
        private void RunQuery(string hint, Func<DataTable> query, EditMode editMode)
        {
            try
            {
                // 1) 真正去查库：执行传入的那个方法，得到一张内存里的表
                DataTable table = query();

                // 2) 先清空旧列，再绑定新结果（避免列类型残留报错）
                dataGridView1.DataSource = null;
                dataGridView1.Columns.Clear();
                dataGridView1.AutoGenerateColumns = true;

                _boundTable = table;   // 记住这份表，保存修改时还要用
                _editMode = editMode;  // 记住现在是只读还是可编辑
                dataGridView1.DataSource = table; // 表格开始显示数据

                ApplyEditModeToGrid(); // 根据模式决定格子能不能改

                // 3) 更新界面提示
                lblStatus.Text = editMode == EditMode.None
                    ? $"查询成功，共 {table.Rows.Count} 行（只读）"
                    : $"已进入编辑模式，共 {table.Rows.Count} 行 —— 改完后点「保存到数据库」";
                txtSqlHint.Text = hint;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"查询失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 根据编辑模式：打开/关闭格子编辑，主键列禁止改。
        /// </summary>
        private void ApplyEditModeToGrid()
        {
            bool canEdit = _editMode != EditMode.None;
            dataGridView1.ReadOnly = !canEdit;
            btnSave.Enabled = canEdit;

            // 编辑时改成整行选择也可以，但单元格编辑用 CellSelect 更直观
            dataGridView1.SelectionMode = DataGridViewSelectionMode.CellSelect;

            if (!canEdit)
                return;

            // 主键不能改（改了 WHERE 就对不上了）
            if (dataGridView1.Columns.Contains("ArtistId"))
            {
                dataGridView1.Columns["ArtistId"].ReadOnly = true;
                dataGridView1.Columns["ArtistId"].HeaderText = "编号(不可改)";
            }
            if (dataGridView1.Columns.Contains("Name"))
                dataGridView1.Columns["Name"].HeaderText = "艺术家姓名(可改)";

            if (dataGridView1.Columns.Contains("CustomerId"))
            {
                dataGridView1.Columns["CustomerId"].ReadOnly = true;
                dataGridView1.Columns["CustomerId"].HeaderText = "编号(不可改)";
            }
            if (dataGridView1.Columns.Contains("FirstName"))
                dataGridView1.Columns["FirstName"].HeaderText = "名";
            if (dataGridView1.Columns.Contains("LastName"))
                dataGridView1.Columns["LastName"].HeaderText = "姓";
            if (dataGridView1.Columns.Contains("City"))
                dataGridView1.Columns["City"].HeaderText = "城市";
            if (dataGridView1.Columns.Contains("Country"))
                dataGridView1.Columns["Country"].HeaderText = "国家";
            if (dataGridView1.Columns.Contains("Email"))
                dataGridView1.Columns["Email"].HeaderText = "邮箱";
        }

        private void dataGridView1_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }

        /// <summary>
        /// 把界面上的修改写回 SQLite 文件（真正的 UPDATE）。
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_editMode == EditMode.None || _boundTable == null)
            {
                MessageBox.Show("当前是只读查询。请先点「编辑艺术家」或「编辑客户」。", "提示");
                return;
            }

            try
            {
                // 若还在格子里打字，先结束编辑，否则改动可能还没写进 DataTable
                dataGridView1.EndEdit();
                var binding = dataGridView1.BindingContext[dataGridView1.DataSource];
                if (binding != null)
                    binding.EndCurrentEdit();

                int count;
                string sqlHint;
                if (_editMode == EditMode.Artist)
                {
                    count = _dbManager.SaveArtistChanges(_boundTable);
                    sqlHint = "UPDATE Artist SET Name=@Name WHERE ArtistId=@ArtistId;";
                }
                else
                {
                    count = _dbManager.SaveCustomerChanges(_boundTable);
                    sqlHint =
                        "UPDATE Customer SET FirstName/LastName/City/Country/Email=... WHERE CustomerId=@CustomerId;";
                }

                lblStatus.Text = $"保存成功：更新了 {count} 行";
                txtSqlHint.Text =
                    "【保存】界面改动 → 数据库文件\n" +
                    "【SQL】" + sqlHint + "\n" +
                    "【知识点】UPDATE 改已有数据；WHERE 必须带主键，只改目标那一行。\n" +
                    "详细注释见 DatabaseManager.SaveArtistChanges / SaveCustomerChanges";

                MessageBox.Show(
                    count > 0
                        ? $"已写入数据库，共更新 {count} 行。\n可重新查询验证。"
                        : "没有检测到修改（你可能没改任何格子）。",
                    "保存结果",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditArtists_Click(object sender, EventArgs e)
        {
            RunQuery(
                "【编辑模式】DatabaseManager.GetArtistsForEdit()\n" +
                "【查询 SQL】SELECT ArtistId, Name FROM Artist ORDER BY Name;\n" +
                "【保存 SQL】UPDATE Artist SET Name=@Name WHERE ArtistId=@ArtistId;\n" +
                "用法：双击「姓名」格子修改 → 点绿色「保存到数据库」",
                () => _dbManager.GetArtistsForEdit(),
                EditMode.Artist);
        }

        private void btnEditCustomers_Click(object sender, EventArgs e)
        {
            RunQuery(
                "【编辑模式】DatabaseManager.GetCustomersForEdit()\n" +
                "【查询 SQL】SELECT CustomerId, FirstName, LastName, City, Country, Email FROM Customer;\n" +
                "【保存 SQL】UPDATE Customer SET ... WHERE CustomerId=@CustomerId;\n" +
                "用法：改名/城市/邮箱等 → 点绿色「保存到数据库」",
                () => _dbManager.GetCustomersForEdit(),
                EditMode.Customer);
        }

        private void btnAddArtist_Click(object sender, EventArgs e)
        {
            string name = txtKeyword.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("请先在「关键字」框输入新艺术家姓名，再点「10.添加艺术家」。", "提示");
                return;
            }

            try
            {
                int newId = _dbManager.InsertArtist(name);
                lblStatus.Text = $"已添加艺术家，新编号 = {newId}";
                txtSqlHint.Text =
                    "【增】DatabaseManager.InsertArtist(\"" + name + "\")\n" +
                    "【SQL】INSERT INTO Artist (Name) VALUES (@Name);  SELECT last_insert_rowid();\n" +
                    "【知识点】INSERT 插入新行；主键 ArtistId 由数据库自动生成。\n" +
                    "提示：可再点「11.删除选中艺术家」删掉刚加的（没有专辑，外键不会挡）。";

                MessageBox.Show(
                    $"添加成功！\n姓名：{name}\n新编号：{newId}\n\n下方已刷新为可编辑列表，可继续改名或删除。",
                    "INSERT 结果",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // 刷新列表，方便马上看到新人 / 练习删除
                RunQuery(
                    "【刚执行过 INSERT】下面是最新艺术家列表（编辑模式）\n" +
                    "可点「11.删除选中艺术家」练习 DELETE，或改名字后点「保存到数据库」练习 UPDATE。",
                    () => _dbManager.GetArtistsForEdit(),
                    EditMode.Artist);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"添加失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteArtist_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.IsNewRow)
            {
                MessageBox.Show(
                    "请先点「1.全部艺术家」或「编辑艺术家」列出名单，再选中一行后删除。",
                    "提示");
                return;
            }

            if (!TryGetSelectedArtist(out int artistId, out string artistName))
            {
                MessageBox.Show(
                    "当前表格没有艺术家编号列。\n请先点「1.全部艺术家」或「编辑艺术家」。",
                    "提示");
                return;
            }

            var confirm = MessageBox.Show(
                $"确定删除？\n编号：{artistId}\n姓名：{artistName}\n\n" +
                "【SQL】DELETE FROM Artist WHERE ArtistId = @ArtistId;\n" +
                "若该艺术家还有专辑，数据库会因外键拒绝删除。",
                "确认 DELETE",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                int count = _dbManager.DeleteArtist(artistId);
                lblStatus.Text = count > 0
                    ? $"已删除艺术家 {artistId}（{artistName}）"
                    : "没有删到任何行（编号可能已不存在）";
                txtSqlHint.Text =
                    "【删】DatabaseManager.DeleteArtist(" + artistId + ")\n" +
                    "【SQL】DELETE FROM Artist WHERE ArtistId = @ArtistId;\n" +
                    "【知识点】DELETE 必须带 WHERE；否则可能删光整表。\n" +
                    "【外键】若 Album 仍引用该 ArtistId，删除会失败。";

                MessageBox.Show(
                    count > 0 ? $"已删除 {count} 行。" : "没有删到任何行。",
                    "DELETE 结果",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                RunQuery(
                    "【刚执行过 DELETE】下面是最新艺术家列表。",
                    () => _dbManager.GetArtistsForEdit(),
                    EditMode.Artist);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "删除失败（常见原因：该艺术家还有专辑，外键不允许删）。\n\n" + ex.Message,
                    "错误",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 从当前选中行取出艺术家编号和姓名（兼容「编号/艺术家」别名和 ArtistId/Name 原列名）。
        /// </summary>
        private bool TryGetSelectedArtist(out int artistId, out string artistName)
        {
            artistId = 0;
            artistName = "";
            var row = dataGridView1.CurrentRow;
            if (row == null)
                return false;

            object idValue = null;
            if (dataGridView1.Columns.Contains("ArtistId"))
                idValue = row.Cells["ArtistId"].Value;
            else if (dataGridView1.Columns.Contains("编号"))
                idValue = row.Cells["编号"].Value;

            if (idValue == null || idValue == DBNull.Value)
                return false;
            if (!int.TryParse(idValue.ToString(), out artistId))
                return false;

            if (dataGridView1.Columns.Contains("Name"))
                artistName = Convert.ToString(row.Cells["Name"].Value) ?? "";
            else if (dataGridView1.Columns.Contains("艺术家"))
                artistName = Convert.ToString(row.Cells["艺术家"].Value) ?? "";

            return true;
        }

        // ---------- 只读查询按钮 ----------

        private void btnArtists_Click(object sender, EventArgs e)
        {
            RunQuery(
                "【调用】DatabaseManager.GetAllArtists()\n" +
                "【SQL】SELECT ArtistId AS 编号, Name AS 艺术家 FROM Artist ORDER BY Name;\n" +
                "【知识点】SELECT 取列、FROM 选表、ORDER BY 排序、AS 起中文别名",
                () => _dbManager.GetAllArtists(),
                EditMode.None);
        }

        private void btnBrazilCustomers_Click(object sender, EventArgs e)
        {
            RunQuery(
                "【调用】DatabaseManager.GetCustomersInBrazil()\n" +
                "【SQL】SELECT ... FROM Customer WHERE Country = 'Brazil' ORDER BY LastName;\n" +
                "【知识点】WHERE 条件过滤；|| 拼接名和姓",
                () => _dbManager.GetCustomersInBrazil(),
                EditMode.None);
        }

        private void btnExpensiveTracks_Click(object sender, EventArgs e)
        {
            RunQuery(
                "【调用】DatabaseManager.GetTracksPricedAbove(0.99)\n" +
                "【SQL】SELECT ... FROM Track WHERE UnitPrice > @Price ORDER BY UnitPrice DESC;\n" +
                "【知识点】@Price 参数化传值（这里传入 0.99）；DESC 降序",
                () => _dbManager.GetTracksPricedAbove(0.99m),
                EditMode.None);
        }

        private void btnAlbumsJoin_Click(object sender, EventArgs e)
        {
            RunQuery(
                "【调用】DatabaseManager.GetAlbumsWithArtist()\n" +
                "【SQL】FROM Album INNER JOIN Artist ON Album.ArtistId = Artist.ArtistId;\n" +
                "【知识点】JOIN 拼表；ON 后面写两表关联条件（外键 = 主键）",
                () => _dbManager.GetAlbumsWithArtist(),
                EditMode.None);
        }

        private void btnTracksTripleJoin_Click(object sender, EventArgs e)
        {
            RunQuery(
                "【调用】DatabaseManager.GetTracksWithAlbumAndGenre(200)\n" +
                "【SQL】Track JOIN Album JOIN Genre ... LIMIT 200;\n" +
                "【知识点】多表连续 JOIN；LIMIT 限制行数防止一次加载过多",
                () => _dbManager.GetTracksWithAlbumAndGenre(200),
                EditMode.None);
        }

        private void btnGenreStats_Click(object sender, EventArgs e)
        {
            RunQuery(
                "【调用】DatabaseManager.GetGenreTrackCounts()\n" +
                "【SQL】SELECT Genre.Name, COUNT(Track.TrackId) ... GROUP BY Genre.GenreId;\n" +
                "【知识点】GROUP BY 分组；COUNT 计数 = 每个流派有多少首歌",
                () => _dbManager.GetGenreTrackCounts(),
                EditMode.None);
        }

        private void btnTopCustomers_Click(object sender, EventArgs e)
        {
            RunQuery(
                "【调用】DatabaseManager.GetTopCustomersBySpend(5)\n" +
                "【SQL】SUM(Invoice.Total) ... GROUP BY CustomerId ORDER BY 累计消费 DESC LIMIT 5;\n" +
                "【知识点】SUM 求和；ROUND 保留2位小数；LIMIT 取 TOP N",
                () => _dbManager.GetTopCustomersBySpend(5),
                EditMode.None);
        }

        private void btnTopArtists_Click(object sender, EventArgs e)
        {
            RunQuery(
                "【调用】DatabaseManager.GetTopArtistsByAlbumCount(10)\n" +
                "【SQL】Artist LEFT JOIN Album ... COUNT(Album.AlbumId) ... LIMIT 10;\n" +
                "【知识点】LEFT JOIN 左边全保留；和 INNER JOIN 的区别见方法注释",
                () => _dbManager.GetTopArtistsByAlbumCount(10),
                EditMode.None);
        }

        private void btnLongestTracks_Click(object sender, EventArgs e)
        {
            RunQuery(
                "【调用】DatabaseManager.GetLongestTracks(10)\n" +
                "【SQL】ORDER BY Track.Milliseconds DESC LIMIT 10;\n" +
                "【知识点】按某一列排序后 LIMIT，就是排行榜；毫秒/60000≈分钟",
                () => _dbManager.GetLongestTracks(10),
                EditMode.None);
        }

        private void btnSearchArtist_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("请先输入艺术家关键字，例如 Maiden / U2 / Metallica", "提示");
                return;
            }

            RunQuery(
                "【调用】DatabaseManager.SearchAlbumsByArtistName(\"" + keyword + "\")\n" +
                "【SQL】WHERE Artist.Name LIKE @Keyword   （实际传入 %" + keyword + "%）\n" +
                "【知识点】LIKE 模糊匹配；% 表示任意字符；参数化传值防注入",
                () => _dbManager.SearchAlbumsByArtistName(keyword),
                EditMode.None);
        }

        private void btnSearchCustomer_Click(object sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("请先输入客户姓名关键字，例如 Helena / Luis", "提示");
                return;
            }

            RunQuery(
                "【调用】DatabaseManager.SearchCustomerSpend(\"" + keyword + "\")\n" +
                "【SQL】WHERE FirstName/LastName LIKE @Keyword + LEFT JOIN Invoice + SUM/COUNT\n" +
                "【知识点】模糊搜索 + 分组统计的综合用法（详细见方法注释）",
                () => _dbManager.SearchCustomerSpend(keyword),
                EditMode.None);
        }
    }
}
