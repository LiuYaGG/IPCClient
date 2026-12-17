namespace IPCClient
{
    partial class DetailDialog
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
            _body = new TextBox();
            SuspendLayout();
            //
            // _body
            //
            _body.BackColor = Color.White;
            _body.BorderStyle = BorderStyle.None;
            _body.Dock = DockStyle.Fill;
            _body.Location = new Point(16, 16);
            _body.Multiline = true;
            _body.Name = "_body";
            _body.ReadOnly = true;
            _body.ScrollBars = ScrollBars.Vertical;
            _body.Size = new Size(588, 288);
            _body.TabIndex = 0;
            //
            // DetailDialog
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(620, 320);
            Controls.Add(_body);
            Font = new Font("Microsoft YaHei UI", 10F);
            KeyPreview = true;
            MinimizeBox = false;
            Name = "DetailDialog";
            Padding = new Padding(16);
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "详情";
            Shown += DetailDialog_Shown;
            KeyDown += DetailDialog_KeyDown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox _body;
    }
}
