namespace IPCClient
{
    partial class ChangeHistoryDialog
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            _layout = new TableLayoutPanel();
            _hint = new Label();
            _pause = new CheckBox();
            _list = new DataGridView();
            _timeColumn = new DataGridViewTextBoxColumn();
            _nameColumn = new DataGridViewTextBoxColumn();
            _addressColumn = new DataGridViewTextBoxColumn();
            _previousColumn = new DataGridViewTextBoxColumn();
            _currentColumn = new DataGridViewTextBoxColumn();
            _timer = new System.Windows.Forms.Timer(components);
            _layout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_list).BeginInit();
            SuspendLayout();
            //
            // _layout
            //
            _layout.ColumnCount = 2;
            _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            _layout.Controls.Add(_hint, 0, 0);
            _layout.Controls.Add(_pause, 1, 0);
            _layout.Controls.Add(_list, 0, 1);
            _layout.Dock = DockStyle.Fill;
            _layout.Location = new Point(16, 16);
            _layout.Margin = new Padding(0);
            _layout.Name = "_layout";
            _layout.RowCount = 2;
            _layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            _layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _layout.Size = new Size(828, 448);
            _layout.TabIndex = 0;
            //
            // _hint
            //
            _hint.AutoEllipsis = true;
            _hint.Dock = DockStyle.Fill;
            _hint.ForeColor = Color.FromArgb(83, 105, 132);
            _hint.Location = new Point(0, 0);
            _hint.Margin = new Padding(0);
            _hint.Name = "_hint";
            _hint.Size = new Size(708, 44);
            _hint.TabIndex = 0;
            _hint.Text = "暂无数值变化记录";
            _hint.TextAlign = ContentAlignment.MiddleLeft;
            _hint.UseMnemonic = false;
            //
            // _pause
            //
            _pause.Anchor = AnchorStyles.Right;
            _pause.AutoSize = true;
            _pause.Location = new Point(741, 10);
            _pause.Name = "_pause";
            _pause.Size = new Size(84, 24);
            _pause.TabIndex = 1;
            _pause.Text = "暂停刷新";
            _pause.UseVisualStyleBackColor = true;
            //
            // _list
            //
            _list.AllowUserToAddRows = false;
            _list.AllowUserToDeleteRows = false;
            _list.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 251, 254);
            _list.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            _list.BackgroundColor = Color.White;
            _list.BorderStyle = BorderStyle.None;
            _list.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _list.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(240, 244, 249);
            dataGridViewCellStyle2.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(83, 105, 132);
            dataGridViewCellStyle2.Padding = new Padding(7, 0, 2, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(240, 244, 249);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(83, 105, 132);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            _list.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            _list.ColumnHeadersHeight = 38;
            _list.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _list.Columns.AddRange(new DataGridViewColumn[] { _timeColumn, _nameColumn, _addressColumn, _previousColumn, _currentColumn });
            _layout.SetColumnSpan(_list, 2);
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(25, 43, 67);
            dataGridViewCellStyle3.Padding = new Padding(7, 0, 2, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(231, 241, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(25, 43, 67);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            _list.DefaultCellStyle = dataGridViewCellStyle3;
            _list.Dock = DockStyle.Fill;
            _list.EnableHeadersVisualStyles = false;
            _list.GridColor = Color.FromArgb(229, 236, 244);
            _list.Location = new Point(0, 44);
            _list.Margin = new Padding(0);
            _list.MultiSelect = false;
            _list.Name = "_list";
            _list.ReadOnly = true;
            _list.RowHeadersVisible = false;
            _list.RowTemplate.Height = 39;
            _list.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _list.Size = new Size(828, 404);
            _list.TabIndex = 2;
            _list.VirtualMode = true;
            _list.CellDoubleClick += List_CellDoubleClick;
            _list.CellValueNeeded += List_CellValueNeeded;
            //
            // _timeColumn
            //
            _timeColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _timeColumn.FillWeight = 155F;
            _timeColumn.HeaderText = "变化时间";
            _timeColumn.MinimumWidth = 182;
            _timeColumn.Name = "_timeColumn";
            _timeColumn.ReadOnly = true;
            _timeColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // _nameColumn
            //
            _nameColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _nameColumn.HeaderText = "点位名称";
            _nameColumn.MinimumWidth = 115;
            _nameColumn.Name = "_nameColumn";
            _nameColumn.ReadOnly = true;
            _nameColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // _addressColumn
            //
            _addressColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _addressColumn.HeaderText = "地址";
            _addressColumn.MinimumWidth = 106;
            _addressColumn.Name = "_addressColumn";
            _addressColumn.ReadOnly = true;
            _addressColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // _previousColumn
            //
            _previousColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            _previousColumn.FillWeight = 128F;
            _previousColumn.HeaderText = "变化前";
            _previousColumn.MinimumWidth = 114;
            _previousColumn.Name = "_previousColumn";
            _previousColumn.ReadOnly = true;
            _previousColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // _currentColumn
            //
            _currentColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(0, 127, 94);
            _currentColumn.DefaultCellStyle = dataGridViewCellStyle4;
            _currentColumn.FillWeight = 128F;
            _currentColumn.HeaderText = "变化后";
            _currentColumn.MinimumWidth = 114;
            _currentColumn.Name = "_currentColumn";
            _currentColumn.ReadOnly = true;
            _currentColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // _timer
            //
            _timer.Interval = 500;
            _timer.Tick += Timer_Tick;
            //
            // ChangeHistoryDialog
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(860, 480);
            Controls.Add(_layout);
            Font = new Font("Microsoft YaHei UI", 10F);
            KeyPreview = true;
            MinimumSize = new Size(620, 300);
            Name = "ChangeHistoryDialog";
            Padding = new Padding(16);
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "变化记录";
            Load += ChangeHistoryDialog_Load;
            KeyDown += ChangeHistoryDialog_KeyDown;
            _layout.ResumeLayout(false);
            _layout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)_list).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel _layout;
        private Label _hint;
        private CheckBox _pause;
        private DataGridView _list;
        private DataGridViewTextBoxColumn _timeColumn;
        private DataGridViewTextBoxColumn _nameColumn;
        private DataGridViewTextBoxColumn _addressColumn;
        private DataGridViewTextBoxColumn _previousColumn;
        private DataGridViewTextBoxColumn _currentColumn;
        private System.Windows.Forms.Timer _timer;
    }
}
