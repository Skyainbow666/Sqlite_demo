namespace DataBase
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.panelSearch = new System.Windows.Forms.Panel();
            this.lblKeyword = new System.Windows.Forms.Label();
            this.txtKeyword = new System.Windows.Forms.TextBox();
            this.btnSearchArtist = new System.Windows.Forms.Button();
            this.btnSearchCustomer = new System.Windows.Forms.Button();
            this.btnEditArtists = new System.Windows.Forms.Button();
            this.btnEditCustomers = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.panelButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnArtists = new System.Windows.Forms.Button();
            this.btnBrazilCustomers = new System.Windows.Forms.Button();
            this.btnExpensiveTracks = new System.Windows.Forms.Button();
            this.btnAlbumsJoin = new System.Windows.Forms.Button();
            this.btnTracksTripleJoin = new System.Windows.Forms.Button();
            this.btnGenreStats = new System.Windows.Forms.Button();
            this.btnTopCustomers = new System.Windows.Forms.Button();
            this.btnTopArtists = new System.Windows.Forms.Button();
            this.btnLongestTracks = new System.Windows.Forms.Button();
            this.btnAddArtist = new System.Windows.Forms.Button();
            this.btnDeleteArtist = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txtSqlHint = new System.Windows.Forms.TextBox();
            this.panelTop.SuspendLayout();
            this.panelSearch.SuspendLayout();
            this.panelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Controls.Add(this.lblStatus);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1000, 48);
            this.panelTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(280, 27);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Chinook 音乐商店 · SQL 练习";
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatus.Location = new System.Drawing.Point(520, 14);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(468, 23);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "尚未连接";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panelSearch
            // 
            this.panelSearch.Controls.Add(this.lblKeyword);
            this.panelSearch.Controls.Add(this.txtKeyword);
            this.panelSearch.Controls.Add(this.btnSearchArtist);
            this.panelSearch.Controls.Add(this.btnSearchCustomer);
            this.panelSearch.Controls.Add(this.btnEditArtists);
            this.panelSearch.Controls.Add(this.btnEditCustomers);
            this.panelSearch.Controls.Add(this.btnSave);
            this.panelSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSearch.Location = new System.Drawing.Point(0, 48);
            this.panelSearch.Name = "panelSearch";
            this.panelSearch.Size = new System.Drawing.Size(1000, 48);
            this.panelSearch.TabIndex = 1;
            // 
            // lblKeyword
            // 
            this.lblKeyword.AutoSize = true;
            this.lblKeyword.Location = new System.Drawing.Point(14, 16);
            this.lblKeyword.Name = "lblKeyword";
            this.lblKeyword.Size = new System.Drawing.Size(52, 15);
            this.lblKeyword.TabIndex = 0;
            this.lblKeyword.Text = "关键字";
            // 
            // txtKeyword
            // 
            this.txtKeyword.Location = new System.Drawing.Point(72, 12);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Size = new System.Drawing.Size(220, 25);
            this.txtKeyword.TabIndex = 1;
            this.txtKeyword.Text = "Maiden";
            // 
            // btnSearchArtist
            // 
            this.btnSearchArtist.Location = new System.Drawing.Point(310, 10);
            this.btnSearchArtist.Name = "btnSearchArtist";
            this.btnSearchArtist.Size = new System.Drawing.Size(120, 30);
            this.btnSearchArtist.TabIndex = 2;
            this.btnSearchArtist.Text = "搜艺术家专辑";
            this.btnSearchArtist.UseVisualStyleBackColor = true;
            this.btnSearchArtist.Click += new System.EventHandler(this.btnSearchArtist_Click);
            // 
            // btnSearchCustomer
            // 
            this.btnSearchCustomer.Location = new System.Drawing.Point(480, 10);
            this.btnSearchCustomer.Name = "btnSearchCustomer";
            this.btnSearchCustomer.Size = new System.Drawing.Size(120, 30);
            this.btnSearchCustomer.TabIndex = 3;
            this.btnSearchCustomer.Text = "搜客户消费";
            this.btnSearchCustomer.UseVisualStyleBackColor = true;
            this.btnSearchCustomer.Click += new System.EventHandler(this.btnSearchCustomer_Click);
            // 
            // btnEditArtists
            // 
            this.btnEditArtists.Location = new System.Drawing.Point(610, 10);
            this.btnEditArtists.Name = "btnEditArtists";
            this.btnEditArtists.Size = new System.Drawing.Size(110, 30);
            this.btnEditArtists.TabIndex = 4;
            this.btnEditArtists.Text = "编辑艺术家";
            this.btnEditArtists.UseVisualStyleBackColor = true;
            this.btnEditArtists.Click += new System.EventHandler(this.btnEditArtists_Click);
            // 
            // btnEditCustomers
            // 
            this.btnEditCustomers.Location = new System.Drawing.Point(726, 10);
            this.btnEditCustomers.Name = "btnEditCustomers";
            this.btnEditCustomers.Size = new System.Drawing.Size(100, 30);
            this.btnEditCustomers.TabIndex = 5;
            this.btnEditCustomers.Text = "编辑客户";
            this.btnEditCustomers.UseVisualStyleBackColor = true;
            this.btnEditCustomers.Click += new System.EventHandler(this.btnEditCustomers_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(50)))));
            this.btnSave.Enabled = false;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(832, 10);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(150, 30);
            this.btnSave.TabIndex = 6;
            this.btnSave.Text = "保存到数据库";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // panelButtons
            // 
            this.panelButtons.AutoSize = true;
            this.panelButtons.Controls.Add(this.btnArtists);
            this.panelButtons.Controls.Add(this.btnBrazilCustomers);
            this.panelButtons.Controls.Add(this.btnExpensiveTracks);
            this.panelButtons.Controls.Add(this.btnAlbumsJoin);
            this.panelButtons.Controls.Add(this.btnTracksTripleJoin);
            this.panelButtons.Controls.Add(this.btnGenreStats);
            this.panelButtons.Controls.Add(this.btnTopCustomers);
            this.panelButtons.Controls.Add(this.btnTopArtists);
            this.panelButtons.Controls.Add(this.btnLongestTracks);
            this.panelButtons.Controls.Add(this.btnAddArtist);
            this.panelButtons.Controls.Add(this.btnDeleteArtist);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelButtons.Location = new System.Drawing.Point(0, 96);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.panelButtons.Size = new System.Drawing.Size(1000, 86);
            this.panelButtons.TabIndex = 2;
            // 
            // btnArtists
            // 
            this.btnArtists.Margin = new System.Windows.Forms.Padding(4);
            this.btnArtists.Name = "btnArtists";
            this.btnArtists.Size = new System.Drawing.Size(140, 34);
            this.btnArtists.TabIndex = 0;
            this.btnArtists.Text = "1.全部艺术家";
            this.btnArtists.UseVisualStyleBackColor = true;
            this.btnArtists.Click += new System.EventHandler(this.btnArtists_Click);
            // 
            // btnBrazilCustomers
            // 
            this.btnBrazilCustomers.Margin = new System.Windows.Forms.Padding(4);
            this.btnBrazilCustomers.Name = "btnBrazilCustomers";
            this.btnBrazilCustomers.Size = new System.Drawing.Size(140, 34);
            this.btnBrazilCustomers.TabIndex = 1;
            this.btnBrazilCustomers.Text = "2.巴西客户";
            this.btnBrazilCustomers.UseVisualStyleBackColor = true;
            this.btnBrazilCustomers.Click += new System.EventHandler(this.btnBrazilCustomers_Click);
            // 
            // btnExpensiveTracks
            // 
            this.btnExpensiveTracks.Margin = new System.Windows.Forms.Padding(4);
            this.btnExpensiveTracks.Name = "btnExpensiveTracks";
            this.btnExpensiveTracks.Size = new System.Drawing.Size(150, 34);
            this.btnExpensiveTracks.TabIndex = 2;
            this.btnExpensiveTracks.Text = "3.单价>0.99曲目";
            this.btnExpensiveTracks.UseVisualStyleBackColor = true;
            this.btnExpensiveTracks.Click += new System.EventHandler(this.btnExpensiveTracks_Click);
            // 
            // btnAlbumsJoin
            // 
            this.btnAlbumsJoin.Margin = new System.Windows.Forms.Padding(4);
            this.btnAlbumsJoin.Name = "btnAlbumsJoin";
            this.btnAlbumsJoin.Size = new System.Drawing.Size(150, 34);
            this.btnAlbumsJoin.TabIndex = 3;
            this.btnAlbumsJoin.Text = "4.专辑+艺术家";
            this.btnAlbumsJoin.UseVisualStyleBackColor = true;
            this.btnAlbumsJoin.Click += new System.EventHandler(this.btnAlbumsJoin_Click);
            // 
            // btnTracksTripleJoin
            // 
            this.btnTracksTripleJoin.Margin = new System.Windows.Forms.Padding(4);
            this.btnTracksTripleJoin.Name = "btnTracksTripleJoin";
            this.btnTracksTripleJoin.Size = new System.Drawing.Size(160, 34);
            this.btnTracksTripleJoin.TabIndex = 4;
            this.btnTracksTripleJoin.Text = "5.曲目+专辑+流派";
            this.btnTracksTripleJoin.UseVisualStyleBackColor = true;
            this.btnTracksTripleJoin.Click += new System.EventHandler(this.btnTracksTripleJoin_Click);
            // 
            // btnGenreStats
            // 
            this.btnGenreStats.Margin = new System.Windows.Forms.Padding(4);
            this.btnGenreStats.Name = "btnGenreStats";
            this.btnGenreStats.Size = new System.Drawing.Size(140, 34);
            this.btnGenreStats.TabIndex = 5;
            this.btnGenreStats.Text = "6.流派统计";
            this.btnGenreStats.UseVisualStyleBackColor = true;
            this.btnGenreStats.Click += new System.EventHandler(this.btnGenreStats_Click);
            // 
            // btnTopCustomers
            // 
            this.btnTopCustomers.Margin = new System.Windows.Forms.Padding(4);
            this.btnTopCustomers.Name = "btnTopCustomers";
            this.btnTopCustomers.Size = new System.Drawing.Size(150, 34);
            this.btnTopCustomers.TabIndex = 6;
            this.btnTopCustomers.Text = "7.消费TOP5客户";
            this.btnTopCustomers.UseVisualStyleBackColor = true;
            this.btnTopCustomers.Click += new System.EventHandler(this.btnTopCustomers_Click);
            // 
            // btnTopArtists
            // 
            this.btnTopArtists.Margin = new System.Windows.Forms.Padding(4);
            this.btnTopArtists.Name = "btnTopArtists";
            this.btnTopArtists.Size = new System.Drawing.Size(160, 34);
            this.btnTopArtists.TabIndex = 7;
            this.btnTopArtists.Text = "8.专辑数TOP10艺人";
            this.btnTopArtists.UseVisualStyleBackColor = true;
            this.btnTopArtists.Click += new System.EventHandler(this.btnTopArtists_Click);
            // 
            // btnLongestTracks
            // 
            this.btnLongestTracks.Margin = new System.Windows.Forms.Padding(4);
            this.btnLongestTracks.Name = "btnLongestTracks";
            this.btnLongestTracks.Size = new System.Drawing.Size(150, 34);
            this.btnLongestTracks.TabIndex = 8;
            this.btnLongestTracks.Text = "9.最长曲目TOP10";
            this.btnLongestTracks.UseVisualStyleBackColor = true;
            this.btnLongestTracks.Click += new System.EventHandler(this.btnLongestTracks_Click);
            // 
            // btnAddArtist
            // 
            this.btnAddArtist.Margin = new System.Windows.Forms.Padding(4);
            this.btnAddArtist.Name = "btnAddArtist";
            this.btnAddArtist.Size = new System.Drawing.Size(150, 34);
            this.btnAddArtist.TabIndex = 9;
            this.btnAddArtist.Text = "10.添加艺术家";
            this.btnAddArtist.UseVisualStyleBackColor = true;
            this.btnAddArtist.Click += new System.EventHandler(this.btnAddArtist_Click);
            // 
            // btnDeleteArtist
            // 
            this.btnDeleteArtist.Margin = new System.Windows.Forms.Padding(4);
            this.btnDeleteArtist.Name = "btnDeleteArtist";
            this.btnDeleteArtist.Size = new System.Drawing.Size(160, 34);
            this.btnDeleteArtist.TabIndex = 10;
            this.btnDeleteArtist.Text = "11.删除选中艺术家";
            this.btnDeleteArtist.UseVisualStyleBackColor = true;
            this.btnDeleteArtist.Click += new System.EventHandler(this.btnDeleteArtist_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            // EnableWithoutHeaderText：Ctrl+C 只复制单元格内容，不带表头
            this.dataGridView1.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 182);
            this.dataGridView1.MultiSelect = true;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 27;
            // CellSelect：可以点选某一个单元格（例如只选中艺术家名字），再 Ctrl+C 复制
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1000, 318);
            this.dataGridView1.TabIndex = 3;
            this.dataGridView1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dataGridView1_KeyDown);
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            // 
            // txtSqlHint
            // 
            this.txtSqlHint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.txtSqlHint.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.txtSqlHint.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtSqlHint.Location = new System.Drawing.Point(0, 500);
            this.txtSqlHint.Multiline = true;
            this.txtSqlHint.Name = "txtSqlHint";
            this.txtSqlHint.ReadOnly = true;
            this.txtSqlHint.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSqlHint.Size = new System.Drawing.Size(1000, 100);
            this.txtSqlHint.TabIndex = 4;
            this.txtSqlHint.Text = "点击上方按钮执行查询，这里会显示对应 SQL 知识点说明。";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.txtSqlHint);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this.panelSearch);
            this.Controls.Add(this.panelTop);
            this.MinimumSize = new System.Drawing.Size(900, 550);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chinook SQLite 查询练习";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelSearch.ResumeLayout(false);
            this.panelSearch.PerformLayout();
            this.panelButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Panel panelSearch;
        private System.Windows.Forms.Label lblKeyword;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.Button btnSearchArtist;
        private System.Windows.Forms.Button btnSearchCustomer;
        private System.Windows.Forms.Button btnEditArtists;
        private System.Windows.Forms.Button btnEditCustomers;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.FlowLayoutPanel panelButtons;
        private System.Windows.Forms.Button btnArtists;
        private System.Windows.Forms.Button btnBrazilCustomers;
        private System.Windows.Forms.Button btnExpensiveTracks;
        private System.Windows.Forms.Button btnAlbumsJoin;
        private System.Windows.Forms.Button btnTracksTripleJoin;
        private System.Windows.Forms.Button btnGenreStats;
        private System.Windows.Forms.Button btnTopCustomers;
        private System.Windows.Forms.Button btnTopArtists;
        private System.Windows.Forms.Button btnLongestTracks;
        private System.Windows.Forms.Button btnAddArtist;
        private System.Windows.Forms.Button btnDeleteArtist;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txtSqlHint;
    }
}
