namespace IPCClient
{
    partial class DriverSettingsDialog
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
            _driverName = new Label();
            _scroll = new Panel();
            _parameters = new TableLayoutPanel();
            _parameterCaption = new Label();
            _valueCaption = new Label();
            _footer = new Panel();
            _requiredHint = new Label();
            _cancelButton = new Button();
            _saveButton = new Button();
            _scroll.SuspendLayout();
            _parameters.SuspendLayout();
            _footer.SuspendLayout();
            SuspendLayout();
            //
            // _driverName
            //
            _driverName.AutoEllipsis = true;
            _driverName.BackColor = Color.FromArgb(20, 39, 65);
            _driverName.Dock = DockStyle.Top;
            _driverName.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            _driverName.ForeColor = Color.White;
            _driverName.Location = new Point(0, 0);
            _driverName.Name = "_driverName";
            _driverName.Padding = new Padding(20, 0, 20, 0);
            _driverName.Size = new Size(600, 48);
            _driverName.TabIndex = 0;
            _driverName.Text = "设备协议";
            _driverName.TextAlign = ContentAlignment.MiddleLeft;
            _driverName.UseMnemonic = false;
            //
            // _scroll
            //
            _scroll.AutoScroll = true;
            _scroll.Controls.Add(_parameters);
            _scroll.Dock = DockStyle.Fill;
            _scroll.Location = new Point(0, 48);
            _scroll.Name = "_scroll";
            _scroll.Size = new Size(600, 457);
            _scroll.TabIndex = 1;
            //
            // _parameters
            //
            _parameters.AutoSize = true;
            _parameters.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _parameters.ColumnCount = 2;
            _parameters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39F));
            _parameters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 61F));
            _parameters.Controls.Add(_parameterCaption, 0, 0);
            _parameters.Controls.Add(_valueCaption, 1, 0);
            _parameters.Dock = DockStyle.Top;
            _parameters.Location = new Point(0, 0);
            _parameters.Name = "_parameters";
            _parameters.Padding = new Padding(20, 14, 20, 16);
            _parameters.RowCount = 1;
            _parameters.RowStyles.Add(new RowStyle());
            _parameters.Size = new Size(600, 50);
            _parameters.TabIndex = 0;
            //
            // _parameterCaption
            //
            _parameterCaption.AutoSize = true;
            _parameterCaption.ForeColor = Color.FromArgb(83, 105, 132);
            _parameterCaption.Location = new Point(20, 14);
            _parameterCaption.Margin = new Padding(0);
            _parameterCaption.Name = "_parameterCaption";
            _parameterCaption.Size = new Size(65, 20);
            _parameterCaption.TabIndex = 0;
            _parameterCaption.Text = "参数名称";
            //
            // _valueCaption
            //
            _valueCaption.AutoSize = true;
            _valueCaption.ForeColor = Color.FromArgb(83, 105, 132);
            _valueCaption.Location = new Point(238, 14);
            _valueCaption.Margin = new Padding(0);
            _valueCaption.Name = "_valueCaption";
            _valueCaption.Size = new Size(51, 20);
            _valueCaption.TabIndex = 1;
            _valueCaption.Text = "参数值";
            //
            // _footer
            //
            _footer.BackColor = Color.FromArgb(248, 250, 252);
            _footer.Controls.Add(_requiredHint);
            _footer.Controls.Add(_cancelButton);
            _footer.Controls.Add(_saveButton);
            _footer.Dock = DockStyle.Bottom;
            _footer.Location = new Point(0, 505);
            _footer.Name = "_footer";
            _footer.Size = new Size(600, 55);
            _footer.TabIndex = 2;
            //
            // _requiredHint
            //
            _requiredHint.AutoSize = true;
            _requiredHint.ForeColor = Color.FromArgb(83, 105, 132);
            _requiredHint.Location = new Point(20, 17);
            _requiredHint.Name = "_requiredHint";
            _requiredHint.Size = new Size(82, 20);
            _requiredHint.TabIndex = 0;
            _requiredHint.Text = "* 为必填项";
            //
            // _cancelButton
            //
            _cancelButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _cancelButton.BackColor = Color.White;
            _cancelButton.DialogResult = DialogResult.Cancel;
            _cancelButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            _cancelButton.FlatStyle = FlatStyle.Flat;
            _cancelButton.Location = new Point(386, 10);
            _cancelButton.Name = "_cancelButton";
            _cancelButton.Size = new Size(92, 35);
            _cancelButton.TabIndex = 2;
            _cancelButton.Text = "取消";
            _cancelButton.UseVisualStyleBackColor = false;
            //
            // _saveButton
            //
            _saveButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _saveButton.BackColor = Color.FromArgb(37, 99, 235);
            _saveButton.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            _saveButton.FlatStyle = FlatStyle.Flat;
            _saveButton.ForeColor = Color.White;
            _saveButton.Location = new Point(488, 10);
            _saveButton.Name = "_saveButton";
            _saveButton.Size = new Size(92, 35);
            _saveButton.TabIndex = 1;
            _saveButton.Text = "确定";
            _saveButton.UseVisualStyleBackColor = false;
            _saveButton.Click += SaveButton_Click;
            //
            // DriverSettingsDialog
            //
            AcceptButton = _saveButton;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = _cancelButton;
            ClientSize = new Size(600, 560);
            Controls.Add(_scroll);
            Controls.Add(_footer);
            Controls.Add(_driverName);
            Font = new Font("Microsoft YaHei UI", 10F);
            ForeColor = Color.FromArgb(30, 41, 59);
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(420, 240);
            Name = "DriverSettingsDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "协议参数";
            _scroll.ResumeLayout(false);
            _scroll.PerformLayout();
            _parameters.ResumeLayout(false);
            _parameters.PerformLayout();
            _footer.ResumeLayout(false);
            _footer.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label _driverName;
        private Panel _scroll;
        private TableLayoutPanel _parameters;
        private Label _parameterCaption;
        private Label _valueCaption;
        private Panel _footer;
        private Label _requiredHint;
        private Button _cancelButton;
        private Button _saveButton;
    }
}
