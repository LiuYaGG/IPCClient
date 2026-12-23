namespace IPCClient
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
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
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            headerPanel = new Panel();
            signalMark = new Panel();
            titleLabel = new Label();
            _global = new Label();
            _import = new Button();
            _export = new Button();
            deviceTabs = new TabControl();
            tabVirtual = new TabPage();
            pageVirtualConnectionTitle = new Label();
            pageVirtualCapability = new Label();
            pageVirtualSimulate = new CheckBox();
            pageVirtualStatus = new Label();
            pageVirtualEndpointFields = new TableLayoutPanel();
            pageVirtualDriverLabel = new Label();
            pageVirtualHostLabel = new Label();
            pageVirtualDriver = new ComboBox();
            pageVirtualHost = new TextBox();
            pageVirtualPortLabel = new Label();
            pageVirtualPort = new NumericUpDown();
            pageVirtualPeriodLabel = new Label();
            pageVirtualPeriod = new NumericUpDown();
            pageVirtualSettings = new Button();
            pageVirtualTest = new Button();
            pageVirtualConnect = new Button();
            tabSiemens = new TabPage();
            pageSiemensConnectionTitle = new Label();
            pageSiemensCapability = new Label();
            pageSiemensStatus = new Label();
            pageSiemensEndpointFields = new TableLayoutPanel();
            pageSiemensDriverLabel = new Label();
            pageSiemensHostLabel = new Label();
            pageSiemensDriver = new ComboBox();
            pageSiemensHost = new TextBox();
            pageSiemensPortLabel = new Label();
            pageSiemensPort = new NumericUpDown();
            pageSiemensPeriodLabel = new Label();
            pageSiemensPeriod = new NumericUpDown();
            pageSiemensSettings = new Button();
            pageSiemensTest = new Button();
            pageSiemensConnect = new Button();
            tabMitsubishi = new TabPage();
            pageMitsubishiConnectionTitle = new Label();
            pageMitsubishiCapability = new Label();
            pageMitsubishiStatus = new Label();
            pageMitsubishiEndpointFields = new TableLayoutPanel();
            pageMitsubishiDriverLabel = new Label();
            pageMitsubishiHostLabel = new Label();
            pageMitsubishiDriver = new ComboBox();
            pageMitsubishiHost = new TextBox();
            pageMitsubishiPortLabel = new Label();
            pageMitsubishiPort = new NumericUpDown();
            pageMitsubishiPeriodLabel = new Label();
            pageMitsubishiPeriod = new NumericUpDown();
            pageMitsubishiSettings = new Button();
            pageMitsubishiTest = new Button();
            pageMitsubishiConnect = new Button();
            tabModbus = new TabPage();
            pageModbusConnectionTitle = new Label();
            pageModbusCapability = new Label();
            pageModbusStatus = new Label();
            pageModbusEndpointFields = new TableLayoutPanel();
            pageModbusDriverLabel = new Label();
            pageModbusHostLabel = new Label();
            pageModbusDriver = new ComboBox();
            pageModbusHost = new TextBox();
            pageModbusPortLabel = new Label();
            pageModbusPort = new NumericUpDown();
            pageModbusPeriodLabel = new Label();
            pageModbusPeriod = new NumericUpDown();
            pageModbusSettings = new Button();
            pageModbusTest = new Button();
            pageModbusConnect = new Button();
            tabOmron = new TabPage();
            pageOmronConnectionTitle = new Label();
            pageOmronCapability = new Label();
            pageOmronStatus = new Label();
            pageOmronEndpointFields = new TableLayoutPanel();
            pageOmronDriverLabel = new Label();
            pageOmronHostLabel = new Label();
            pageOmronDriver = new ComboBox();
            pageOmronHost = new TextBox();
            pageOmronPortLabel = new Label();
            pageOmronPort = new NumericUpDown();
            pageOmronPeriodLabel = new Label();
            pageOmronPeriod = new NumericUpDown();
            pageOmronSettings = new Button();
            pageOmronTest = new Button();
            pageOmronConnect = new Button();
            tabRockwell = new TabPage();
            pageRockwellConnectionTitle = new Label();
            pageRockwellCapability = new Label();
            pageRockwellStatus = new Label();
            pageRockwellEndpointFields = new TableLayoutPanel();
            pageRockwellDriverLabel = new Label();
            pageRockwellHostLabel = new Label();
            pageRockwellDriver = new ComboBox();
            pageRockwellHost = new TextBox();
            pageRockwellPortLabel = new Label();
            pageRockwellPort = new NumericUpDown();
            pageRockwellPeriodLabel = new Label();
            pageRockwellPeriod = new NumericUpDown();
            pageRockwellSettings = new Button();
            pageRockwellTest = new Button();
            pageRockwellConnect = new Button();
            tabBeckhoff = new TabPage();
            pageBeckhoffConnectionTitle = new Label();
            pageBeckhoffCapability = new Label();
            pageBeckhoffStatus = new Label();
            pageBeckhoffEndpointFields = new TableLayoutPanel();
            pageBeckhoffDriverLabel = new Label();
            pageBeckhoffHostLabel = new Label();
            pageBeckhoffDriver = new ComboBox();
            pageBeckhoffHost = new TextBox();
            pageBeckhoffPortLabel = new Label();
            pageBeckhoffPort = new NumericUpDown();
            pageBeckhoffPeriodLabel = new Label();
            pageBeckhoffPeriod = new NumericUpDown();
            pageBeckhoffSettings = new Button();
            pageBeckhoffTest = new Button();
            pageBeckhoffConnect = new Button();
            tabLocalPlc = new TabPage();
            pageLocalPlcConnectionTitle = new Label();
            pageLocalPlcCapability = new Label();
            pageLocalPlcStatus = new Label();
            pageLocalPlcEndpointFields = new TableLayoutPanel();
            pageLocalPlcDriverLabel = new Label();
            pageLocalPlcHostLabel = new Label();
            pageLocalPlcDriver = new ComboBox();
            pageLocalPlcHost = new TextBox();
            pageLocalPlcPortLabel = new Label();
            pageLocalPlcPort = new NumericUpDown();
            pageLocalPlcPeriodLabel = new Label();
            pageLocalPlcPeriod = new NumericUpDown();
            pageLocalPlcSettings = new Button();
            pageLocalPlcTest = new Button();
            pageLocalPlcConnect = new Button();
            tabOtherPlc = new TabPage();
            pageOtherPlcConnectionTitle = new Label();
            pageOtherPlcCapability = new Label();
            pageOtherPlcStatus = new Label();
            pageOtherPlcEndpointFields = new TableLayoutPanel();
            pageOtherPlcDriverLabel = new Label();
            pageOtherPlcHostLabel = new Label();
            pageOtherPlcDriver = new ComboBox();
            pageOtherPlcHost = new TextBox();
            pageOtherPlcPortLabel = new Label();
            pageOtherPlcPort = new NumericUpDown();
            pageOtherPlcPeriodLabel = new Label();
            pageOtherPlcPeriod = new NumericUpDown();
            pageOtherPlcSettings = new Button();
            pageOtherPlcTest = new Button();
            pageOtherPlcConnect = new Button();
            tabRobot = new TabPage();
            pageRobotConnectionTitle = new Label();
            pageRobotCapability = new Label();
            pageRobotStatus = new Label();
            pageRobotEndpointFields = new TableLayoutPanel();
            pageRobotDriverLabel = new Label();
            pageRobotHostLabel = new Label();
            pageRobotDriver = new ComboBox();
            pageRobotHost = new TextBox();
            pageRobotPortLabel = new Label();
            pageRobotPort = new NumericUpDown();
            pageRobotPeriodLabel = new Label();
            pageRobotPeriod = new NumericUpDown();
            pageRobotSettings = new Button();
            pageRobotTest = new Button();
            pageRobotConnect = new Button();
            tabIndustrial = new TabPage();
            pageIndustrialConnectionTitle = new Label();
            pageIndustrialCapability = new Label();
            pageIndustrialStatus = new Label();
            pageIndustrialEndpointFields = new TableLayoutPanel();
            pageIndustrialDriverLabel = new Label();
            pageIndustrialHostLabel = new Label();
            pageIndustrialDriver = new ComboBox();
            pageIndustrialHost = new TextBox();
            pageIndustrialPortLabel = new Label();
            pageIndustrialPort = new NumericUpDown();
            pageIndustrialPeriodLabel = new Label();
            pageIndustrialPeriod = new NumericUpDown();
            pageIndustrialSettings = new Button();
            pageIndustrialTest = new Button();
            pageIndustrialConnect = new Button();
            tabMeter = new TabPage();
            pageMeterConnectionTitle = new Label();
            pageMeterCapability = new Label();
            pageMeterStatus = new Label();
            pageMeterEndpointFields = new TableLayoutPanel();
            pageMeterDriverLabel = new Label();
            pageMeterHostLabel = new Label();
            pageMeterDriver = new ComboBox();
            pageMeterHost = new TextBox();
            pageMeterPortLabel = new Label();
            pageMeterPort = new NumericUpDown();
            pageMeterPeriodLabel = new Label();
            pageMeterPeriod = new NumericUpDown();
            pageMeterSettings = new Button();
            pageMeterTest = new Button();
            pageMeterConnect = new Button();
            tabEquipment = new TabPage();
            pageEquipmentConnectionTitle = new Label();
            pageEquipmentCapability = new Label();
            pageEquipmentStatus = new Label();
            pageEquipmentEndpointFields = new TableLayoutPanel();
            pageEquipmentDriverLabel = new Label();
            pageEquipmentHostLabel = new Label();
            pageEquipmentDriver = new ComboBox();
            pageEquipmentHost = new TextBox();
            pageEquipmentPortLabel = new Label();
            pageEquipmentPort = new NumericUpDown();
            pageEquipmentPeriodLabel = new Label();
            pageEquipmentPeriod = new NumericUpDown();
            pageEquipmentSettings = new Button();
            pageEquipmentTest = new Button();
            pageEquipmentConnect = new Button();
            monitorPanel = new Panel();
            monitorTitle = new Label();
            _count = new Label();
            filterLabel = new Label();
            _search = new TextBox();
            _changes = new Button();
            _write = new Button();
            _edit = new Button();
            _remove = new Button();
            pointFields = new TableLayoutPanel();
            _addressLabel = new Label();
            pointNameLabel = new Label();
            _address = new TextBox();
            _pointName = new TextBox();
            typeLabel = new Label();
            _type = new ComboBox();
            lengthLabel = new Label();
            _length = new NumericUpDown();
            offsetLabel = new Label();
            _offset = new NumericUpDown();
            tagPeriodLabel = new Label();
            _tagPeriod = new NumericUpDown();
            _save = new Button();
            _grid = new DataGridView();
            colPoint = new DataGridViewTextBoxColumn();
            colAddress = new DataGridViewTextBoxColumn();
            colType = new DataGridViewTextBoxColumn();
            colPeriod = new DataGridViewTextBoxColumn();
            colValue = new DataGridViewTextBoxColumn();
            colPrevious = new DataGridViewTextBoxColumn();
            colQuality = new DataGridViewTextBoxColumn();
            colChanges = new DataGridViewTextBoxColumn();
            colTime = new DataGridViewTextBoxColumn();
            colError = new DataGridViewTextBoxColumn();
            _message = new Label();
            _reads = new Label();
            _tips = new ToolTip(components);
            _refresh = new System.Windows.Forms.Timer(components);
            headerPanel.SuspendLayout();
            signalMark.SuspendLayout();
            deviceTabs.SuspendLayout();
            tabVirtual.SuspendLayout();
            pageVirtualEndpointFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pageVirtualPort).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pageVirtualPeriod).BeginInit();
            tabSiemens.SuspendLayout();
            pageSiemensEndpointFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pageSiemensPort).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pageSiemensPeriod).BeginInit();
            tabMitsubishi.SuspendLayout();
            pageMitsubishiEndpointFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pageMitsubishiPort).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pageMitsubishiPeriod).BeginInit();
            tabModbus.SuspendLayout();
            pageModbusEndpointFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pageModbusPort).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pageModbusPeriod).BeginInit();
            tabOmron.SuspendLayout();
            pageOmronEndpointFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pageOmronPort).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pageOmronPeriod).BeginInit();
            tabRockwell.SuspendLayout();
            pageRockwellEndpointFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pageRockwellPort).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pageRockwellPeriod).BeginInit();
            tabBeckhoff.SuspendLayout();
            pageBeckhoffEndpointFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pageBeckhoffPort).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pageBeckhoffPeriod).BeginInit();
            tabLocalPlc.SuspendLayout();
            pageLocalPlcEndpointFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pageLocalPlcPort).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pageLocalPlcPeriod).BeginInit();
            tabOtherPlc.SuspendLayout();
            pageOtherPlcEndpointFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pageOtherPlcPort).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pageOtherPlcPeriod).BeginInit();
            tabRobot.SuspendLayout();
            pageRobotEndpointFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pageRobotPort).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pageRobotPeriod).BeginInit();
            tabIndustrial.SuspendLayout();
            pageIndustrialEndpointFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pageIndustrialPort).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pageIndustrialPeriod).BeginInit();
            tabMeter.SuspendLayout();
            pageMeterEndpointFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pageMeterPort).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pageMeterPeriod).BeginInit();
            tabEquipment.SuspendLayout();
            pageEquipmentEndpointFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pageEquipmentPort).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pageEquipmentPeriod).BeginInit();
            monitorPanel.SuspendLayout();
            pointFields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)_length).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_offset).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_tagPeriod).BeginInit();
            ((System.ComponentModel.ISupportInitialize)_grid).BeginInit();
            SuspendLayout();
            //
            // headerPanel
            //
            headerPanel.Controls.Add(signalMark);
            headerPanel.Controls.Add(titleLabel);
            headerPanel.Controls.Add(_global);
            headerPanel.Controls.Add(_import);
            headerPanel.Controls.Add(_export);
            headerPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1320, 54);
            headerPanel.TabIndex = 0;
            headerPanel.BackColor = Color.FromArgb(20, 39, 65);
            //
            // signalMark
            //
            signalMark.Location = new Point(10, 0);
            signalMark.Name = "signalMark";
            signalMark.Size = new Size(52, 54);
            signalMark.TabIndex = 0;
            signalMark.Paint += SignalMark_Paint;
            //
            // titleLabel
            //
            titleLabel.Location = new Point(62, 0);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(205, 54);
            titleLabel.TabIndex = 1;
            titleLabel.AutoEllipsis = true;
            titleLabel.ForeColor = Color.White;
            titleLabel.Text = "IPC   PLC 监控台";
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            titleLabel.UseMnemonic = false;
            titleLabel.Font = new Font("Microsoft YaHei UI", 14F, FontStyle.Bold);
            //
            // _global
            //
            _global.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _global.Location = new Point(275, 0);
            _global.Name = "_global";
            _global.Size = new Size(841, 54);
            _global.TabIndex = 2;
            _global.AutoEllipsis = true;
            _global.ForeColor = Color.FromArgb(202, 220, 248);
            _global.Text = "0 个监控中      /      0 个已连接";
            _global.TextAlign = ContentAlignment.MiddleRight;
            _global.UseMnemonic = false;
            //
            // _import
            //
            _import.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _import.Location = new Point(1132, 10);
            _import.Name = "_import";
            _import.Size = new Size(80, 34);
            _import.TabIndex = 3;
            _import.BackColor = Color.FromArgb(36, 60, 91);
            _import.Cursor = Cursors.Hand;
            _import.FlatAppearance.BorderColor = Color.FromArgb(93, 119, 154);
            _import.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 83, 121);
            _import.FlatStyle = FlatStyle.Flat;
            _import.ForeColor = Color.White;
            _import.Text = "导入";
            _import.UseVisualStyleBackColor = false;
            _tips.SetToolTip(_import, "断开当前协议后导入点表或恢复设备配置");
            _import.Click += Import_Click;
            //
            // _export
            //
            _export.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _export.Location = new Point(1220, 10);
            _export.Name = "_export";
            _export.Size = new Size(80, 34);
            _export.TabIndex = 4;
            _export.BackColor = Color.FromArgb(36, 60, 91);
            _export.Cursor = Cursors.Hand;
            _export.FlatAppearance.BorderColor = Color.FromArgb(93, 119, 154);
            _export.FlatAppearance.MouseOverBackColor = Color.FromArgb(53, 83, 121);
            _export.FlatStyle = FlatStyle.Flat;
            _export.ForeColor = Color.White;
            _export.Text = "导出";
            _export.UseVisualStyleBackColor = false;
            _tips.SetToolTip(_export, "导出当前协议的全部点位或设备配置");
            _export.Click += Export_Click;
            //
            // deviceTabs
            //
            deviceTabs.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            deviceTabs.Controls.Add(tabVirtual);
            deviceTabs.Controls.Add(tabSiemens);
            deviceTabs.Controls.Add(tabMitsubishi);
            deviceTabs.Controls.Add(tabModbus);
            deviceTabs.Controls.Add(tabOmron);
            deviceTabs.Controls.Add(tabRockwell);
            deviceTabs.Controls.Add(tabBeckhoff);
            deviceTabs.Controls.Add(tabLocalPlc);
            deviceTabs.Controls.Add(tabOtherPlc);
            deviceTabs.Controls.Add(tabRobot);
            deviceTabs.Controls.Add(tabIndustrial);
            deviceTabs.Controls.Add(tabMeter);
            deviceTabs.Controls.Add(tabEquipment);
            deviceTabs.Location = new Point(10, 61);
            deviceTabs.Multiline = true;
            deviceTabs.Name = "deviceTabs";
            deviceTabs.Padding = new Point(8, 5);
            deviceTabs.SelectedIndex = 0;
            deviceTabs.Size = new Size(1300, 175);
            deviceTabs.SizeMode = TabSizeMode.FillToRight;
            deviceTabs.TabIndex = 1;
            deviceTabs.SelectedIndexChanged += DeviceTabs_SelectedIndexChanged;
            //
            // tabVirtual
            //
            tabVirtual.Controls.Add(pageVirtualConnectionTitle);
            tabVirtual.Controls.Add(pageVirtualCapability);
            tabVirtual.Controls.Add(pageVirtualSimulate);
            tabVirtual.Controls.Add(pageVirtualStatus);
            tabVirtual.Controls.Add(pageVirtualEndpointFields);
            tabVirtual.Controls.Add(pageVirtualPortLabel);
            tabVirtual.Controls.Add(pageVirtualPort);
            tabVirtual.Controls.Add(pageVirtualPeriodLabel);
            tabVirtual.Controls.Add(pageVirtualPeriod);
            tabVirtual.Controls.Add(pageVirtualSettings);
            tabVirtual.Controls.Add(pageVirtualTest);
            tabVirtual.Controls.Add(pageVirtualConnect);
            tabVirtual.Location = new Point(4, 34);
            tabVirtual.Name = "tabVirtual";
            tabVirtual.Size = new Size(1292, 137);
            tabVirtual.TabIndex = 0;
            tabVirtual.Text = "虚拟 PLC";
            tabVirtual.BackColor = Color.White;
            //
            // pageVirtualConnectionTitle
            //
            pageVirtualConnectionTitle.Location = new Point(15, 9);
            pageVirtualConnectionTitle.Name = "pageVirtualConnectionTitle";
            pageVirtualConnectionTitle.Size = new Size(96, 30);
            pageVirtualConnectionTitle.TabIndex = 0;
            pageVirtualConnectionTitle.AutoEllipsis = true;
            pageVirtualConnectionTitle.ForeColor = Color.FromArgb(25, 43, 67);
            pageVirtualConnectionTitle.Text = "设备连接";
            pageVirtualConnectionTitle.TextAlign = ContentAlignment.MiddleLeft;
            pageVirtualConnectionTitle.UseMnemonic = false;
            pageVirtualConnectionTitle.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            //
            // pageVirtualCapability
            //
            pageVirtualCapability.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageVirtualCapability.Location = new Point(111, 9);
            pageVirtualCapability.Name = "pageVirtualCapability";
            pageVirtualCapability.Size = new Size(768, 30);
            pageVirtualCapability.TabIndex = 1;
            pageVirtualCapability.AutoEllipsis = true;
            pageVirtualCapability.ForeColor = Color.FromArgb(83, 105, 132);
            pageVirtualCapability.Text = "采集模式  ·  通信超时";
            pageVirtualCapability.TextAlign = ContentAlignment.MiddleLeft;
            pageVirtualCapability.UseMnemonic = false;
            //
            // pageVirtualSimulate
            //
            pageVirtualSimulate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageVirtualSimulate.Location = new Point(966, 10);
            pageVirtualSimulate.Name = "pageVirtualSimulate";
            pageVirtualSimulate.Size = new Size(150, 28);
            pageVirtualSimulate.TabIndex = 2;
            pageVirtualSimulate.ForeColor = Color.FromArgb(83, 105, 132);
            pageVirtualSimulate.Text = "模拟数据变化";
            pageVirtualSimulate.UseVisualStyleBackColor = true;
            _tips.SetToolTip(pageVirtualSimulate, "仅在虚拟 PLC 内更新 D0、D10 和 M0，每 500 ms 一次。");
            pageVirtualSimulate.CheckedChanged += Simulate_CheckedChanged;
            //
            // pageVirtualStatus
            //
            pageVirtualStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageVirtualStatus.Location = new Point(1122, 9);
            pageVirtualStatus.Name = "pageVirtualStatus";
            pageVirtualStatus.Size = new Size(153, 30);
            pageVirtualStatus.TabIndex = 3;
            pageVirtualStatus.AutoEllipsis = true;
            pageVirtualStatus.ForeColor = Color.FromArgb(83, 105, 132);
            pageVirtualStatus.Text = "●  未连接";
            pageVirtualStatus.TextAlign = ContentAlignment.MiddleRight;
            pageVirtualStatus.UseMnemonic = false;
            pageVirtualStatus.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            //
            // pageVirtualEndpointFields
            //
            pageVirtualEndpointFields.ColumnCount = 2;
            pageVirtualEndpointFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            pageVirtualEndpointFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            pageVirtualEndpointFields.RowCount = 2;
            pageVirtualEndpointFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            pageVirtualEndpointFields.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pageVirtualEndpointFields.Controls.Add(pageVirtualDriverLabel, 0, 0);
            pageVirtualEndpointFields.Controls.Add(pageVirtualHostLabel, 1, 0);
            pageVirtualEndpointFields.Controls.Add(pageVirtualDriver, 0, 1);
            pageVirtualEndpointFields.Controls.Add(pageVirtualHost, 1, 1);
            pageVirtualEndpointFields.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageVirtualEndpointFields.Location = new Point(17, 45);
            pageVirtualEndpointFields.Name = "pageVirtualEndpointFields";
            pageVirtualEndpointFields.Size = new Size(755, 57);
            pageVirtualEndpointFields.TabIndex = 4;
            //
            // pageVirtualDriverLabel
            //
            pageVirtualDriverLabel.Location = new Point(0, 0);
            pageVirtualDriverLabel.Name = "pageVirtualDriverLabel";
            pageVirtualDriverLabel.Size = new Size(407, 24);
            pageVirtualDriverLabel.TabIndex = 0;
            pageVirtualDriverLabel.AutoEllipsis = true;
            pageVirtualDriverLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageVirtualDriverLabel.Text = "设备协议";
            pageVirtualDriverLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageVirtualDriverLabel.UseMnemonic = false;
            pageVirtualDriverLabel.Dock = DockStyle.Fill;
            pageVirtualDriverLabel.Margin = new Padding(0);
            //
            // pageVirtualHostLabel
            //
            pageVirtualHostLabel.Location = new Point(415, 0);
            pageVirtualHostLabel.Name = "pageVirtualHostLabel";
            pageVirtualHostLabel.Size = new Size(340, 24);
            pageVirtualHostLabel.TabIndex = 1;
            pageVirtualHostLabel.AutoEllipsis = true;
            pageVirtualHostLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageVirtualHostLabel.Text = "主机 / 地址";
            pageVirtualHostLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageVirtualHostLabel.UseMnemonic = false;
            pageVirtualHostLabel.Dock = DockStyle.Fill;
            pageVirtualHostLabel.Margin = new Padding(0);
            //
            // pageVirtualDriver
            //
            pageVirtualDriver.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageVirtualDriver.Location = new Point(0, 25);
            pageVirtualDriver.Name = "pageVirtualDriver";
            pageVirtualDriver.Size = new Size(405, 27);
            pageVirtualDriver.TabIndex = 2;
            pageVirtualDriver.DropDownStyle = ComboBoxStyle.DropDownList;
            pageVirtualDriver.FormattingEnabled = true;
            pageVirtualDriver.MaxDropDownItems = 14;
            pageVirtualDriver.ForeColor = Color.FromArgb(25, 43, 67);
            pageVirtualDriver.Margin = new Padding(0, 1, 10, 0);
            pageVirtualDriver.SelectedIndexChanged += pageVirtualDriver_SelectedIndexChanged;
            //
            // pageVirtualHost
            //
            pageVirtualHost.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageVirtualHost.Location = new Point(415, 25);
            pageVirtualHost.Name = "pageVirtualHost";
            pageVirtualHost.Size = new Size(340, 25);
            pageVirtualHost.TabIndex = 3;
            pageVirtualHost.ForeColor = Color.FromArgb(25, 43, 67);
            pageVirtualHost.Margin = new Padding(0, 1, 0, 0);
            //
            // pageVirtualPortLabel
            //
            pageVirtualPortLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageVirtualPortLabel.Location = new Point(782, 45);
            pageVirtualPortLabel.Name = "pageVirtualPortLabel";
            pageVirtualPortLabel.Size = new Size(86, 24);
            pageVirtualPortLabel.TabIndex = 5;
            pageVirtualPortLabel.AutoEllipsis = true;
            pageVirtualPortLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageVirtualPortLabel.Text = "端口";
            pageVirtualPortLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageVirtualPortLabel.UseMnemonic = false;
            //
            // pageVirtualPort
            //
            pageVirtualPort.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageVirtualPort.Location = new Point(782, 70);
            pageVirtualPort.Name = "pageVirtualPort";
            pageVirtualPort.Size = new Size(86, 25);
            pageVirtualPort.TabIndex = 6;
            pageVirtualPort.ForeColor = Color.FromArgb(25, 43, 67);
            pageVirtualPort.Increment = 1M;
            pageVirtualPort.Maximum = 3000000M;
            pageVirtualPort.Minimum = 0M;
            pageVirtualPort.Value = 0M;
            //
            // pageVirtualPeriodLabel
            //
            pageVirtualPeriodLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageVirtualPeriodLabel.Location = new Point(878, 45);
            pageVirtualPeriodLabel.Name = "pageVirtualPeriodLabel";
            pageVirtualPeriodLabel.Size = new Size(101, 24);
            pageVirtualPeriodLabel.TabIndex = 7;
            pageVirtualPeriodLabel.AutoEllipsis = true;
            pageVirtualPeriodLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageVirtualPeriodLabel.Text = "设备周期 ms";
            pageVirtualPeriodLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageVirtualPeriodLabel.UseMnemonic = false;
            //
            // pageVirtualPeriod
            //
            pageVirtualPeriod.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageVirtualPeriod.Location = new Point(878, 70);
            pageVirtualPeriod.Name = "pageVirtualPeriod";
            pageVirtualPeriod.Size = new Size(101, 25);
            pageVirtualPeriod.TabIndex = 8;
            pageVirtualPeriod.ForeColor = Color.FromArgb(25, 43, 67);
            pageVirtualPeriod.Increment = 100M;
            pageVirtualPeriod.Maximum = 86400000M;
            pageVirtualPeriod.Minimum = 100M;
            pageVirtualPeriod.Value = 1000M;
            pageVirtualPeriod.ValueChanged += pageVirtualPeriod_ValueChanged;
            //
            // pageVirtualSettings
            //
            pageVirtualSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageVirtualSettings.Location = new Point(989, 65);
            pageVirtualSettings.Name = "pageVirtualSettings";
            pageVirtualSettings.Size = new Size(86, 36);
            pageVirtualSettings.TabIndex = 9;
            pageVirtualSettings.BackColor = Color.White;
            pageVirtualSettings.Cursor = Cursors.Hand;
            pageVirtualSettings.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            pageVirtualSettings.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            pageVirtualSettings.FlatStyle = FlatStyle.Flat;
            pageVirtualSettings.ForeColor = Color.FromArgb(25, 43, 67);
            pageVirtualSettings.Text = "协议参数";
            pageVirtualSettings.UseVisualStyleBackColor = false;
            pageVirtualSettings.Click += pageVirtualSettings_Click;
            //
            // pageVirtualTest
            //
            pageVirtualTest.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageVirtualTest.Location = new Point(1085, 65);
            pageVirtualTest.Name = "pageVirtualTest";
            pageVirtualTest.Size = new Size(86, 36);
            pageVirtualTest.TabIndex = 10;
            pageVirtualTest.BackColor = Color.White;
            pageVirtualTest.Cursor = Cursors.Hand;
            pageVirtualTest.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            pageVirtualTest.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            pageVirtualTest.FlatStyle = FlatStyle.Flat;
            pageVirtualTest.ForeColor = Color.FromArgb(25, 43, 67);
            pageVirtualTest.Text = "测试连接";
            pageVirtualTest.UseVisualStyleBackColor = false;
            _tips.SetToolTip(pageVirtualTest, "使用当前驱动打开并释放测试连接，不读取点位。");
            pageVirtualTest.Click += pageVirtualTest_Click;
            //
            // pageVirtualConnect
            //
            pageVirtualConnect.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageVirtualConnect.Location = new Point(1181, 65);
            pageVirtualConnect.Name = "pageVirtualConnect";
            pageVirtualConnect.Size = new Size(94, 36);
            pageVirtualConnect.TabIndex = 11;
            pageVirtualConnect.BackColor = Color.FromArgb(37, 99, 235);
            pageVirtualConnect.Cursor = Cursors.Hand;
            pageVirtualConnect.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            pageVirtualConnect.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            pageVirtualConnect.FlatStyle = FlatStyle.Flat;
            pageVirtualConnect.ForeColor = Color.White;
            pageVirtualConnect.Text = "连接监控";
            pageVirtualConnect.UseVisualStyleBackColor = false;
            _tips.SetToolTip(pageVirtualConnect, "启动持续监控，离线后自动重连。");
            pageVirtualConnect.Click += pageVirtualConnect_Click;
            //
            // tabSiemens
            //
            tabSiemens.Controls.Add(pageSiemensConnectionTitle);
            tabSiemens.Controls.Add(pageSiemensCapability);
            tabSiemens.Controls.Add(pageSiemensStatus);
            tabSiemens.Controls.Add(pageSiemensEndpointFields);
            tabSiemens.Controls.Add(pageSiemensPortLabel);
            tabSiemens.Controls.Add(pageSiemensPort);
            tabSiemens.Controls.Add(pageSiemensPeriodLabel);
            tabSiemens.Controls.Add(pageSiemensPeriod);
            tabSiemens.Controls.Add(pageSiemensSettings);
            tabSiemens.Controls.Add(pageSiemensTest);
            tabSiemens.Controls.Add(pageSiemensConnect);
            tabSiemens.Location = new Point(4, 34);
            tabSiemens.Name = "tabSiemens";
            tabSiemens.Size = new Size(1292, 137);
            tabSiemens.TabIndex = 1;
            tabSiemens.Text = "西门子";
            tabSiemens.BackColor = Color.White;
            //
            // pageSiemensConnectionTitle
            //
            pageSiemensConnectionTitle.Location = new Point(15, 9);
            pageSiemensConnectionTitle.Name = "pageSiemensConnectionTitle";
            pageSiemensConnectionTitle.Size = new Size(96, 30);
            pageSiemensConnectionTitle.TabIndex = 0;
            pageSiemensConnectionTitle.AutoEllipsis = true;
            pageSiemensConnectionTitle.ForeColor = Color.FromArgb(25, 43, 67);
            pageSiemensConnectionTitle.Text = "设备连接";
            pageSiemensConnectionTitle.TextAlign = ContentAlignment.MiddleLeft;
            pageSiemensConnectionTitle.UseMnemonic = false;
            pageSiemensConnectionTitle.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            //
            // pageSiemensCapability
            //
            pageSiemensCapability.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageSiemensCapability.Location = new Point(111, 9);
            pageSiemensCapability.Name = "pageSiemensCapability";
            pageSiemensCapability.Size = new Size(768, 30);
            pageSiemensCapability.TabIndex = 1;
            pageSiemensCapability.AutoEllipsis = true;
            pageSiemensCapability.ForeColor = Color.FromArgb(83, 105, 132);
            pageSiemensCapability.Text = "采集模式  ·  通信超时";
            pageSiemensCapability.TextAlign = ContentAlignment.MiddleLeft;
            pageSiemensCapability.UseMnemonic = false;
            //
            //
            //
            // pageSiemensStatus
            //
            pageSiemensStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageSiemensStatus.Location = new Point(1122, 9);
            pageSiemensStatus.Name = "pageSiemensStatus";
            pageSiemensStatus.Size = new Size(153, 30);
            pageSiemensStatus.TabIndex = 3;
            pageSiemensStatus.AutoEllipsis = true;
            pageSiemensStatus.ForeColor = Color.FromArgb(83, 105, 132);
            pageSiemensStatus.Text = "●  未连接";
            pageSiemensStatus.TextAlign = ContentAlignment.MiddleRight;
            pageSiemensStatus.UseMnemonic = false;
            pageSiemensStatus.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            //
            // pageSiemensEndpointFields
            //
            pageSiemensEndpointFields.ColumnCount = 2;
            pageSiemensEndpointFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            pageSiemensEndpointFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            pageSiemensEndpointFields.RowCount = 2;
            pageSiemensEndpointFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            pageSiemensEndpointFields.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pageSiemensEndpointFields.Controls.Add(pageSiemensDriverLabel, 0, 0);
            pageSiemensEndpointFields.Controls.Add(pageSiemensHostLabel, 1, 0);
            pageSiemensEndpointFields.Controls.Add(pageSiemensDriver, 0, 1);
            pageSiemensEndpointFields.Controls.Add(pageSiemensHost, 1, 1);
            pageSiemensEndpointFields.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageSiemensEndpointFields.Location = new Point(17, 45);
            pageSiemensEndpointFields.Name = "pageSiemensEndpointFields";
            pageSiemensEndpointFields.Size = new Size(755, 57);
            pageSiemensEndpointFields.TabIndex = 4;
            //
            // pageSiemensDriverLabel
            //
            pageSiemensDriverLabel.Location = new Point(0, 0);
            pageSiemensDriverLabel.Name = "pageSiemensDriverLabel";
            pageSiemensDriverLabel.Size = new Size(407, 24);
            pageSiemensDriverLabel.TabIndex = 0;
            pageSiemensDriverLabel.AutoEllipsis = true;
            pageSiemensDriverLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageSiemensDriverLabel.Text = "设备协议";
            pageSiemensDriverLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageSiemensDriverLabel.UseMnemonic = false;
            pageSiemensDriverLabel.Dock = DockStyle.Fill;
            pageSiemensDriverLabel.Margin = new Padding(0);
            //
            // pageSiemensHostLabel
            //
            pageSiemensHostLabel.Location = new Point(415, 0);
            pageSiemensHostLabel.Name = "pageSiemensHostLabel";
            pageSiemensHostLabel.Size = new Size(340, 24);
            pageSiemensHostLabel.TabIndex = 1;
            pageSiemensHostLabel.AutoEllipsis = true;
            pageSiemensHostLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageSiemensHostLabel.Text = "主机 / 地址";
            pageSiemensHostLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageSiemensHostLabel.UseMnemonic = false;
            pageSiemensHostLabel.Dock = DockStyle.Fill;
            pageSiemensHostLabel.Margin = new Padding(0);
            //
            // pageSiemensDriver
            //
            pageSiemensDriver.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageSiemensDriver.Location = new Point(0, 25);
            pageSiemensDriver.Name = "pageSiemensDriver";
            pageSiemensDriver.Size = new Size(405, 27);
            pageSiemensDriver.TabIndex = 2;
            pageSiemensDriver.DropDownStyle = ComboBoxStyle.DropDownList;
            pageSiemensDriver.FormattingEnabled = true;
            pageSiemensDriver.MaxDropDownItems = 14;
            pageSiemensDriver.ForeColor = Color.FromArgb(25, 43, 67);
            pageSiemensDriver.Margin = new Padding(0, 1, 10, 0);
            pageSiemensDriver.SelectedIndexChanged += pageSiemensDriver_SelectedIndexChanged;
            //
            // pageSiemensHost
            //
            pageSiemensHost.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageSiemensHost.Location = new Point(415, 25);
            pageSiemensHost.Name = "pageSiemensHost";
            pageSiemensHost.Size = new Size(340, 25);
            pageSiemensHost.TabIndex = 3;
            pageSiemensHost.ForeColor = Color.FromArgb(25, 43, 67);
            pageSiemensHost.Margin = new Padding(0, 1, 0, 0);
            //
            // pageSiemensPortLabel
            //
            pageSiemensPortLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageSiemensPortLabel.Location = new Point(782, 45);
            pageSiemensPortLabel.Name = "pageSiemensPortLabel";
            pageSiemensPortLabel.Size = new Size(86, 24);
            pageSiemensPortLabel.TabIndex = 5;
            pageSiemensPortLabel.AutoEllipsis = true;
            pageSiemensPortLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageSiemensPortLabel.Text = "端口";
            pageSiemensPortLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageSiemensPortLabel.UseMnemonic = false;
            //
            // pageSiemensPort
            //
            pageSiemensPort.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageSiemensPort.Location = new Point(782, 70);
            pageSiemensPort.Name = "pageSiemensPort";
            pageSiemensPort.Size = new Size(86, 25);
            pageSiemensPort.TabIndex = 6;
            pageSiemensPort.ForeColor = Color.FromArgb(25, 43, 67);
            pageSiemensPort.Increment = 1M;
            pageSiemensPort.Maximum = 3000000M;
            pageSiemensPort.Minimum = 0M;
            pageSiemensPort.Value = 0M;
            //
            // pageSiemensPeriodLabel
            //
            pageSiemensPeriodLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageSiemensPeriodLabel.Location = new Point(878, 45);
            pageSiemensPeriodLabel.Name = "pageSiemensPeriodLabel";
            pageSiemensPeriodLabel.Size = new Size(101, 24);
            pageSiemensPeriodLabel.TabIndex = 7;
            pageSiemensPeriodLabel.AutoEllipsis = true;
            pageSiemensPeriodLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageSiemensPeriodLabel.Text = "设备周期 ms";
            pageSiemensPeriodLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageSiemensPeriodLabel.UseMnemonic = false;
            //
            // pageSiemensPeriod
            //
            pageSiemensPeriod.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageSiemensPeriod.Location = new Point(878, 70);
            pageSiemensPeriod.Name = "pageSiemensPeriod";
            pageSiemensPeriod.Size = new Size(101, 25);
            pageSiemensPeriod.TabIndex = 8;
            pageSiemensPeriod.ForeColor = Color.FromArgb(25, 43, 67);
            pageSiemensPeriod.Increment = 100M;
            pageSiemensPeriod.Maximum = 86400000M;
            pageSiemensPeriod.Minimum = 100M;
            pageSiemensPeriod.Value = 1000M;
            pageSiemensPeriod.ValueChanged += pageSiemensPeriod_ValueChanged;
            //
            // pageSiemensSettings
            //
            pageSiemensSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageSiemensSettings.Location = new Point(989, 65);
            pageSiemensSettings.Name = "pageSiemensSettings";
            pageSiemensSettings.Size = new Size(86, 36);
            pageSiemensSettings.TabIndex = 9;
            pageSiemensSettings.BackColor = Color.White;
            pageSiemensSettings.Cursor = Cursors.Hand;
            pageSiemensSettings.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            pageSiemensSettings.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            pageSiemensSettings.FlatStyle = FlatStyle.Flat;
            pageSiemensSettings.ForeColor = Color.FromArgb(25, 43, 67);
            pageSiemensSettings.Text = "协议参数";
            pageSiemensSettings.UseVisualStyleBackColor = false;
            pageSiemensSettings.Click += pageSiemensSettings_Click;
            //
            // pageSiemensTest
            //
            pageSiemensTest.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageSiemensTest.Location = new Point(1085, 65);
            pageSiemensTest.Name = "pageSiemensTest";
            pageSiemensTest.Size = new Size(86, 36);
            pageSiemensTest.TabIndex = 10;
            pageSiemensTest.BackColor = Color.White;
            pageSiemensTest.Cursor = Cursors.Hand;
            pageSiemensTest.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            pageSiemensTest.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            pageSiemensTest.FlatStyle = FlatStyle.Flat;
            pageSiemensTest.ForeColor = Color.FromArgb(25, 43, 67);
            pageSiemensTest.Text = "测试连接";
            pageSiemensTest.UseVisualStyleBackColor = false;
            _tips.SetToolTip(pageSiemensTest, "使用当前驱动打开并释放测试连接，不读取点位。");
            pageSiemensTest.Click += pageSiemensTest_Click;
            //
            // pageSiemensConnect
            //
            pageSiemensConnect.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageSiemensConnect.Location = new Point(1181, 65);
            pageSiemensConnect.Name = "pageSiemensConnect";
            pageSiemensConnect.Size = new Size(94, 36);
            pageSiemensConnect.TabIndex = 11;
            pageSiemensConnect.BackColor = Color.FromArgb(37, 99, 235);
            pageSiemensConnect.Cursor = Cursors.Hand;
            pageSiemensConnect.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            pageSiemensConnect.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            pageSiemensConnect.FlatStyle = FlatStyle.Flat;
            pageSiemensConnect.ForeColor = Color.White;
            pageSiemensConnect.Text = "连接监控";
            pageSiemensConnect.UseVisualStyleBackColor = false;
            _tips.SetToolTip(pageSiemensConnect, "启动持续监控，离线后自动重连。");
            pageSiemensConnect.Click += pageSiemensConnect_Click;
            //
            // tabMitsubishi
            //
            tabMitsubishi.Controls.Add(pageMitsubishiConnectionTitle);
            tabMitsubishi.Controls.Add(pageMitsubishiCapability);
            tabMitsubishi.Controls.Add(pageMitsubishiStatus);
            tabMitsubishi.Controls.Add(pageMitsubishiEndpointFields);
            tabMitsubishi.Controls.Add(pageMitsubishiPortLabel);
            tabMitsubishi.Controls.Add(pageMitsubishiPort);
            tabMitsubishi.Controls.Add(pageMitsubishiPeriodLabel);
            tabMitsubishi.Controls.Add(pageMitsubishiPeriod);
            tabMitsubishi.Controls.Add(pageMitsubishiSettings);
            tabMitsubishi.Controls.Add(pageMitsubishiTest);
            tabMitsubishi.Controls.Add(pageMitsubishiConnect);
            tabMitsubishi.Location = new Point(4, 34);
            tabMitsubishi.Name = "tabMitsubishi";
            tabMitsubishi.Size = new Size(1292, 137);
            tabMitsubishi.TabIndex = 2;
            tabMitsubishi.Text = "三菱";
            tabMitsubishi.BackColor = Color.White;
            //
            // pageMitsubishiConnectionTitle
            //
            pageMitsubishiConnectionTitle.Location = new Point(15, 9);
            pageMitsubishiConnectionTitle.Name = "pageMitsubishiConnectionTitle";
            pageMitsubishiConnectionTitle.Size = new Size(96, 30);
            pageMitsubishiConnectionTitle.TabIndex = 0;
            pageMitsubishiConnectionTitle.AutoEllipsis = true;
            pageMitsubishiConnectionTitle.ForeColor = Color.FromArgb(25, 43, 67);
            pageMitsubishiConnectionTitle.Text = "设备连接";
            pageMitsubishiConnectionTitle.TextAlign = ContentAlignment.MiddleLeft;
            pageMitsubishiConnectionTitle.UseMnemonic = false;
            pageMitsubishiConnectionTitle.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            //
            // pageMitsubishiCapability
            //
            pageMitsubishiCapability.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageMitsubishiCapability.Location = new Point(111, 9);
            pageMitsubishiCapability.Name = "pageMitsubishiCapability";
            pageMitsubishiCapability.Size = new Size(768, 30);
            pageMitsubishiCapability.TabIndex = 1;
            pageMitsubishiCapability.AutoEllipsis = true;
            pageMitsubishiCapability.ForeColor = Color.FromArgb(83, 105, 132);
            pageMitsubishiCapability.Text = "采集模式  ·  通信超时";
            pageMitsubishiCapability.TextAlign = ContentAlignment.MiddleLeft;
            pageMitsubishiCapability.UseMnemonic = false;
            //
            //
            //
            // pageMitsubishiStatus
            //
            pageMitsubishiStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageMitsubishiStatus.Location = new Point(1122, 9);
            pageMitsubishiStatus.Name = "pageMitsubishiStatus";
            pageMitsubishiStatus.Size = new Size(153, 30);
            pageMitsubishiStatus.TabIndex = 3;
            pageMitsubishiStatus.AutoEllipsis = true;
            pageMitsubishiStatus.ForeColor = Color.FromArgb(83, 105, 132);
            pageMitsubishiStatus.Text = "●  未连接";
            pageMitsubishiStatus.TextAlign = ContentAlignment.MiddleRight;
            pageMitsubishiStatus.UseMnemonic = false;
            pageMitsubishiStatus.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            //
            // pageMitsubishiEndpointFields
            //
            pageMitsubishiEndpointFields.ColumnCount = 2;
            pageMitsubishiEndpointFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            pageMitsubishiEndpointFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            pageMitsubishiEndpointFields.RowCount = 2;
            pageMitsubishiEndpointFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            pageMitsubishiEndpointFields.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pageMitsubishiEndpointFields.Controls.Add(pageMitsubishiDriverLabel, 0, 0);
            pageMitsubishiEndpointFields.Controls.Add(pageMitsubishiHostLabel, 1, 0);
            pageMitsubishiEndpointFields.Controls.Add(pageMitsubishiDriver, 0, 1);
            pageMitsubishiEndpointFields.Controls.Add(pageMitsubishiHost, 1, 1);
            pageMitsubishiEndpointFields.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageMitsubishiEndpointFields.Location = new Point(17, 45);
            pageMitsubishiEndpointFields.Name = "pageMitsubishiEndpointFields";
            pageMitsubishiEndpointFields.Size = new Size(755, 57);
            pageMitsubishiEndpointFields.TabIndex = 4;
            //
            // pageMitsubishiDriverLabel
            //
            pageMitsubishiDriverLabel.Location = new Point(0, 0);
            pageMitsubishiDriverLabel.Name = "pageMitsubishiDriverLabel";
            pageMitsubishiDriverLabel.Size = new Size(407, 24);
            pageMitsubishiDriverLabel.TabIndex = 0;
            pageMitsubishiDriverLabel.AutoEllipsis = true;
            pageMitsubishiDriverLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageMitsubishiDriverLabel.Text = "设备协议";
            pageMitsubishiDriverLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageMitsubishiDriverLabel.UseMnemonic = false;
            pageMitsubishiDriverLabel.Dock = DockStyle.Fill;
            pageMitsubishiDriverLabel.Margin = new Padding(0);
            //
            // pageMitsubishiHostLabel
            //
            pageMitsubishiHostLabel.Location = new Point(415, 0);
            pageMitsubishiHostLabel.Name = "pageMitsubishiHostLabel";
            pageMitsubishiHostLabel.Size = new Size(340, 24);
            pageMitsubishiHostLabel.TabIndex = 1;
            pageMitsubishiHostLabel.AutoEllipsis = true;
            pageMitsubishiHostLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageMitsubishiHostLabel.Text = "主机 / 地址";
            pageMitsubishiHostLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageMitsubishiHostLabel.UseMnemonic = false;
            pageMitsubishiHostLabel.Dock = DockStyle.Fill;
            pageMitsubishiHostLabel.Margin = new Padding(0);
            //
            // pageMitsubishiDriver
            //
            pageMitsubishiDriver.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageMitsubishiDriver.Location = new Point(0, 25);
            pageMitsubishiDriver.Name = "pageMitsubishiDriver";
            pageMitsubishiDriver.Size = new Size(405, 27);
            pageMitsubishiDriver.TabIndex = 2;
            pageMitsubishiDriver.DropDownStyle = ComboBoxStyle.DropDownList;
            pageMitsubishiDriver.FormattingEnabled = true;
            pageMitsubishiDriver.MaxDropDownItems = 14;
            pageMitsubishiDriver.ForeColor = Color.FromArgb(25, 43, 67);
            pageMitsubishiDriver.Margin = new Padding(0, 1, 10, 0);
            pageMitsubishiDriver.SelectedIndexChanged += pageMitsubishiDriver_SelectedIndexChanged;
            //
            // pageMitsubishiHost
            //
            pageMitsubishiHost.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageMitsubishiHost.Location = new Point(415, 25);
            pageMitsubishiHost.Name = "pageMitsubishiHost";
            pageMitsubishiHost.Size = new Size(340, 25);
            pageMitsubishiHost.TabIndex = 3;
            pageMitsubishiHost.ForeColor = Color.FromArgb(25, 43, 67);
            pageMitsubishiHost.Margin = new Padding(0, 1, 0, 0);
            //
            // pageMitsubishiPortLabel
            //
            pageMitsubishiPortLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageMitsubishiPortLabel.Location = new Point(782, 45);
            pageMitsubishiPortLabel.Name = "pageMitsubishiPortLabel";
            pageMitsubishiPortLabel.Size = new Size(86, 24);
            pageMitsubishiPortLabel.TabIndex = 5;
            pageMitsubishiPortLabel.AutoEllipsis = true;
            pageMitsubishiPortLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageMitsubishiPortLabel.Text = "端口";
            pageMitsubishiPortLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageMitsubishiPortLabel.UseMnemonic = false;
            //
            // pageMitsubishiPort
            //
            pageMitsubishiPort.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageMitsubishiPort.Location = new Point(782, 70);
            pageMitsubishiPort.Name = "pageMitsubishiPort";
            pageMitsubishiPort.Size = new Size(86, 25);
            pageMitsubishiPort.TabIndex = 6;
            pageMitsubishiPort.ForeColor = Color.FromArgb(25, 43, 67);
            pageMitsubishiPort.Increment = 1M;
            pageMitsubishiPort.Maximum = 3000000M;
            pageMitsubishiPort.Minimum = 0M;
            pageMitsubishiPort.Value = 0M;
            //
            // pageMitsubishiPeriodLabel
            //
            pageMitsubishiPeriodLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageMitsubishiPeriodLabel.Location = new Point(878, 45);
            pageMitsubishiPeriodLabel.Name = "pageMitsubishiPeriodLabel";
            pageMitsubishiPeriodLabel.Size = new Size(101, 24);
            pageMitsubishiPeriodLabel.TabIndex = 7;
            pageMitsubishiPeriodLabel.AutoEllipsis = true;
            pageMitsubishiPeriodLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageMitsubishiPeriodLabel.Text = "设备周期 ms";
            pageMitsubishiPeriodLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageMitsubishiPeriodLabel.UseMnemonic = false;
            //
            // pageMitsubishiPeriod
            //
            pageMitsubishiPeriod.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageMitsubishiPeriod.Location = new Point(878, 70);
            pageMitsubishiPeriod.Name = "pageMitsubishiPeriod";
            pageMitsubishiPeriod.Size = new Size(101, 25);
            pageMitsubishiPeriod.TabIndex = 8;
            pageMitsubishiPeriod.ForeColor = Color.FromArgb(25, 43, 67);
            pageMitsubishiPeriod.Increment = 100M;
            pageMitsubishiPeriod.Maximum = 86400000M;
            pageMitsubishiPeriod.Minimum = 100M;
            pageMitsubishiPeriod.Value = 1000M;
            pageMitsubishiPeriod.ValueChanged += pageMitsubishiPeriod_ValueChanged;
            //
            // pageMitsubishiSettings
            //
            pageMitsubishiSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageMitsubishiSettings.Location = new Point(989, 65);
            pageMitsubishiSettings.Name = "pageMitsubishiSettings";
            pageMitsubishiSettings.Size = new Size(86, 36);
            pageMitsubishiSettings.TabIndex = 9;
            pageMitsubishiSettings.BackColor = Color.White;
            pageMitsubishiSettings.Cursor = Cursors.Hand;
            pageMitsubishiSettings.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            pageMitsubishiSettings.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            pageMitsubishiSettings.FlatStyle = FlatStyle.Flat;
            pageMitsubishiSettings.ForeColor = Color.FromArgb(25, 43, 67);
            pageMitsubishiSettings.Text = "协议参数";
            pageMitsubishiSettings.UseVisualStyleBackColor = false;
            pageMitsubishiSettings.Click += pageMitsubishiSettings_Click;
            //
            // pageMitsubishiTest
            //
            pageMitsubishiTest.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageMitsubishiTest.Location = new Point(1085, 65);
            pageMitsubishiTest.Name = "pageMitsubishiTest";
            pageMitsubishiTest.Size = new Size(86, 36);
            pageMitsubishiTest.TabIndex = 10;
            pageMitsubishiTest.BackColor = Color.White;
            pageMitsubishiTest.Cursor = Cursors.Hand;
            pageMitsubishiTest.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            pageMitsubishiTest.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            pageMitsubishiTest.FlatStyle = FlatStyle.Flat;
            pageMitsubishiTest.ForeColor = Color.FromArgb(25, 43, 67);
            pageMitsubishiTest.Text = "测试连接";
            pageMitsubishiTest.UseVisualStyleBackColor = false;
            _tips.SetToolTip(pageMitsubishiTest, "使用当前驱动打开并释放测试连接，不读取点位。");
            pageMitsubishiTest.Click += pageMitsubishiTest_Click;
            //
            // pageMitsubishiConnect
            //
            pageMitsubishiConnect.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageMitsubishiConnect.Location = new Point(1181, 65);
            pageMitsubishiConnect.Name = "pageMitsubishiConnect";
            pageMitsubishiConnect.Size = new Size(94, 36);
            pageMitsubishiConnect.TabIndex = 11;
            pageMitsubishiConnect.BackColor = Color.FromArgb(37, 99, 235);
            pageMitsubishiConnect.Cursor = Cursors.Hand;
            pageMitsubishiConnect.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            pageMitsubishiConnect.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            pageMitsubishiConnect.FlatStyle = FlatStyle.Flat;
            pageMitsubishiConnect.ForeColor = Color.White;
            pageMitsubishiConnect.Text = "连接监控";
            pageMitsubishiConnect.UseVisualStyleBackColor = false;
            _tips.SetToolTip(pageMitsubishiConnect, "启动持续监控，离线后自动重连。");
            pageMitsubishiConnect.Click += pageMitsubishiConnect_Click;
            //
            // tabModbus
            //
            tabModbus.Controls.Add(pageModbusConnectionTitle);
            tabModbus.Controls.Add(pageModbusCapability);
            tabModbus.Controls.Add(pageModbusStatus);
            tabModbus.Controls.Add(pageModbusEndpointFields);
            tabModbus.Controls.Add(pageModbusPortLabel);
            tabModbus.Controls.Add(pageModbusPort);
            tabModbus.Controls.Add(pageModbusPeriodLabel);
            tabModbus.Controls.Add(pageModbusPeriod);
            tabModbus.Controls.Add(pageModbusSettings);
            tabModbus.Controls.Add(pageModbusTest);
            tabModbus.Controls.Add(pageModbusConnect);
            tabModbus.Location = new Point(4, 34);
            tabModbus.Name = "tabModbus";
            tabModbus.Size = new Size(1292, 137);
            tabModbus.TabIndex = 3;
            tabModbus.Text = "Modbus";
            tabModbus.BackColor = Color.White;
            //
            // pageModbusConnectionTitle
            //
            pageModbusConnectionTitle.Location = new Point(15, 9);
            pageModbusConnectionTitle.Name = "pageModbusConnectionTitle";
            pageModbusConnectionTitle.Size = new Size(96, 30);
            pageModbusConnectionTitle.TabIndex = 0;
            pageModbusConnectionTitle.AutoEllipsis = true;
            pageModbusConnectionTitle.ForeColor = Color.FromArgb(25, 43, 67);
            pageModbusConnectionTitle.Text = "设备连接";
            pageModbusConnectionTitle.TextAlign = ContentAlignment.MiddleLeft;
            pageModbusConnectionTitle.UseMnemonic = false;
            pageModbusConnectionTitle.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            //
            // pageModbusCapability
            //
            pageModbusCapability.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageModbusCapability.Location = new Point(111, 9);
            pageModbusCapability.Name = "pageModbusCapability";
            pageModbusCapability.Size = new Size(768, 30);
            pageModbusCapability.TabIndex = 1;
            pageModbusCapability.AutoEllipsis = true;
            pageModbusCapability.ForeColor = Color.FromArgb(83, 105, 132);
            pageModbusCapability.Text = "采集模式  ·  通信超时";
            pageModbusCapability.TextAlign = ContentAlignment.MiddleLeft;
            pageModbusCapability.UseMnemonic = false;
            //
            //
            //
            // pageModbusStatus
            //
            pageModbusStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageModbusStatus.Location = new Point(1122, 9);
            pageModbusStatus.Name = "pageModbusStatus";
            pageModbusStatus.Size = new Size(153, 30);
            pageModbusStatus.TabIndex = 3;
            pageModbusStatus.AutoEllipsis = true;
            pageModbusStatus.ForeColor = Color.FromArgb(83, 105, 132);
            pageModbusStatus.Text = "●  未连接";
            pageModbusStatus.TextAlign = ContentAlignment.MiddleRight;
            pageModbusStatus.UseMnemonic = false;
            pageModbusStatus.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            //
            // pageModbusEndpointFields
            //
            pageModbusEndpointFields.ColumnCount = 2;
            pageModbusEndpointFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            pageModbusEndpointFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            pageModbusEndpointFields.RowCount = 2;
            pageModbusEndpointFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            pageModbusEndpointFields.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pageModbusEndpointFields.Controls.Add(pageModbusDriverLabel, 0, 0);
            pageModbusEndpointFields.Controls.Add(pageModbusHostLabel, 1, 0);
            pageModbusEndpointFields.Controls.Add(pageModbusDriver, 0, 1);
            pageModbusEndpointFields.Controls.Add(pageModbusHost, 1, 1);
            pageModbusEndpointFields.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageModbusEndpointFields.Location = new Point(17, 45);
            pageModbusEndpointFields.Name = "pageModbusEndpointFields";
            pageModbusEndpointFields.Size = new Size(755, 57);
            pageModbusEndpointFields.TabIndex = 4;
            //
            // pageModbusDriverLabel
            //
            pageModbusDriverLabel.Location = new Point(0, 0);
            pageModbusDriverLabel.Name = "pageModbusDriverLabel";
            pageModbusDriverLabel.Size = new Size(407, 24);
            pageModbusDriverLabel.TabIndex = 0;
            pageModbusDriverLabel.AutoEllipsis = true;
            pageModbusDriverLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageModbusDriverLabel.Text = "设备协议";
            pageModbusDriverLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageModbusDriverLabel.UseMnemonic = false;
            pageModbusDriverLabel.Dock = DockStyle.Fill;
            pageModbusDriverLabel.Margin = new Padding(0);
            //
            // pageModbusHostLabel
            //
            pageModbusHostLabel.Location = new Point(415, 0);
            pageModbusHostLabel.Name = "pageModbusHostLabel";
            pageModbusHostLabel.Size = new Size(340, 24);
            pageModbusHostLabel.TabIndex = 1;
            pageModbusHostLabel.AutoEllipsis = true;
            pageModbusHostLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageModbusHostLabel.Text = "主机 / 地址";
            pageModbusHostLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageModbusHostLabel.UseMnemonic = false;
            pageModbusHostLabel.Dock = DockStyle.Fill;
            pageModbusHostLabel.Margin = new Padding(0);
            //
            // pageModbusDriver
            //
            pageModbusDriver.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageModbusDriver.Location = new Point(0, 25);
            pageModbusDriver.Name = "pageModbusDriver";
            pageModbusDriver.Size = new Size(405, 27);
            pageModbusDriver.TabIndex = 2;
            pageModbusDriver.DropDownStyle = ComboBoxStyle.DropDownList;
            pageModbusDriver.FormattingEnabled = true;
            pageModbusDriver.MaxDropDownItems = 14;
            pageModbusDriver.ForeColor = Color.FromArgb(25, 43, 67);
            pageModbusDriver.Margin = new Padding(0, 1, 10, 0);
            pageModbusDriver.SelectedIndexChanged += pageModbusDriver_SelectedIndexChanged;
            //
            // pageModbusHost
            //
            pageModbusHost.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageModbusHost.Location = new Point(415, 25);
            pageModbusHost.Name = "pageModbusHost";
            pageModbusHost.Size = new Size(340, 25);
            pageModbusHost.TabIndex = 3;
            pageModbusHost.ForeColor = Color.FromArgb(25, 43, 67);
            pageModbusHost.Margin = new Padding(0, 1, 0, 0);
            //
            // pageModbusPortLabel
            //
            pageModbusPortLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageModbusPortLabel.Location = new Point(782, 45);
            pageModbusPortLabel.Name = "pageModbusPortLabel";
            pageModbusPortLabel.Size = new Size(86, 24);
            pageModbusPortLabel.TabIndex = 5;
            pageModbusPortLabel.AutoEllipsis = true;
            pageModbusPortLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageModbusPortLabel.Text = "端口";
            pageModbusPortLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageModbusPortLabel.UseMnemonic = false;
            //
            // pageModbusPort
            //
            pageModbusPort.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageModbusPort.Location = new Point(782, 70);
            pageModbusPort.Name = "pageModbusPort";
            pageModbusPort.Size = new Size(86, 25);
            pageModbusPort.TabIndex = 6;
            pageModbusPort.ForeColor = Color.FromArgb(25, 43, 67);
            pageModbusPort.Increment = 1M;
            pageModbusPort.Maximum = 3000000M;
            pageModbusPort.Minimum = 0M;
            pageModbusPort.Value = 0M;
            //
            // pageModbusPeriodLabel
            //
            pageModbusPeriodLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageModbusPeriodLabel.Location = new Point(878, 45);
            pageModbusPeriodLabel.Name = "pageModbusPeriodLabel";
            pageModbusPeriodLabel.Size = new Size(101, 24);
            pageModbusPeriodLabel.TabIndex = 7;
            pageModbusPeriodLabel.AutoEllipsis = true;
            pageModbusPeriodLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageModbusPeriodLabel.Text = "设备周期 ms";
            pageModbusPeriodLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageModbusPeriodLabel.UseMnemonic = false;
            //
            // pageModbusPeriod
            //
            pageModbusPeriod.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageModbusPeriod.Location = new Point(878, 70);
            pageModbusPeriod.Name = "pageModbusPeriod";
            pageModbusPeriod.Size = new Size(101, 25);
            pageModbusPeriod.TabIndex = 8;
            pageModbusPeriod.ForeColor = Color.FromArgb(25, 43, 67);
            pageModbusPeriod.Increment = 100M;
            pageModbusPeriod.Maximum = 86400000M;
            pageModbusPeriod.Minimum = 100M;
            pageModbusPeriod.Value = 1000M;
            pageModbusPeriod.ValueChanged += pageModbusPeriod_ValueChanged;
            //
            // pageModbusSettings
            //
            pageModbusSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageModbusSettings.Location = new Point(989, 65);
            pageModbusSettings.Name = "pageModbusSettings";
            pageModbusSettings.Size = new Size(86, 36);
            pageModbusSettings.TabIndex = 9;
            pageModbusSettings.BackColor = Color.White;
            pageModbusSettings.Cursor = Cursors.Hand;
            pageModbusSettings.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            pageModbusSettings.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            pageModbusSettings.FlatStyle = FlatStyle.Flat;
            pageModbusSettings.ForeColor = Color.FromArgb(25, 43, 67);
            pageModbusSettings.Text = "协议参数";
            pageModbusSettings.UseVisualStyleBackColor = false;
            pageModbusSettings.Click += pageModbusSettings_Click;
            //
            // pageModbusTest
            //
            pageModbusTest.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageModbusTest.Location = new Point(1085, 65);
            pageModbusTest.Name = "pageModbusTest";
            pageModbusTest.Size = new Size(86, 36);
            pageModbusTest.TabIndex = 10;
            pageModbusTest.BackColor = Color.White;
            pageModbusTest.Cursor = Cursors.Hand;
            pageModbusTest.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            pageModbusTest.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            pageModbusTest.FlatStyle = FlatStyle.Flat;
            pageModbusTest.ForeColor = Color.FromArgb(25, 43, 67);
            pageModbusTest.Text = "测试连接";
            pageModbusTest.UseVisualStyleBackColor = false;
            _tips.SetToolTip(pageModbusTest, "使用当前驱动打开并释放测试连接，不读取点位。");
            pageModbusTest.Click += pageModbusTest_Click;
            //
            // pageModbusConnect
            //
            pageModbusConnect.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageModbusConnect.Location = new Point(1181, 65);
            pageModbusConnect.Name = "pageModbusConnect";
            pageModbusConnect.Size = new Size(94, 36);
            pageModbusConnect.TabIndex = 11;
            pageModbusConnect.BackColor = Color.FromArgb(37, 99, 235);
            pageModbusConnect.Cursor = Cursors.Hand;
            pageModbusConnect.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            pageModbusConnect.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            pageModbusConnect.FlatStyle = FlatStyle.Flat;
            pageModbusConnect.ForeColor = Color.White;
            pageModbusConnect.Text = "连接监控";
            pageModbusConnect.UseVisualStyleBackColor = false;
            _tips.SetToolTip(pageModbusConnect, "启动持续监控，离线后自动重连。");
            pageModbusConnect.Click += pageModbusConnect_Click;
            //
            // tabOmron
            //
            tabOmron.Controls.Add(pageOmronConnectionTitle);
            tabOmron.Controls.Add(pageOmronCapability);
            tabOmron.Controls.Add(pageOmronStatus);
            tabOmron.Controls.Add(pageOmronEndpointFields);
            tabOmron.Controls.Add(pageOmronPortLabel);
            tabOmron.Controls.Add(pageOmronPort);
            tabOmron.Controls.Add(pageOmronPeriodLabel);
            tabOmron.Controls.Add(pageOmronPeriod);
            tabOmron.Controls.Add(pageOmronSettings);
            tabOmron.Controls.Add(pageOmronTest);
            tabOmron.Controls.Add(pageOmronConnect);
            tabOmron.Location = new Point(4, 34);
            tabOmron.Name = "tabOmron";
            tabOmron.Size = new Size(1292, 137);
            tabOmron.TabIndex = 4;
            tabOmron.Text = "欧姆龙";
            tabOmron.BackColor = Color.White;
            //
            // pageOmronConnectionTitle
            //
            pageOmronConnectionTitle.Location = new Point(15, 9);
            pageOmronConnectionTitle.Name = "pageOmronConnectionTitle";
            pageOmronConnectionTitle.Size = new Size(96, 30);
            pageOmronConnectionTitle.TabIndex = 0;
            pageOmronConnectionTitle.AutoEllipsis = true;
            pageOmronConnectionTitle.ForeColor = Color.FromArgb(25, 43, 67);
            pageOmronConnectionTitle.Text = "设备连接";
            pageOmronConnectionTitle.TextAlign = ContentAlignment.MiddleLeft;
            pageOmronConnectionTitle.UseMnemonic = false;
            pageOmronConnectionTitle.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            //
            // pageOmronCapability
            //
            pageOmronCapability.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageOmronCapability.Location = new Point(111, 9);
            pageOmronCapability.Name = "pageOmronCapability";
            pageOmronCapability.Size = new Size(768, 30);
            pageOmronCapability.TabIndex = 1;
            pageOmronCapability.AutoEllipsis = true;
            pageOmronCapability.ForeColor = Color.FromArgb(83, 105, 132);
            pageOmronCapability.Text = "采集模式  ·  通信超时";
            pageOmronCapability.TextAlign = ContentAlignment.MiddleLeft;
            pageOmronCapability.UseMnemonic = false;
            //
            //
            //
            // pageOmronStatus
            //
            pageOmronStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageOmronStatus.Location = new Point(1122, 9);
            pageOmronStatus.Name = "pageOmronStatus";
            pageOmronStatus.Size = new Size(153, 30);
            pageOmronStatus.TabIndex = 3;
            pageOmronStatus.AutoEllipsis = true;
            pageOmronStatus.ForeColor = Color.FromArgb(83, 105, 132);
            pageOmronStatus.Text = "●  未连接";
            pageOmronStatus.TextAlign = ContentAlignment.MiddleRight;
            pageOmronStatus.UseMnemonic = false;
            pageOmronStatus.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            //
            // pageOmronEndpointFields
            //
            pageOmronEndpointFields.ColumnCount = 2;
            pageOmronEndpointFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            pageOmronEndpointFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            pageOmronEndpointFields.RowCount = 2;
            pageOmronEndpointFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            pageOmronEndpointFields.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pageOmronEndpointFields.Controls.Add(pageOmronDriverLabel, 0, 0);
            pageOmronEndpointFields.Controls.Add(pageOmronHostLabel, 1, 0);
            pageOmronEndpointFields.Controls.Add(pageOmronDriver, 0, 1);
            pageOmronEndpointFields.Controls.Add(pageOmronHost, 1, 1);
            pageOmronEndpointFields.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageOmronEndpointFields.Location = new Point(17, 45);
            pageOmronEndpointFields.Name = "pageOmronEndpointFields";
            pageOmronEndpointFields.Size = new Size(755, 57);
            pageOmronEndpointFields.TabIndex = 4;
            //
            // pageOmronDriverLabel
            //
            pageOmronDriverLabel.Location = new Point(0, 0);
            pageOmronDriverLabel.Name = "pageOmronDriverLabel";
            pageOmronDriverLabel.Size = new Size(407, 24);
            pageOmronDriverLabel.TabIndex = 0;
            pageOmronDriverLabel.AutoEllipsis = true;
            pageOmronDriverLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageOmronDriverLabel.Text = "设备协议";
            pageOmronDriverLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageOmronDriverLabel.UseMnemonic = false;
            pageOmronDriverLabel.Dock = DockStyle.Fill;
            pageOmronDriverLabel.Margin = new Padding(0);
            //
            // pageOmronHostLabel
            //
            pageOmronHostLabel.Location = new Point(415, 0);
            pageOmronHostLabel.Name = "pageOmronHostLabel";
            pageOmronHostLabel.Size = new Size(340, 24);
            pageOmronHostLabel.TabIndex = 1;
            pageOmronHostLabel.AutoEllipsis = true;
            pageOmronHostLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageOmronHostLabel.Text = "主机 / 地址";
            pageOmronHostLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageOmronHostLabel.UseMnemonic = false;
            pageOmronHostLabel.Dock = DockStyle.Fill;
            pageOmronHostLabel.Margin = new Padding(0);
            //
            // pageOmronDriver
            //
            pageOmronDriver.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageOmronDriver.Location = new Point(0, 25);
            pageOmronDriver.Name = "pageOmronDriver";
            pageOmronDriver.Size = new Size(405, 27);
            pageOmronDriver.TabIndex = 2;
            pageOmronDriver.DropDownStyle = ComboBoxStyle.DropDownList;
            pageOmronDriver.FormattingEnabled = true;
            pageOmronDriver.MaxDropDownItems = 14;
            pageOmronDriver.ForeColor = Color.FromArgb(25, 43, 67);
            pageOmronDriver.Margin = new Padding(0, 1, 10, 0);
            pageOmronDriver.SelectedIndexChanged += pageOmronDriver_SelectedIndexChanged;
            //
            // pageOmronHost
            //
            pageOmronHost.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageOmronHost.Location = new Point(415, 25);
            pageOmronHost.Name = "pageOmronHost";
            pageOmronHost.Size = new Size(340, 25);
            pageOmronHost.TabIndex = 3;
            pageOmronHost.ForeColor = Color.FromArgb(25, 43, 67);
            pageOmronHost.Margin = new Padding(0, 1, 0, 0);
            //
            // pageOmronPortLabel
            //
            pageOmronPortLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageOmronPortLabel.Location = new Point(782, 45);
            pageOmronPortLabel.Name = "pageOmronPortLabel";
            pageOmronPortLabel.Size = new Size(86, 24);
            pageOmronPortLabel.TabIndex = 5;
            pageOmronPortLabel.AutoEllipsis = true;
            pageOmronPortLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageOmronPortLabel.Text = "端口";
            pageOmronPortLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageOmronPortLabel.UseMnemonic = false;
            //
            // pageOmronPort
            //
            pageOmronPort.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageOmronPort.Location = new Point(782, 70);
            pageOmronPort.Name = "pageOmronPort";
            pageOmronPort.Size = new Size(86, 25);
            pageOmronPort.TabIndex = 6;
            pageOmronPort.ForeColor = Color.FromArgb(25, 43, 67);
            pageOmronPort.Increment = 1M;
            pageOmronPort.Maximum = 3000000M;
            pageOmronPort.Minimum = 0M;
            pageOmronPort.Value = 0M;
            //
            // pageOmronPeriodLabel
            //
            pageOmronPeriodLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageOmronPeriodLabel.Location = new Point(878, 45);
            pageOmronPeriodLabel.Name = "pageOmronPeriodLabel";
            pageOmronPeriodLabel.Size = new Size(101, 24);
            pageOmronPeriodLabel.TabIndex = 7;
            pageOmronPeriodLabel.AutoEllipsis = true;
            pageOmronPeriodLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageOmronPeriodLabel.Text = "设备周期 ms";
            pageOmronPeriodLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageOmronPeriodLabel.UseMnemonic = false;
            //
            // pageOmronPeriod
            //
            pageOmronPeriod.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageOmronPeriod.Location = new Point(878, 70);
            pageOmronPeriod.Name = "pageOmronPeriod";
            pageOmronPeriod.Size = new Size(101, 25);
            pageOmronPeriod.TabIndex = 8;
            pageOmronPeriod.ForeColor = Color.FromArgb(25, 43, 67);
            pageOmronPeriod.Increment = 100M;
            pageOmronPeriod.Maximum = 86400000M;
            pageOmronPeriod.Minimum = 100M;
            pageOmronPeriod.Value = 1000M;
            pageOmronPeriod.ValueChanged += pageOmronPeriod_ValueChanged;
            //
            // pageOmronSettings
            //
            pageOmronSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageOmronSettings.Location = new Point(989, 65);
            pageOmronSettings.Name = "pageOmronSettings";
            pageOmronSettings.Size = new Size(86, 36);
            pageOmronSettings.TabIndex = 9;
            pageOmronSettings.BackColor = Color.White;
            pageOmronSettings.Cursor = Cursors.Hand;
            pageOmronSettings.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            pageOmronSettings.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            pageOmronSettings.FlatStyle = FlatStyle.Flat;
            pageOmronSettings.ForeColor = Color.FromArgb(25, 43, 67);
            pageOmronSettings.Text = "协议参数";
            pageOmronSettings.UseVisualStyleBackColor = false;
            pageOmronSettings.Click += pageOmronSettings_Click;
            //
            // pageOmronTest
            //
            pageOmronTest.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageOmronTest.Location = new Point(1085, 65);
            pageOmronTest.Name = "pageOmronTest";
            pageOmronTest.Size = new Size(86, 36);
            pageOmronTest.TabIndex = 10;
            pageOmronTest.BackColor = Color.White;
            pageOmronTest.Cursor = Cursors.Hand;
            pageOmronTest.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            pageOmronTest.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            pageOmronTest.FlatStyle = FlatStyle.Flat;
            pageOmronTest.ForeColor = Color.FromArgb(25, 43, 67);
            pageOmronTest.Text = "测试连接";
            pageOmronTest.UseVisualStyleBackColor = false;
            _tips.SetToolTip(pageOmronTest, "使用当前驱动打开并释放测试连接，不读取点位。");
            pageOmronTest.Click += pageOmronTest_Click;
            //
            // pageOmronConnect
            //
            pageOmronConnect.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageOmronConnect.Location = new Point(1181, 65);
            pageOmronConnect.Name = "pageOmronConnect";
            pageOmronConnect.Size = new Size(94, 36);
            pageOmronConnect.TabIndex = 11;
            pageOmronConnect.BackColor = Color.FromArgb(37, 99, 235);
            pageOmronConnect.Cursor = Cursors.Hand;
            pageOmronConnect.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            pageOmronConnect.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            pageOmronConnect.FlatStyle = FlatStyle.Flat;
            pageOmronConnect.ForeColor = Color.White;
            pageOmronConnect.Text = "连接监控";
            pageOmronConnect.UseVisualStyleBackColor = false;
            _tips.SetToolTip(pageOmronConnect, "启动持续监控，离线后自动重连。");
            pageOmronConnect.Click += pageOmronConnect_Click;
            //
            // tabRockwell
            //
            tabRockwell.Controls.Add(pageRockwellConnectionTitle);
            tabRockwell.Controls.Add(pageRockwellCapability);
            tabRockwell.Controls.Add(pageRockwellStatus);
            tabRockwell.Controls.Add(pageRockwellEndpointFields);
            tabRockwell.Controls.Add(pageRockwellPortLabel);
            tabRockwell.Controls.Add(pageRockwellPort);
            tabRockwell.Controls.Add(pageRockwellPeriodLabel);
            tabRockwell.Controls.Add(pageRockwellPeriod);
            tabRockwell.Controls.Add(pageRockwellSettings);
            tabRockwell.Controls.Add(pageRockwellTest);
            tabRockwell.Controls.Add(pageRockwellConnect);
            tabRockwell.Location = new Point(4, 34);
            tabRockwell.Name = "tabRockwell";
            tabRockwell.Size = new Size(1292, 137);
            tabRockwell.TabIndex = 5;
            tabRockwell.Text = "罗克韦尔";
            tabRockwell.BackColor = Color.White;
            //
            // pageRockwellConnectionTitle
            //
            pageRockwellConnectionTitle.Location = new Point(15, 9);
            pageRockwellConnectionTitle.Name = "pageRockwellConnectionTitle";
            pageRockwellConnectionTitle.Size = new Size(96, 30);
            pageRockwellConnectionTitle.TabIndex = 0;
            pageRockwellConnectionTitle.AutoEllipsis = true;
            pageRockwellConnectionTitle.ForeColor = Color.FromArgb(25, 43, 67);
            pageRockwellConnectionTitle.Text = "设备连接";
            pageRockwellConnectionTitle.TextAlign = ContentAlignment.MiddleLeft;
            pageRockwellConnectionTitle.UseMnemonic = false;
            pageRockwellConnectionTitle.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            //
            // pageRockwellCapability
            //
            pageRockwellCapability.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageRockwellCapability.Location = new Point(111, 9);
            pageRockwellCapability.Name = "pageRockwellCapability";
            pageRockwellCapability.Size = new Size(768, 30);
            pageRockwellCapability.TabIndex = 1;
            pageRockwellCapability.AutoEllipsis = true;
            pageRockwellCapability.ForeColor = Color.FromArgb(83, 105, 132);
            pageRockwellCapability.Text = "采集模式  ·  通信超时";
            pageRockwellCapability.TextAlign = ContentAlignment.MiddleLeft;
            pageRockwellCapability.UseMnemonic = false;
            //
            //
            //
            // pageRockwellStatus
            //
            pageRockwellStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageRockwellStatus.Location = new Point(1122, 9);
            pageRockwellStatus.Name = "pageRockwellStatus";
            pageRockwellStatus.Size = new Size(153, 30);
            pageRockwellStatus.TabIndex = 3;
            pageRockwellStatus.AutoEllipsis = true;
            pageRockwellStatus.ForeColor = Color.FromArgb(83, 105, 132);
            pageRockwellStatus.Text = "●  未连接";
            pageRockwellStatus.TextAlign = ContentAlignment.MiddleRight;
            pageRockwellStatus.UseMnemonic = false;
            pageRockwellStatus.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            //
            // pageRockwellEndpointFields
            //
            pageRockwellEndpointFields.ColumnCount = 2;
            pageRockwellEndpointFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            pageRockwellEndpointFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            pageRockwellEndpointFields.RowCount = 2;
            pageRockwellEndpointFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            pageRockwellEndpointFields.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pageRockwellEndpointFields.Controls.Add(pageRockwellDriverLabel, 0, 0);
            pageRockwellEndpointFields.Controls.Add(pageRockwellHostLabel, 1, 0);
            pageRockwellEndpointFields.Controls.Add(pageRockwellDriver, 0, 1);
            pageRockwellEndpointFields.Controls.Add(pageRockwellHost, 1, 1);
            pageRockwellEndpointFields.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageRockwellEndpointFields.Location = new Point(17, 45);
            pageRockwellEndpointFields.Name = "pageRockwellEndpointFields";
            pageRockwellEndpointFields.Size = new Size(755, 57);
            pageRockwellEndpointFields.TabIndex = 4;
            //
            // pageRockwellDriverLabel
            //
            pageRockwellDriverLabel.Location = new Point(0, 0);
            pageRockwellDriverLabel.Name = "pageRockwellDriverLabel";
            pageRockwellDriverLabel.Size = new Size(407, 24);
            pageRockwellDriverLabel.TabIndex = 0;
            pageRockwellDriverLabel.AutoEllipsis = true;
            pageRockwellDriverLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageRockwellDriverLabel.Text = "设备协议";
            pageRockwellDriverLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageRockwellDriverLabel.UseMnemonic = false;
            pageRockwellDriverLabel.Dock = DockStyle.Fill;
            pageRockwellDriverLabel.Margin = new Padding(0);
            //
            // pageRockwellHostLabel
            //
            pageRockwellHostLabel.Location = new Point(415, 0);
            pageRockwellHostLabel.Name = "pageRockwellHostLabel";
            pageRockwellHostLabel.Size = new Size(340, 24);
            pageRockwellHostLabel.TabIndex = 1;
            pageRockwellHostLabel.AutoEllipsis = true;
            pageRockwellHostLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageRockwellHostLabel.Text = "主机 / 地址";
            pageRockwellHostLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageRockwellHostLabel.UseMnemonic = false;
            pageRockwellHostLabel.Dock = DockStyle.Fill;
            pageRockwellHostLabel.Margin = new Padding(0);
            //
            // pageRockwellDriver
            //
            pageRockwellDriver.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageRockwellDriver.Location = new Point(0, 25);
            pageRockwellDriver.Name = "pageRockwellDriver";
            pageRockwellDriver.Size = new Size(405, 27);
            pageRockwellDriver.TabIndex = 2;
            pageRockwellDriver.DropDownStyle = ComboBoxStyle.DropDownList;
            pageRockwellDriver.FormattingEnabled = true;
            pageRockwellDriver.MaxDropDownItems = 14;
            pageRockwellDriver.ForeColor = Color.FromArgb(25, 43, 67);
            pageRockwellDriver.Margin = new Padding(0, 1, 10, 0);
            pageRockwellDriver.SelectedIndexChanged += pageRockwellDriver_SelectedIndexChanged;
            //
            // pageRockwellHost
            //
            pageRockwellHost.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageRockwellHost.Location = new Point(415, 25);
            pageRockwellHost.Name = "pageRockwellHost";
            pageRockwellHost.Size = new Size(340, 25);
            pageRockwellHost.TabIndex = 3;
            pageRockwellHost.ForeColor = Color.FromArgb(25, 43, 67);
            pageRockwellHost.Margin = new Padding(0, 1, 0, 0);
            //
            // pageRockwellPortLabel
            //
            pageRockwellPortLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageRockwellPortLabel.Location = new Point(782, 45);
            pageRockwellPortLabel.Name = "pageRockwellPortLabel";
            pageRockwellPortLabel.Size = new Size(86, 24);
            pageRockwellPortLabel.TabIndex = 5;
            pageRockwellPortLabel.AutoEllipsis = true;
            pageRockwellPortLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageRockwellPortLabel.Text = "端口";
            pageRockwellPortLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageRockwellPortLabel.UseMnemonic = false;
            //
            // pageRockwellPort
            //
            pageRockwellPort.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageRockwellPort.Location = new Point(782, 70);
            pageRockwellPort.Name = "pageRockwellPort";
            pageRockwellPort.Size = new Size(86, 25);
            pageRockwellPort.TabIndex = 6;
            pageRockwellPort.ForeColor = Color.FromArgb(25, 43, 67);
            pageRockwellPort.Increment = 1M;
            pageRockwellPort.Maximum = 3000000M;
            pageRockwellPort.Minimum = 0M;
            pageRockwellPort.Value = 0M;
            //
            // pageRockwellPeriodLabel
            //
            pageRockwellPeriodLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageRockwellPeriodLabel.Location = new Point(878, 45);
            pageRockwellPeriodLabel.Name = "pageRockwellPeriodLabel";
            pageRockwellPeriodLabel.Size = new Size(101, 24);
            pageRockwellPeriodLabel.TabIndex = 7;
            pageRockwellPeriodLabel.AutoEllipsis = true;
            pageRockwellPeriodLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageRockwellPeriodLabel.Text = "设备周期 ms";
            pageRockwellPeriodLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageRockwellPeriodLabel.UseMnemonic = false;
            //
            // pageRockwellPeriod
            //
            pageRockwellPeriod.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageRockwellPeriod.Location = new Point(878, 70);
            pageRockwellPeriod.Name = "pageRockwellPeriod";
            pageRockwellPeriod.Size = new Size(101, 25);
            pageRockwellPeriod.TabIndex = 8;
            pageRockwellPeriod.ForeColor = Color.FromArgb(25, 43, 67);
            pageRockwellPeriod.Increment = 100M;
            pageRockwellPeriod.Maximum = 86400000M;
            pageRockwellPeriod.Minimum = 100M;
            pageRockwellPeriod.Value = 1000M;
            pageRockwellPeriod.ValueChanged += pageRockwellPeriod_ValueChanged;
            //
            // pageRockwellSettings
            //
            pageRockwellSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageRockwellSettings.Location = new Point(989, 65);
            pageRockwellSettings.Name = "pageRockwellSettings";
            pageRockwellSettings.Size = new Size(86, 36);
            pageRockwellSettings.TabIndex = 9;
            pageRockwellSettings.BackColor = Color.White;
            pageRockwellSettings.Cursor = Cursors.Hand;
            pageRockwellSettings.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            pageRockwellSettings.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            pageRockwellSettings.FlatStyle = FlatStyle.Flat;
            pageRockwellSettings.ForeColor = Color.FromArgb(25, 43, 67);
            pageRockwellSettings.Text = "协议参数";
            pageRockwellSettings.UseVisualStyleBackColor = false;
            pageRockwellSettings.Click += pageRockwellSettings_Click;
            //
            // pageRockwellTest
            //
            pageRockwellTest.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageRockwellTest.Location = new Point(1085, 65);
            pageRockwellTest.Name = "pageRockwellTest";
            pageRockwellTest.Size = new Size(86, 36);
            pageRockwellTest.TabIndex = 10;
            pageRockwellTest.BackColor = Color.White;
            pageRockwellTest.Cursor = Cursors.Hand;
            pageRockwellTest.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            pageRockwellTest.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            pageRockwellTest.FlatStyle = FlatStyle.Flat;
            pageRockwellTest.ForeColor = Color.FromArgb(25, 43, 67);
            pageRockwellTest.Text = "测试连接";
            pageRockwellTest.UseVisualStyleBackColor = false;
            _tips.SetToolTip(pageRockwellTest, "使用当前驱动打开并释放测试连接，不读取点位。");
            pageRockwellTest.Click += pageRockwellTest_Click;
            //
            // pageRockwellConnect
            //
            pageRockwellConnect.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageRockwellConnect.Location = new Point(1181, 65);
            pageRockwellConnect.Name = "pageRockwellConnect";
            pageRockwellConnect.Size = new Size(94, 36);
            pageRockwellConnect.TabIndex = 11;
            pageRockwellConnect.BackColor = Color.FromArgb(37, 99, 235);
            pageRockwellConnect.Cursor = Cursors.Hand;
            pageRockwellConnect.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            pageRockwellConnect.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            pageRockwellConnect.FlatStyle = FlatStyle.Flat;
            pageRockwellConnect.ForeColor = Color.White;
            pageRockwellConnect.Text = "连接监控";
            pageRockwellConnect.UseVisualStyleBackColor = false;
            _tips.SetToolTip(pageRockwellConnect, "启动持续监控，离线后自动重连。");
            pageRockwellConnect.Click += pageRockwellConnect_Click;
            //
            // tabBeckhoff
            //
            tabBeckhoff.Controls.Add(pageBeckhoffConnectionTitle);
            tabBeckhoff.Controls.Add(pageBeckhoffCapability);
            tabBeckhoff.Controls.Add(pageBeckhoffStatus);
            tabBeckhoff.Controls.Add(pageBeckhoffEndpointFields);
            tabBeckhoff.Controls.Add(pageBeckhoffPortLabel);
            tabBeckhoff.Controls.Add(pageBeckhoffPort);
            tabBeckhoff.Controls.Add(pageBeckhoffPeriodLabel);
            tabBeckhoff.Controls.Add(pageBeckhoffPeriod);
            tabBeckhoff.Controls.Add(pageBeckhoffSettings);
            tabBeckhoff.Controls.Add(pageBeckhoffTest);
            tabBeckhoff.Controls.Add(pageBeckhoffConnect);
            tabBeckhoff.Location = new Point(4, 34);
            tabBeckhoff.Name = "tabBeckhoff";
            tabBeckhoff.Size = new Size(1292, 137);
            tabBeckhoff.TabIndex = 6;
            tabBeckhoff.Text = "倍福";
            tabBeckhoff.BackColor = Color.White;
            //
            // pageBeckhoffConnectionTitle
            //
            pageBeckhoffConnectionTitle.Location = new Point(15, 9);
            pageBeckhoffConnectionTitle.Name = "pageBeckhoffConnectionTitle";
            pageBeckhoffConnectionTitle.Size = new Size(96, 30);
            pageBeckhoffConnectionTitle.TabIndex = 0;
            pageBeckhoffConnectionTitle.AutoEllipsis = true;
            pageBeckhoffConnectionTitle.ForeColor = Color.FromArgb(25, 43, 67);
            pageBeckhoffConnectionTitle.Text = "设备连接";
            pageBeckhoffConnectionTitle.TextAlign = ContentAlignment.MiddleLeft;
            pageBeckhoffConnectionTitle.UseMnemonic = false;
            pageBeckhoffConnectionTitle.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            //
            // pageBeckhoffCapability
            //
            pageBeckhoffCapability.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageBeckhoffCapability.Location = new Point(111, 9);
            pageBeckhoffCapability.Name = "pageBeckhoffCapability";
            pageBeckhoffCapability.Size = new Size(768, 30);
            pageBeckhoffCapability.TabIndex = 1;
            pageBeckhoffCapability.AutoEllipsis = true;
            pageBeckhoffCapability.ForeColor = Color.FromArgb(83, 105, 132);
            pageBeckhoffCapability.Text = "采集模式  ·  通信超时";
            pageBeckhoffCapability.TextAlign = ContentAlignment.MiddleLeft;
            pageBeckhoffCapability.UseMnemonic = false;
            //
            //
            //
            // pageBeckhoffStatus
            //
            pageBeckhoffStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageBeckhoffStatus.Location = new Point(1122, 9);
            pageBeckhoffStatus.Name = "pageBeckhoffStatus";
            pageBeckhoffStatus.Size = new Size(153, 30);
            pageBeckhoffStatus.TabIndex = 3;
            pageBeckhoffStatus.AutoEllipsis = true;
            pageBeckhoffStatus.ForeColor = Color.FromArgb(83, 105, 132);
            pageBeckhoffStatus.Text = "●  未连接";
            pageBeckhoffStatus.TextAlign = ContentAlignment.MiddleRight;
            pageBeckhoffStatus.UseMnemonic = false;
            pageBeckhoffStatus.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            //
            // pageBeckhoffEndpointFields
            //
            pageBeckhoffEndpointFields.ColumnCount = 2;
            pageBeckhoffEndpointFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            pageBeckhoffEndpointFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            pageBeckhoffEndpointFields.RowCount = 2;
            pageBeckhoffEndpointFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            pageBeckhoffEndpointFields.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pageBeckhoffEndpointFields.Controls.Add(pageBeckhoffDriverLabel, 0, 0);
            pageBeckhoffEndpointFields.Controls.Add(pageBeckhoffHostLabel, 1, 0);
            pageBeckhoffEndpointFields.Controls.Add(pageBeckhoffDriver, 0, 1);
            pageBeckhoffEndpointFields.Controls.Add(pageBeckhoffHost, 1, 1);
            pageBeckhoffEndpointFields.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageBeckhoffEndpointFields.Location = new Point(17, 45);
            pageBeckhoffEndpointFields.Name = "pageBeckhoffEndpointFields";
            pageBeckhoffEndpointFields.Size = new Size(755, 57);
            pageBeckhoffEndpointFields.TabIndex = 4;
            //
            // pageBeckhoffDriverLabel
            //
            pageBeckhoffDriverLabel.Location = new Point(0, 0);
            pageBeckhoffDriverLabel.Name = "pageBeckhoffDriverLabel";
            pageBeckhoffDriverLabel.Size = new Size(407, 24);
            pageBeckhoffDriverLabel.TabIndex = 0;
            pageBeckhoffDriverLabel.AutoEllipsis = true;
            pageBeckhoffDriverLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageBeckhoffDriverLabel.Text = "设备协议";
            pageBeckhoffDriverLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageBeckhoffDriverLabel.UseMnemonic = false;
            pageBeckhoffDriverLabel.Dock = DockStyle.Fill;
            pageBeckhoffDriverLabel.Margin = new Padding(0);
            //
            // pageBeckhoffHostLabel
            //
            pageBeckhoffHostLabel.Location = new Point(415, 0);
            pageBeckhoffHostLabel.Name = "pageBeckhoffHostLabel";
            pageBeckhoffHostLabel.Size = new Size(340, 24);
            pageBeckhoffHostLabel.TabIndex = 1;
            pageBeckhoffHostLabel.AutoEllipsis = true;
            pageBeckhoffHostLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageBeckhoffHostLabel.Text = "主机 / 地址";
            pageBeckhoffHostLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageBeckhoffHostLabel.UseMnemonic = false;
            pageBeckhoffHostLabel.Dock = DockStyle.Fill;
            pageBeckhoffHostLabel.Margin = new Padding(0);
            //
            // pageBeckhoffDriver
            //
            pageBeckhoffDriver.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageBeckhoffDriver.Location = new Point(0, 25);
            pageBeckhoffDriver.Name = "pageBeckhoffDriver";
            pageBeckhoffDriver.Size = new Size(405, 27);
            pageBeckhoffDriver.TabIndex = 2;
            pageBeckhoffDriver.DropDownStyle = ComboBoxStyle.DropDownList;
            pageBeckhoffDriver.FormattingEnabled = true;
            pageBeckhoffDriver.MaxDropDownItems = 14;
            pageBeckhoffDriver.ForeColor = Color.FromArgb(25, 43, 67);
            pageBeckhoffDriver.Margin = new Padding(0, 1, 10, 0);
            pageBeckhoffDriver.SelectedIndexChanged += pageBeckhoffDriver_SelectedIndexChanged;
            //
            // pageBeckhoffHost
            //
            pageBeckhoffHost.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageBeckhoffHost.Location = new Point(415, 25);
            pageBeckhoffHost.Name = "pageBeckhoffHost";
            pageBeckhoffHost.Size = new Size(340, 25);
            pageBeckhoffHost.TabIndex = 3;
            pageBeckhoffHost.ForeColor = Color.FromArgb(25, 43, 67);
            pageBeckhoffHost.Margin = new Padding(0, 1, 0, 0);
            //
            // pageBeckhoffPortLabel
            //
            pageBeckhoffPortLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageBeckhoffPortLabel.Location = new Point(782, 45);
            pageBeckhoffPortLabel.Name = "pageBeckhoffPortLabel";
            pageBeckhoffPortLabel.Size = new Size(86, 24);
            pageBeckhoffPortLabel.TabIndex = 5;
            pageBeckhoffPortLabel.AutoEllipsis = true;
            pageBeckhoffPortLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageBeckhoffPortLabel.Text = "端口";
            pageBeckhoffPortLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageBeckhoffPortLabel.UseMnemonic = false;
            //
            // pageBeckhoffPort
            //
            pageBeckhoffPort.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageBeckhoffPort.Location = new Point(782, 70);
            pageBeckhoffPort.Name = "pageBeckhoffPort";
            pageBeckhoffPort.Size = new Size(86, 25);
            pageBeckhoffPort.TabIndex = 6;
            pageBeckhoffPort.ForeColor = Color.FromArgb(25, 43, 67);
            pageBeckhoffPort.Increment = 1M;
            pageBeckhoffPort.Maximum = 3000000M;
            pageBeckhoffPort.Minimum = 0M;
            pageBeckhoffPort.Value = 0M;
            //
            // pageBeckhoffPeriodLabel
            //
            pageBeckhoffPeriodLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageBeckhoffPeriodLabel.Location = new Point(878, 45);
            pageBeckhoffPeriodLabel.Name = "pageBeckhoffPeriodLabel";
            pageBeckhoffPeriodLabel.Size = new Size(101, 24);
            pageBeckhoffPeriodLabel.TabIndex = 7;
            pageBeckhoffPeriodLabel.AutoEllipsis = true;
            pageBeckhoffPeriodLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageBeckhoffPeriodLabel.Text = "设备周期 ms";
            pageBeckhoffPeriodLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageBeckhoffPeriodLabel.UseMnemonic = false;
            //
            // pageBeckhoffPeriod
            //
            pageBeckhoffPeriod.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageBeckhoffPeriod.Location = new Point(878, 70);
            pageBeckhoffPeriod.Name = "pageBeckhoffPeriod";
            pageBeckhoffPeriod.Size = new Size(101, 25);
            pageBeckhoffPeriod.TabIndex = 8;
            pageBeckhoffPeriod.ForeColor = Color.FromArgb(25, 43, 67);
            pageBeckhoffPeriod.Increment = 100M;
            pageBeckhoffPeriod.Maximum = 86400000M;
            pageBeckhoffPeriod.Minimum = 100M;
            pageBeckhoffPeriod.Value = 1000M;
            pageBeckhoffPeriod.ValueChanged += pageBeckhoffPeriod_ValueChanged;
            //
            // pageBeckhoffSettings
            //
            pageBeckhoffSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageBeckhoffSettings.Location = new Point(989, 65);
            pageBeckhoffSettings.Name = "pageBeckhoffSettings";
            pageBeckhoffSettings.Size = new Size(86, 36);
            pageBeckhoffSettings.TabIndex = 9;
            pageBeckhoffSettings.BackColor = Color.White;
            pageBeckhoffSettings.Cursor = Cursors.Hand;
            pageBeckhoffSettings.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            pageBeckhoffSettings.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            pageBeckhoffSettings.FlatStyle = FlatStyle.Flat;
            pageBeckhoffSettings.ForeColor = Color.FromArgb(25, 43, 67);
            pageBeckhoffSettings.Text = "协议参数";
            pageBeckhoffSettings.UseVisualStyleBackColor = false;
            pageBeckhoffSettings.Click += pageBeckhoffSettings_Click;
            //
            // pageBeckhoffTest
            //
            pageBeckhoffTest.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageBeckhoffTest.Location = new Point(1085, 65);
            pageBeckhoffTest.Name = "pageBeckhoffTest";
            pageBeckhoffTest.Size = new Size(86, 36);
            pageBeckhoffTest.TabIndex = 10;
            pageBeckhoffTest.BackColor = Color.White;
            pageBeckhoffTest.Cursor = Cursors.Hand;
            pageBeckhoffTest.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            pageBeckhoffTest.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            pageBeckhoffTest.FlatStyle = FlatStyle.Flat;
            pageBeckhoffTest.ForeColor = Color.FromArgb(25, 43, 67);
            pageBeckhoffTest.Text = "测试连接";
            pageBeckhoffTest.UseVisualStyleBackColor = false;
            _tips.SetToolTip(pageBeckhoffTest, "使用当前驱动打开并释放测试连接，不读取点位。");
            pageBeckhoffTest.Click += pageBeckhoffTest_Click;
            //
            // pageBeckhoffConnect
            //
            pageBeckhoffConnect.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageBeckhoffConnect.Location = new Point(1181, 65);
            pageBeckhoffConnect.Name = "pageBeckhoffConnect";
            pageBeckhoffConnect.Size = new Size(94, 36);
            pageBeckhoffConnect.TabIndex = 11;
            pageBeckhoffConnect.BackColor = Color.FromArgb(37, 99, 235);
            pageBeckhoffConnect.Cursor = Cursors.Hand;
            pageBeckhoffConnect.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            pageBeckhoffConnect.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            pageBeckhoffConnect.FlatStyle = FlatStyle.Flat;
            pageBeckhoffConnect.ForeColor = Color.White;
            pageBeckhoffConnect.Text = "连接监控";
            pageBeckhoffConnect.UseVisualStyleBackColor = false;
            _tips.SetToolTip(pageBeckhoffConnect, "启动持续监控，离线后自动重连。");
            pageBeckhoffConnect.Click += pageBeckhoffConnect_Click;
            //
            // tabLocalPlc
            //
            tabLocalPlc.Controls.Add(pageLocalPlcConnectionTitle);
            tabLocalPlc.Controls.Add(pageLocalPlcCapability);
            tabLocalPlc.Controls.Add(pageLocalPlcStatus);
            tabLocalPlc.Controls.Add(pageLocalPlcEndpointFields);
            tabLocalPlc.Controls.Add(pageLocalPlcPortLabel);
            tabLocalPlc.Controls.Add(pageLocalPlcPort);
            tabLocalPlc.Controls.Add(pageLocalPlcPeriodLabel);
            tabLocalPlc.Controls.Add(pageLocalPlcPeriod);
            tabLocalPlc.Controls.Add(pageLocalPlcSettings);
            tabLocalPlc.Controls.Add(pageLocalPlcTest);
            tabLocalPlc.Controls.Add(pageLocalPlcConnect);
            tabLocalPlc.Location = new Point(4, 34);
            tabLocalPlc.Name = "tabLocalPlc";
            tabLocalPlc.Size = new Size(1292, 137);
            tabLocalPlc.TabIndex = 7;
            tabLocalPlc.Text = "国产 PLC";
            tabLocalPlc.BackColor = Color.White;
            //
            // pageLocalPlcConnectionTitle
            //
            pageLocalPlcConnectionTitle.Location = new Point(15, 9);
            pageLocalPlcConnectionTitle.Name = "pageLocalPlcConnectionTitle";
            pageLocalPlcConnectionTitle.Size = new Size(96, 30);
            pageLocalPlcConnectionTitle.TabIndex = 0;
            pageLocalPlcConnectionTitle.AutoEllipsis = true;
            pageLocalPlcConnectionTitle.ForeColor = Color.FromArgb(25, 43, 67);
            pageLocalPlcConnectionTitle.Text = "设备连接";
            pageLocalPlcConnectionTitle.TextAlign = ContentAlignment.MiddleLeft;
            pageLocalPlcConnectionTitle.UseMnemonic = false;
            pageLocalPlcConnectionTitle.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            //
            // pageLocalPlcCapability
            //
            pageLocalPlcCapability.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageLocalPlcCapability.Location = new Point(111, 9);
            pageLocalPlcCapability.Name = "pageLocalPlcCapability";
            pageLocalPlcCapability.Size = new Size(768, 30);
            pageLocalPlcCapability.TabIndex = 1;
            pageLocalPlcCapability.AutoEllipsis = true;
            pageLocalPlcCapability.ForeColor = Color.FromArgb(83, 105, 132);
            pageLocalPlcCapability.Text = "采集模式  ·  通信超时";
            pageLocalPlcCapability.TextAlign = ContentAlignment.MiddleLeft;
            pageLocalPlcCapability.UseMnemonic = false;
            //
            //
            //
            // pageLocalPlcStatus
            //
            pageLocalPlcStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageLocalPlcStatus.Location = new Point(1122, 9);
            pageLocalPlcStatus.Name = "pageLocalPlcStatus";
            pageLocalPlcStatus.Size = new Size(153, 30);
            pageLocalPlcStatus.TabIndex = 3;
            pageLocalPlcStatus.AutoEllipsis = true;
            pageLocalPlcStatus.ForeColor = Color.FromArgb(83, 105, 132);
            pageLocalPlcStatus.Text = "●  未连接";
            pageLocalPlcStatus.TextAlign = ContentAlignment.MiddleRight;
            pageLocalPlcStatus.UseMnemonic = false;
            pageLocalPlcStatus.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            //
            // pageLocalPlcEndpointFields
            //
            pageLocalPlcEndpointFields.ColumnCount = 2;
            pageLocalPlcEndpointFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            pageLocalPlcEndpointFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            pageLocalPlcEndpointFields.RowCount = 2;
            pageLocalPlcEndpointFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            pageLocalPlcEndpointFields.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pageLocalPlcEndpointFields.Controls.Add(pageLocalPlcDriverLabel, 0, 0);
            pageLocalPlcEndpointFields.Controls.Add(pageLocalPlcHostLabel, 1, 0);
            pageLocalPlcEndpointFields.Controls.Add(pageLocalPlcDriver, 0, 1);
            pageLocalPlcEndpointFields.Controls.Add(pageLocalPlcHost, 1, 1);
            pageLocalPlcEndpointFields.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageLocalPlcEndpointFields.Location = new Point(17, 45);
            pageLocalPlcEndpointFields.Name = "pageLocalPlcEndpointFields";
            pageLocalPlcEndpointFields.Size = new Size(755, 57);
            pageLocalPlcEndpointFields.TabIndex = 4;
            //
            // pageLocalPlcDriverLabel
            //
            pageLocalPlcDriverLabel.Location = new Point(0, 0);
            pageLocalPlcDriverLabel.Name = "pageLocalPlcDriverLabel";
            pageLocalPlcDriverLabel.Size = new Size(407, 24);
            pageLocalPlcDriverLabel.TabIndex = 0;
            pageLocalPlcDriverLabel.AutoEllipsis = true;
            pageLocalPlcDriverLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageLocalPlcDriverLabel.Text = "设备协议";
            pageLocalPlcDriverLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageLocalPlcDriverLabel.UseMnemonic = false;
            pageLocalPlcDriverLabel.Dock = DockStyle.Fill;
            pageLocalPlcDriverLabel.Margin = new Padding(0);
            //
            // pageLocalPlcHostLabel
            //
            pageLocalPlcHostLabel.Location = new Point(415, 0);
            pageLocalPlcHostLabel.Name = "pageLocalPlcHostLabel";
            pageLocalPlcHostLabel.Size = new Size(340, 24);
            pageLocalPlcHostLabel.TabIndex = 1;
            pageLocalPlcHostLabel.AutoEllipsis = true;
            pageLocalPlcHostLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageLocalPlcHostLabel.Text = "主机 / 地址";
            pageLocalPlcHostLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageLocalPlcHostLabel.UseMnemonic = false;
            pageLocalPlcHostLabel.Dock = DockStyle.Fill;
            pageLocalPlcHostLabel.Margin = new Padding(0);
            //
            // pageLocalPlcDriver
            //
            pageLocalPlcDriver.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageLocalPlcDriver.Location = new Point(0, 25);
            pageLocalPlcDriver.Name = "pageLocalPlcDriver";
            pageLocalPlcDriver.Size = new Size(405, 27);
            pageLocalPlcDriver.TabIndex = 2;
            pageLocalPlcDriver.DropDownStyle = ComboBoxStyle.DropDownList;
            pageLocalPlcDriver.FormattingEnabled = true;
            pageLocalPlcDriver.MaxDropDownItems = 14;
            pageLocalPlcDriver.ForeColor = Color.FromArgb(25, 43, 67);
            pageLocalPlcDriver.Margin = new Padding(0, 1, 10, 0);
            pageLocalPlcDriver.SelectedIndexChanged += pageLocalPlcDriver_SelectedIndexChanged;
            //
            // pageLocalPlcHost
            //
            pageLocalPlcHost.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageLocalPlcHost.Location = new Point(415, 25);
            pageLocalPlcHost.Name = "pageLocalPlcHost";
            pageLocalPlcHost.Size = new Size(340, 25);
            pageLocalPlcHost.TabIndex = 3;
            pageLocalPlcHost.ForeColor = Color.FromArgb(25, 43, 67);
            pageLocalPlcHost.Margin = new Padding(0, 1, 0, 0);
            //
            // pageLocalPlcPortLabel
            //
            pageLocalPlcPortLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageLocalPlcPortLabel.Location = new Point(782, 45);
            pageLocalPlcPortLabel.Name = "pageLocalPlcPortLabel";
            pageLocalPlcPortLabel.Size = new Size(86, 24);
            pageLocalPlcPortLabel.TabIndex = 5;
            pageLocalPlcPortLabel.AutoEllipsis = true;
            pageLocalPlcPortLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageLocalPlcPortLabel.Text = "端口";
            pageLocalPlcPortLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageLocalPlcPortLabel.UseMnemonic = false;
            //
            // pageLocalPlcPort
            //
            pageLocalPlcPort.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageLocalPlcPort.Location = new Point(782, 70);
            pageLocalPlcPort.Name = "pageLocalPlcPort";
            pageLocalPlcPort.Size = new Size(86, 25);
            pageLocalPlcPort.TabIndex = 6;
            pageLocalPlcPort.ForeColor = Color.FromArgb(25, 43, 67);
            pageLocalPlcPort.Increment = 1M;
            pageLocalPlcPort.Maximum = 3000000M;
            pageLocalPlcPort.Minimum = 0M;
            pageLocalPlcPort.Value = 0M;
            //
            // pageLocalPlcPeriodLabel
            //
            pageLocalPlcPeriodLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageLocalPlcPeriodLabel.Location = new Point(878, 45);
            pageLocalPlcPeriodLabel.Name = "pageLocalPlcPeriodLabel";
            pageLocalPlcPeriodLabel.Size = new Size(101, 24);
            pageLocalPlcPeriodLabel.TabIndex = 7;
            pageLocalPlcPeriodLabel.AutoEllipsis = true;
            pageLocalPlcPeriodLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageLocalPlcPeriodLabel.Text = "设备周期 ms";
            pageLocalPlcPeriodLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageLocalPlcPeriodLabel.UseMnemonic = false;
            //
            // pageLocalPlcPeriod
            //
            pageLocalPlcPeriod.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageLocalPlcPeriod.Location = new Point(878, 70);
            pageLocalPlcPeriod.Name = "pageLocalPlcPeriod";
            pageLocalPlcPeriod.Size = new Size(101, 25);
            pageLocalPlcPeriod.TabIndex = 8;
            pageLocalPlcPeriod.ForeColor = Color.FromArgb(25, 43, 67);
            pageLocalPlcPeriod.Increment = 100M;
            pageLocalPlcPeriod.Maximum = 86400000M;
            pageLocalPlcPeriod.Minimum = 100M;
            pageLocalPlcPeriod.Value = 1000M;
            pageLocalPlcPeriod.ValueChanged += pageLocalPlcPeriod_ValueChanged;
            //
            // pageLocalPlcSettings
            //
            pageLocalPlcSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageLocalPlcSettings.Location = new Point(989, 65);
            pageLocalPlcSettings.Name = "pageLocalPlcSettings";
            pageLocalPlcSettings.Size = new Size(86, 36);
            pageLocalPlcSettings.TabIndex = 9;
            pageLocalPlcSettings.BackColor = Color.White;
            pageLocalPlcSettings.Cursor = Cursors.Hand;
            pageLocalPlcSettings.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            pageLocalPlcSettings.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            pageLocalPlcSettings.FlatStyle = FlatStyle.Flat;
            pageLocalPlcSettings.ForeColor = Color.FromArgb(25, 43, 67);
            pageLocalPlcSettings.Text = "协议参数";
            pageLocalPlcSettings.UseVisualStyleBackColor = false;
            pageLocalPlcSettings.Click += pageLocalPlcSettings_Click;
            //
            // pageLocalPlcTest
            //
            pageLocalPlcTest.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageLocalPlcTest.Location = new Point(1085, 65);
            pageLocalPlcTest.Name = "pageLocalPlcTest";
            pageLocalPlcTest.Size = new Size(86, 36);
            pageLocalPlcTest.TabIndex = 10;
            pageLocalPlcTest.BackColor = Color.White;
            pageLocalPlcTest.Cursor = Cursors.Hand;
            pageLocalPlcTest.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            pageLocalPlcTest.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            pageLocalPlcTest.FlatStyle = FlatStyle.Flat;
            pageLocalPlcTest.ForeColor = Color.FromArgb(25, 43, 67);
            pageLocalPlcTest.Text = "测试连接";
            pageLocalPlcTest.UseVisualStyleBackColor = false;
            _tips.SetToolTip(pageLocalPlcTest, "使用当前驱动打开并释放测试连接，不读取点位。");
            pageLocalPlcTest.Click += pageLocalPlcTest_Click;
            //
            // pageLocalPlcConnect
            //
            pageLocalPlcConnect.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageLocalPlcConnect.Location = new Point(1181, 65);
            pageLocalPlcConnect.Name = "pageLocalPlcConnect";
            pageLocalPlcConnect.Size = new Size(94, 36);
            pageLocalPlcConnect.TabIndex = 11;
            pageLocalPlcConnect.BackColor = Color.FromArgb(37, 99, 235);
            pageLocalPlcConnect.Cursor = Cursors.Hand;
            pageLocalPlcConnect.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            pageLocalPlcConnect.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            pageLocalPlcConnect.FlatStyle = FlatStyle.Flat;
            pageLocalPlcConnect.ForeColor = Color.White;
            pageLocalPlcConnect.Text = "连接监控";
            pageLocalPlcConnect.UseVisualStyleBackColor = false;
            _tips.SetToolTip(pageLocalPlcConnect, "启动持续监控，离线后自动重连。");
            pageLocalPlcConnect.Click += pageLocalPlcConnect_Click;
            //
            // tabOtherPlc
            //
            tabOtherPlc.Controls.Add(pageOtherPlcConnectionTitle);
            tabOtherPlc.Controls.Add(pageOtherPlcCapability);
            tabOtherPlc.Controls.Add(pageOtherPlcStatus);
            tabOtherPlc.Controls.Add(pageOtherPlcEndpointFields);
            tabOtherPlc.Controls.Add(pageOtherPlcPortLabel);
            tabOtherPlc.Controls.Add(pageOtherPlcPort);
            tabOtherPlc.Controls.Add(pageOtherPlcPeriodLabel);
            tabOtherPlc.Controls.Add(pageOtherPlcPeriod);
            tabOtherPlc.Controls.Add(pageOtherPlcSettings);
            tabOtherPlc.Controls.Add(pageOtherPlcTest);
            tabOtherPlc.Controls.Add(pageOtherPlcConnect);
            tabOtherPlc.Location = new Point(4, 34);
            tabOtherPlc.Name = "tabOtherPlc";
            tabOtherPlc.Size = new Size(1292, 137);
            tabOtherPlc.TabIndex = 8;
            tabOtherPlc.Text = "其他 PLC";
            tabOtherPlc.BackColor = Color.White;
            //
            // pageOtherPlcConnectionTitle
            //
            pageOtherPlcConnectionTitle.Location = new Point(15, 9);
            pageOtherPlcConnectionTitle.Name = "pageOtherPlcConnectionTitle";
            pageOtherPlcConnectionTitle.Size = new Size(96, 30);
            pageOtherPlcConnectionTitle.TabIndex = 0;
            pageOtherPlcConnectionTitle.AutoEllipsis = true;
            pageOtherPlcConnectionTitle.ForeColor = Color.FromArgb(25, 43, 67);
            pageOtherPlcConnectionTitle.Text = "设备连接";
            pageOtherPlcConnectionTitle.TextAlign = ContentAlignment.MiddleLeft;
            pageOtherPlcConnectionTitle.UseMnemonic = false;
            pageOtherPlcConnectionTitle.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            //
            // pageOtherPlcCapability
            //
            pageOtherPlcCapability.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageOtherPlcCapability.Location = new Point(111, 9);
            pageOtherPlcCapability.Name = "pageOtherPlcCapability";
            pageOtherPlcCapability.Size = new Size(768, 30);
            pageOtherPlcCapability.TabIndex = 1;
            pageOtherPlcCapability.AutoEllipsis = true;
            pageOtherPlcCapability.ForeColor = Color.FromArgb(83, 105, 132);
            pageOtherPlcCapability.Text = "采集模式  ·  通信超时";
            pageOtherPlcCapability.TextAlign = ContentAlignment.MiddleLeft;
            pageOtherPlcCapability.UseMnemonic = false;
            //
            //
            //
            // pageOtherPlcStatus
            //
            pageOtherPlcStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageOtherPlcStatus.Location = new Point(1122, 9);
            pageOtherPlcStatus.Name = "pageOtherPlcStatus";
            pageOtherPlcStatus.Size = new Size(153, 30);
            pageOtherPlcStatus.TabIndex = 3;
            pageOtherPlcStatus.AutoEllipsis = true;
            pageOtherPlcStatus.ForeColor = Color.FromArgb(83, 105, 132);
            pageOtherPlcStatus.Text = "●  未连接";
            pageOtherPlcStatus.TextAlign = ContentAlignment.MiddleRight;
            pageOtherPlcStatus.UseMnemonic = false;
            pageOtherPlcStatus.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            //
            // pageOtherPlcEndpointFields
            //
            pageOtherPlcEndpointFields.ColumnCount = 2;
            pageOtherPlcEndpointFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            pageOtherPlcEndpointFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            pageOtherPlcEndpointFields.RowCount = 2;
            pageOtherPlcEndpointFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            pageOtherPlcEndpointFields.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pageOtherPlcEndpointFields.Controls.Add(pageOtherPlcDriverLabel, 0, 0);
            pageOtherPlcEndpointFields.Controls.Add(pageOtherPlcHostLabel, 1, 0);
            pageOtherPlcEndpointFields.Controls.Add(pageOtherPlcDriver, 0, 1);
            pageOtherPlcEndpointFields.Controls.Add(pageOtherPlcHost, 1, 1);
            pageOtherPlcEndpointFields.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageOtherPlcEndpointFields.Location = new Point(17, 45);
            pageOtherPlcEndpointFields.Name = "pageOtherPlcEndpointFields";
            pageOtherPlcEndpointFields.Size = new Size(755, 57);
            pageOtherPlcEndpointFields.TabIndex = 4;
            //
            // pageOtherPlcDriverLabel
            //
            pageOtherPlcDriverLabel.Location = new Point(0, 0);
            pageOtherPlcDriverLabel.Name = "pageOtherPlcDriverLabel";
            pageOtherPlcDriverLabel.Size = new Size(407, 24);
            pageOtherPlcDriverLabel.TabIndex = 0;
            pageOtherPlcDriverLabel.AutoEllipsis = true;
            pageOtherPlcDriverLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageOtherPlcDriverLabel.Text = "设备协议";
            pageOtherPlcDriverLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageOtherPlcDriverLabel.UseMnemonic = false;
            pageOtherPlcDriverLabel.Dock = DockStyle.Fill;
            pageOtherPlcDriverLabel.Margin = new Padding(0);
            //
            // pageOtherPlcHostLabel
            //
            pageOtherPlcHostLabel.Location = new Point(415, 0);
            pageOtherPlcHostLabel.Name = "pageOtherPlcHostLabel";
            pageOtherPlcHostLabel.Size = new Size(340, 24);
            pageOtherPlcHostLabel.TabIndex = 1;
            pageOtherPlcHostLabel.AutoEllipsis = true;
            pageOtherPlcHostLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageOtherPlcHostLabel.Text = "主机 / 地址";
            pageOtherPlcHostLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageOtherPlcHostLabel.UseMnemonic = false;
            pageOtherPlcHostLabel.Dock = DockStyle.Fill;
            pageOtherPlcHostLabel.Margin = new Padding(0);
            //
            // pageOtherPlcDriver
            //
            pageOtherPlcDriver.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageOtherPlcDriver.Location = new Point(0, 25);
            pageOtherPlcDriver.Name = "pageOtherPlcDriver";
            pageOtherPlcDriver.Size = new Size(405, 27);
            pageOtherPlcDriver.TabIndex = 2;
            pageOtherPlcDriver.DropDownStyle = ComboBoxStyle.DropDownList;
            pageOtherPlcDriver.FormattingEnabled = true;
            pageOtherPlcDriver.MaxDropDownItems = 14;
            pageOtherPlcDriver.ForeColor = Color.FromArgb(25, 43, 67);
            pageOtherPlcDriver.Margin = new Padding(0, 1, 10, 0);
            pageOtherPlcDriver.SelectedIndexChanged += pageOtherPlcDriver_SelectedIndexChanged;
            //
            // pageOtherPlcHost
            //
            pageOtherPlcHost.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageOtherPlcHost.Location = new Point(415, 25);
            pageOtherPlcHost.Name = "pageOtherPlcHost";
            pageOtherPlcHost.Size = new Size(340, 25);
            pageOtherPlcHost.TabIndex = 3;
            pageOtherPlcHost.ForeColor = Color.FromArgb(25, 43, 67);
            pageOtherPlcHost.Margin = new Padding(0, 1, 0, 0);
            //
            // pageOtherPlcPortLabel
            //
            pageOtherPlcPortLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageOtherPlcPortLabel.Location = new Point(782, 45);
            pageOtherPlcPortLabel.Name = "pageOtherPlcPortLabel";
            pageOtherPlcPortLabel.Size = new Size(86, 24);
            pageOtherPlcPortLabel.TabIndex = 5;
            pageOtherPlcPortLabel.AutoEllipsis = true;
            pageOtherPlcPortLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageOtherPlcPortLabel.Text = "端口";
            pageOtherPlcPortLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageOtherPlcPortLabel.UseMnemonic = false;
            //
            // pageOtherPlcPort
            //
            pageOtherPlcPort.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageOtherPlcPort.Location = new Point(782, 70);
            pageOtherPlcPort.Name = "pageOtherPlcPort";
            pageOtherPlcPort.Size = new Size(86, 25);
            pageOtherPlcPort.TabIndex = 6;
            pageOtherPlcPort.ForeColor = Color.FromArgb(25, 43, 67);
            pageOtherPlcPort.Increment = 1M;
            pageOtherPlcPort.Maximum = 3000000M;
            pageOtherPlcPort.Minimum = 0M;
            pageOtherPlcPort.Value = 0M;
            //
            // pageOtherPlcPeriodLabel
            //
            pageOtherPlcPeriodLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageOtherPlcPeriodLabel.Location = new Point(878, 45);
            pageOtherPlcPeriodLabel.Name = "pageOtherPlcPeriodLabel";
            pageOtherPlcPeriodLabel.Size = new Size(101, 24);
            pageOtherPlcPeriodLabel.TabIndex = 7;
            pageOtherPlcPeriodLabel.AutoEllipsis = true;
            pageOtherPlcPeriodLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageOtherPlcPeriodLabel.Text = "设备周期 ms";
            pageOtherPlcPeriodLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageOtherPlcPeriodLabel.UseMnemonic = false;
            //
            // pageOtherPlcPeriod
            //
            pageOtherPlcPeriod.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageOtherPlcPeriod.Location = new Point(878, 70);
            pageOtherPlcPeriod.Name = "pageOtherPlcPeriod";
            pageOtherPlcPeriod.Size = new Size(101, 25);
            pageOtherPlcPeriod.TabIndex = 8;
            pageOtherPlcPeriod.ForeColor = Color.FromArgb(25, 43, 67);
            pageOtherPlcPeriod.Increment = 100M;
            pageOtherPlcPeriod.Maximum = 86400000M;
            pageOtherPlcPeriod.Minimum = 100M;
            pageOtherPlcPeriod.Value = 1000M;
            pageOtherPlcPeriod.ValueChanged += pageOtherPlcPeriod_ValueChanged;
            //
            // pageOtherPlcSettings
            //
            pageOtherPlcSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageOtherPlcSettings.Location = new Point(989, 65);
            pageOtherPlcSettings.Name = "pageOtherPlcSettings";
            pageOtherPlcSettings.Size = new Size(86, 36);
            pageOtherPlcSettings.TabIndex = 9;
            pageOtherPlcSettings.BackColor = Color.White;
            pageOtherPlcSettings.Cursor = Cursors.Hand;
            pageOtherPlcSettings.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            pageOtherPlcSettings.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            pageOtherPlcSettings.FlatStyle = FlatStyle.Flat;
            pageOtherPlcSettings.ForeColor = Color.FromArgb(25, 43, 67);
            pageOtherPlcSettings.Text = "协议参数";
            pageOtherPlcSettings.UseVisualStyleBackColor = false;
            pageOtherPlcSettings.Click += pageOtherPlcSettings_Click;
            //
            // pageOtherPlcTest
            //
            pageOtherPlcTest.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageOtherPlcTest.Location = new Point(1085, 65);
            pageOtherPlcTest.Name = "pageOtherPlcTest";
            pageOtherPlcTest.Size = new Size(86, 36);
            pageOtherPlcTest.TabIndex = 10;
            pageOtherPlcTest.BackColor = Color.White;
            pageOtherPlcTest.Cursor = Cursors.Hand;
            pageOtherPlcTest.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            pageOtherPlcTest.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            pageOtherPlcTest.FlatStyle = FlatStyle.Flat;
            pageOtherPlcTest.ForeColor = Color.FromArgb(25, 43, 67);
            pageOtherPlcTest.Text = "测试连接";
            pageOtherPlcTest.UseVisualStyleBackColor = false;
            _tips.SetToolTip(pageOtherPlcTest, "使用当前驱动打开并释放测试连接，不读取点位。");
            pageOtherPlcTest.Click += pageOtherPlcTest_Click;
            //
            // pageOtherPlcConnect
            //
            pageOtherPlcConnect.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageOtherPlcConnect.Location = new Point(1181, 65);
            pageOtherPlcConnect.Name = "pageOtherPlcConnect";
            pageOtherPlcConnect.Size = new Size(94, 36);
            pageOtherPlcConnect.TabIndex = 11;
            pageOtherPlcConnect.BackColor = Color.FromArgb(37, 99, 235);
            pageOtherPlcConnect.Cursor = Cursors.Hand;
            pageOtherPlcConnect.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            pageOtherPlcConnect.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            pageOtherPlcConnect.FlatStyle = FlatStyle.Flat;
            pageOtherPlcConnect.ForeColor = Color.White;
            pageOtherPlcConnect.Text = "连接监控";
            pageOtherPlcConnect.UseVisualStyleBackColor = false;
            _tips.SetToolTip(pageOtherPlcConnect, "启动持续监控，离线后自动重连。");
            pageOtherPlcConnect.Click += pageOtherPlcConnect_Click;
            //
            // tabRobot
            //
            tabRobot.Controls.Add(pageRobotConnectionTitle);
            tabRobot.Controls.Add(pageRobotCapability);
            tabRobot.Controls.Add(pageRobotStatus);
            tabRobot.Controls.Add(pageRobotEndpointFields);
            tabRobot.Controls.Add(pageRobotPortLabel);
            tabRobot.Controls.Add(pageRobotPort);
            tabRobot.Controls.Add(pageRobotPeriodLabel);
            tabRobot.Controls.Add(pageRobotPeriod);
            tabRobot.Controls.Add(pageRobotSettings);
            tabRobot.Controls.Add(pageRobotTest);
            tabRobot.Controls.Add(pageRobotConnect);
            tabRobot.Location = new Point(4, 34);
            tabRobot.Name = "tabRobot";
            tabRobot.Size = new Size(1292, 137);
            tabRobot.TabIndex = 9;
            tabRobot.Text = "机器人";
            tabRobot.BackColor = Color.White;
            //
            // pageRobotConnectionTitle
            //
            pageRobotConnectionTitle.Location = new Point(15, 9);
            pageRobotConnectionTitle.Name = "pageRobotConnectionTitle";
            pageRobotConnectionTitle.Size = new Size(96, 30);
            pageRobotConnectionTitle.TabIndex = 0;
            pageRobotConnectionTitle.AutoEllipsis = true;
            pageRobotConnectionTitle.ForeColor = Color.FromArgb(25, 43, 67);
            pageRobotConnectionTitle.Text = "设备连接";
            pageRobotConnectionTitle.TextAlign = ContentAlignment.MiddleLeft;
            pageRobotConnectionTitle.UseMnemonic = false;
            pageRobotConnectionTitle.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            //
            // pageRobotCapability
            //
            pageRobotCapability.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageRobotCapability.Location = new Point(111, 9);
            pageRobotCapability.Name = "pageRobotCapability";
            pageRobotCapability.Size = new Size(768, 30);
            pageRobotCapability.TabIndex = 1;
            pageRobotCapability.AutoEllipsis = true;
            pageRobotCapability.ForeColor = Color.FromArgb(83, 105, 132);
            pageRobotCapability.Text = "采集模式  ·  通信超时";
            pageRobotCapability.TextAlign = ContentAlignment.MiddleLeft;
            pageRobotCapability.UseMnemonic = false;
            //
            //
            //
            // pageRobotStatus
            //
            pageRobotStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageRobotStatus.Location = new Point(1122, 9);
            pageRobotStatus.Name = "pageRobotStatus";
            pageRobotStatus.Size = new Size(153, 30);
            pageRobotStatus.TabIndex = 3;
            pageRobotStatus.AutoEllipsis = true;
            pageRobotStatus.ForeColor = Color.FromArgb(83, 105, 132);
            pageRobotStatus.Text = "●  未连接";
            pageRobotStatus.TextAlign = ContentAlignment.MiddleRight;
            pageRobotStatus.UseMnemonic = false;
            pageRobotStatus.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            //
            // pageRobotEndpointFields
            //
            pageRobotEndpointFields.ColumnCount = 2;
            pageRobotEndpointFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            pageRobotEndpointFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            pageRobotEndpointFields.RowCount = 2;
            pageRobotEndpointFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            pageRobotEndpointFields.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pageRobotEndpointFields.Controls.Add(pageRobotDriverLabel, 0, 0);
            pageRobotEndpointFields.Controls.Add(pageRobotHostLabel, 1, 0);
            pageRobotEndpointFields.Controls.Add(pageRobotDriver, 0, 1);
            pageRobotEndpointFields.Controls.Add(pageRobotHost, 1, 1);
            pageRobotEndpointFields.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageRobotEndpointFields.Location = new Point(17, 45);
            pageRobotEndpointFields.Name = "pageRobotEndpointFields";
            pageRobotEndpointFields.Size = new Size(755, 57);
            pageRobotEndpointFields.TabIndex = 4;
            //
            // pageRobotDriverLabel
            //
            pageRobotDriverLabel.Location = new Point(0, 0);
            pageRobotDriverLabel.Name = "pageRobotDriverLabel";
            pageRobotDriverLabel.Size = new Size(407, 24);
            pageRobotDriverLabel.TabIndex = 0;
            pageRobotDriverLabel.AutoEllipsis = true;
            pageRobotDriverLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageRobotDriverLabel.Text = "设备协议";
            pageRobotDriverLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageRobotDriverLabel.UseMnemonic = false;
            pageRobotDriverLabel.Dock = DockStyle.Fill;
            pageRobotDriverLabel.Margin = new Padding(0);
            //
            // pageRobotHostLabel
            //
            pageRobotHostLabel.Location = new Point(415, 0);
            pageRobotHostLabel.Name = "pageRobotHostLabel";
            pageRobotHostLabel.Size = new Size(340, 24);
            pageRobotHostLabel.TabIndex = 1;
            pageRobotHostLabel.AutoEllipsis = true;
            pageRobotHostLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageRobotHostLabel.Text = "主机 / 地址";
            pageRobotHostLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageRobotHostLabel.UseMnemonic = false;
            pageRobotHostLabel.Dock = DockStyle.Fill;
            pageRobotHostLabel.Margin = new Padding(0);
            //
            // pageRobotDriver
            //
            pageRobotDriver.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageRobotDriver.Location = new Point(0, 25);
            pageRobotDriver.Name = "pageRobotDriver";
            pageRobotDriver.Size = new Size(405, 27);
            pageRobotDriver.TabIndex = 2;
            pageRobotDriver.DropDownStyle = ComboBoxStyle.DropDownList;
            pageRobotDriver.FormattingEnabled = true;
            pageRobotDriver.MaxDropDownItems = 14;
            pageRobotDriver.ForeColor = Color.FromArgb(25, 43, 67);
            pageRobotDriver.Margin = new Padding(0, 1, 10, 0);
            pageRobotDriver.SelectedIndexChanged += pageRobotDriver_SelectedIndexChanged;
            //
            // pageRobotHost
            //
            pageRobotHost.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageRobotHost.Location = new Point(415, 25);
            pageRobotHost.Name = "pageRobotHost";
            pageRobotHost.Size = new Size(340, 25);
            pageRobotHost.TabIndex = 3;
            pageRobotHost.ForeColor = Color.FromArgb(25, 43, 67);
            pageRobotHost.Margin = new Padding(0, 1, 0, 0);
            //
            // pageRobotPortLabel
            //
            pageRobotPortLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageRobotPortLabel.Location = new Point(782, 45);
            pageRobotPortLabel.Name = "pageRobotPortLabel";
            pageRobotPortLabel.Size = new Size(86, 24);
            pageRobotPortLabel.TabIndex = 5;
            pageRobotPortLabel.AutoEllipsis = true;
            pageRobotPortLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageRobotPortLabel.Text = "端口";
            pageRobotPortLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageRobotPortLabel.UseMnemonic = false;
            //
            // pageRobotPort
            //
            pageRobotPort.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageRobotPort.Location = new Point(782, 70);
            pageRobotPort.Name = "pageRobotPort";
            pageRobotPort.Size = new Size(86, 25);
            pageRobotPort.TabIndex = 6;
            pageRobotPort.ForeColor = Color.FromArgb(25, 43, 67);
            pageRobotPort.Increment = 1M;
            pageRobotPort.Maximum = 3000000M;
            pageRobotPort.Minimum = 0M;
            pageRobotPort.Value = 0M;
            //
            // pageRobotPeriodLabel
            //
            pageRobotPeriodLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageRobotPeriodLabel.Location = new Point(878, 45);
            pageRobotPeriodLabel.Name = "pageRobotPeriodLabel";
            pageRobotPeriodLabel.Size = new Size(101, 24);
            pageRobotPeriodLabel.TabIndex = 7;
            pageRobotPeriodLabel.AutoEllipsis = true;
            pageRobotPeriodLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageRobotPeriodLabel.Text = "设备周期 ms";
            pageRobotPeriodLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageRobotPeriodLabel.UseMnemonic = false;
            //
            // pageRobotPeriod
            //
            pageRobotPeriod.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageRobotPeriod.Location = new Point(878, 70);
            pageRobotPeriod.Name = "pageRobotPeriod";
            pageRobotPeriod.Size = new Size(101, 25);
            pageRobotPeriod.TabIndex = 8;
            pageRobotPeriod.ForeColor = Color.FromArgb(25, 43, 67);
            pageRobotPeriod.Increment = 100M;
            pageRobotPeriod.Maximum = 86400000M;
            pageRobotPeriod.Minimum = 100M;
            pageRobotPeriod.Value = 1000M;
            pageRobotPeriod.ValueChanged += pageRobotPeriod_ValueChanged;
            //
            // pageRobotSettings
            //
            pageRobotSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageRobotSettings.Location = new Point(989, 65);
            pageRobotSettings.Name = "pageRobotSettings";
            pageRobotSettings.Size = new Size(86, 36);
            pageRobotSettings.TabIndex = 9;
            pageRobotSettings.BackColor = Color.White;
            pageRobotSettings.Cursor = Cursors.Hand;
            pageRobotSettings.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            pageRobotSettings.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            pageRobotSettings.FlatStyle = FlatStyle.Flat;
            pageRobotSettings.ForeColor = Color.FromArgb(25, 43, 67);
            pageRobotSettings.Text = "协议参数";
            pageRobotSettings.UseVisualStyleBackColor = false;
            pageRobotSettings.Click += pageRobotSettings_Click;
            //
            // pageRobotTest
            //
            pageRobotTest.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageRobotTest.Location = new Point(1085, 65);
            pageRobotTest.Name = "pageRobotTest";
            pageRobotTest.Size = new Size(86, 36);
            pageRobotTest.TabIndex = 10;
            pageRobotTest.BackColor = Color.White;
            pageRobotTest.Cursor = Cursors.Hand;
            pageRobotTest.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            pageRobotTest.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            pageRobotTest.FlatStyle = FlatStyle.Flat;
            pageRobotTest.ForeColor = Color.FromArgb(25, 43, 67);
            pageRobotTest.Text = "测试连接";
            pageRobotTest.UseVisualStyleBackColor = false;
            _tips.SetToolTip(pageRobotTest, "使用当前驱动打开并释放测试连接，不读取点位。");
            pageRobotTest.Click += pageRobotTest_Click;
            //
            // pageRobotConnect
            //
            pageRobotConnect.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageRobotConnect.Location = new Point(1181, 65);
            pageRobotConnect.Name = "pageRobotConnect";
            pageRobotConnect.Size = new Size(94, 36);
            pageRobotConnect.TabIndex = 11;
            pageRobotConnect.BackColor = Color.FromArgb(37, 99, 235);
            pageRobotConnect.Cursor = Cursors.Hand;
            pageRobotConnect.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            pageRobotConnect.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            pageRobotConnect.FlatStyle = FlatStyle.Flat;
            pageRobotConnect.ForeColor = Color.White;
            pageRobotConnect.Text = "连接监控";
            pageRobotConnect.UseVisualStyleBackColor = false;
            _tips.SetToolTip(pageRobotConnect, "启动持续监控，离线后自动重连。");
            pageRobotConnect.Click += pageRobotConnect_Click;
            //
            // tabIndustrial
            //
            tabIndustrial.Controls.Add(pageIndustrialConnectionTitle);
            tabIndustrial.Controls.Add(pageIndustrialCapability);
            tabIndustrial.Controls.Add(pageIndustrialStatus);
            tabIndustrial.Controls.Add(pageIndustrialEndpointFields);
            tabIndustrial.Controls.Add(pageIndustrialPortLabel);
            tabIndustrial.Controls.Add(pageIndustrialPort);
            tabIndustrial.Controls.Add(pageIndustrialPeriodLabel);
            tabIndustrial.Controls.Add(pageIndustrialPeriod);
            tabIndustrial.Controls.Add(pageIndustrialSettings);
            tabIndustrial.Controls.Add(pageIndustrialTest);
            tabIndustrial.Controls.Add(pageIndustrialConnect);
            tabIndustrial.Location = new Point(4, 34);
            tabIndustrial.Name = "tabIndustrial";
            tabIndustrial.Size = new Size(1292, 137);
            tabIndustrial.TabIndex = 10;
            tabIndustrial.Text = "工业互联";
            tabIndustrial.BackColor = Color.White;
            //
            // pageIndustrialConnectionTitle
            //
            pageIndustrialConnectionTitle.Location = new Point(15, 9);
            pageIndustrialConnectionTitle.Name = "pageIndustrialConnectionTitle";
            pageIndustrialConnectionTitle.Size = new Size(96, 30);
            pageIndustrialConnectionTitle.TabIndex = 0;
            pageIndustrialConnectionTitle.AutoEllipsis = true;
            pageIndustrialConnectionTitle.ForeColor = Color.FromArgb(25, 43, 67);
            pageIndustrialConnectionTitle.Text = "设备连接";
            pageIndustrialConnectionTitle.TextAlign = ContentAlignment.MiddleLeft;
            pageIndustrialConnectionTitle.UseMnemonic = false;
            pageIndustrialConnectionTitle.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            //
            // pageIndustrialCapability
            //
            pageIndustrialCapability.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageIndustrialCapability.Location = new Point(111, 9);
            pageIndustrialCapability.Name = "pageIndustrialCapability";
            pageIndustrialCapability.Size = new Size(768, 30);
            pageIndustrialCapability.TabIndex = 1;
            pageIndustrialCapability.AutoEllipsis = true;
            pageIndustrialCapability.ForeColor = Color.FromArgb(83, 105, 132);
            pageIndustrialCapability.Text = "采集模式  ·  通信超时";
            pageIndustrialCapability.TextAlign = ContentAlignment.MiddleLeft;
            pageIndustrialCapability.UseMnemonic = false;
            //
            //
            //
            // pageIndustrialStatus
            //
            pageIndustrialStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageIndustrialStatus.Location = new Point(1122, 9);
            pageIndustrialStatus.Name = "pageIndustrialStatus";
            pageIndustrialStatus.Size = new Size(153, 30);
            pageIndustrialStatus.TabIndex = 3;
            pageIndustrialStatus.AutoEllipsis = true;
            pageIndustrialStatus.ForeColor = Color.FromArgb(83, 105, 132);
            pageIndustrialStatus.Text = "●  未连接";
            pageIndustrialStatus.TextAlign = ContentAlignment.MiddleRight;
            pageIndustrialStatus.UseMnemonic = false;
            pageIndustrialStatus.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            //
            // pageIndustrialEndpointFields
            //
            pageIndustrialEndpointFields.ColumnCount = 2;
            pageIndustrialEndpointFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            pageIndustrialEndpointFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            pageIndustrialEndpointFields.RowCount = 2;
            pageIndustrialEndpointFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            pageIndustrialEndpointFields.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pageIndustrialEndpointFields.Controls.Add(pageIndustrialDriverLabel, 0, 0);
            pageIndustrialEndpointFields.Controls.Add(pageIndustrialHostLabel, 1, 0);
            pageIndustrialEndpointFields.Controls.Add(pageIndustrialDriver, 0, 1);
            pageIndustrialEndpointFields.Controls.Add(pageIndustrialHost, 1, 1);
            pageIndustrialEndpointFields.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageIndustrialEndpointFields.Location = new Point(17, 45);
            pageIndustrialEndpointFields.Name = "pageIndustrialEndpointFields";
            pageIndustrialEndpointFields.Size = new Size(755, 57);
            pageIndustrialEndpointFields.TabIndex = 4;
            //
            // pageIndustrialDriverLabel
            //
            pageIndustrialDriverLabel.Location = new Point(0, 0);
            pageIndustrialDriverLabel.Name = "pageIndustrialDriverLabel";
            pageIndustrialDriverLabel.Size = new Size(407, 24);
            pageIndustrialDriverLabel.TabIndex = 0;
            pageIndustrialDriverLabel.AutoEllipsis = true;
            pageIndustrialDriverLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageIndustrialDriverLabel.Text = "设备协议";
            pageIndustrialDriverLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageIndustrialDriverLabel.UseMnemonic = false;
            pageIndustrialDriverLabel.Dock = DockStyle.Fill;
            pageIndustrialDriverLabel.Margin = new Padding(0);
            //
            // pageIndustrialHostLabel
            //
            pageIndustrialHostLabel.Location = new Point(415, 0);
            pageIndustrialHostLabel.Name = "pageIndustrialHostLabel";
            pageIndustrialHostLabel.Size = new Size(340, 24);
            pageIndustrialHostLabel.TabIndex = 1;
            pageIndustrialHostLabel.AutoEllipsis = true;
            pageIndustrialHostLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageIndustrialHostLabel.Text = "主机 / 地址";
            pageIndustrialHostLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageIndustrialHostLabel.UseMnemonic = false;
            pageIndustrialHostLabel.Dock = DockStyle.Fill;
            pageIndustrialHostLabel.Margin = new Padding(0);
            //
            // pageIndustrialDriver
            //
            pageIndustrialDriver.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageIndustrialDriver.Location = new Point(0, 25);
            pageIndustrialDriver.Name = "pageIndustrialDriver";
            pageIndustrialDriver.Size = new Size(405, 27);
            pageIndustrialDriver.TabIndex = 2;
            pageIndustrialDriver.DropDownStyle = ComboBoxStyle.DropDownList;
            pageIndustrialDriver.FormattingEnabled = true;
            pageIndustrialDriver.MaxDropDownItems = 14;
            pageIndustrialDriver.ForeColor = Color.FromArgb(25, 43, 67);
            pageIndustrialDriver.Margin = new Padding(0, 1, 10, 0);
            pageIndustrialDriver.SelectedIndexChanged += pageIndustrialDriver_SelectedIndexChanged;
            //
            // pageIndustrialHost
            //
            pageIndustrialHost.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageIndustrialHost.Location = new Point(415, 25);
            pageIndustrialHost.Name = "pageIndustrialHost";
            pageIndustrialHost.Size = new Size(340, 25);
            pageIndustrialHost.TabIndex = 3;
            pageIndustrialHost.ForeColor = Color.FromArgb(25, 43, 67);
            pageIndustrialHost.Margin = new Padding(0, 1, 0, 0);
            //
            // pageIndustrialPortLabel
            //
            pageIndustrialPortLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageIndustrialPortLabel.Location = new Point(782, 45);
            pageIndustrialPortLabel.Name = "pageIndustrialPortLabel";
            pageIndustrialPortLabel.Size = new Size(86, 24);
            pageIndustrialPortLabel.TabIndex = 5;
            pageIndustrialPortLabel.AutoEllipsis = true;
            pageIndustrialPortLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageIndustrialPortLabel.Text = "端口";
            pageIndustrialPortLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageIndustrialPortLabel.UseMnemonic = false;
            //
            // pageIndustrialPort
            //
            pageIndustrialPort.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageIndustrialPort.Location = new Point(782, 70);
            pageIndustrialPort.Name = "pageIndustrialPort";
            pageIndustrialPort.Size = new Size(86, 25);
            pageIndustrialPort.TabIndex = 6;
            pageIndustrialPort.ForeColor = Color.FromArgb(25, 43, 67);
            pageIndustrialPort.Increment = 1M;
            pageIndustrialPort.Maximum = 3000000M;
            pageIndustrialPort.Minimum = 0M;
            pageIndustrialPort.Value = 0M;
            //
            // pageIndustrialPeriodLabel
            //
            pageIndustrialPeriodLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageIndustrialPeriodLabel.Location = new Point(878, 45);
            pageIndustrialPeriodLabel.Name = "pageIndustrialPeriodLabel";
            pageIndustrialPeriodLabel.Size = new Size(101, 24);
            pageIndustrialPeriodLabel.TabIndex = 7;
            pageIndustrialPeriodLabel.AutoEllipsis = true;
            pageIndustrialPeriodLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageIndustrialPeriodLabel.Text = "设备周期 ms";
            pageIndustrialPeriodLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageIndustrialPeriodLabel.UseMnemonic = false;
            //
            // pageIndustrialPeriod
            //
            pageIndustrialPeriod.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageIndustrialPeriod.Location = new Point(878, 70);
            pageIndustrialPeriod.Name = "pageIndustrialPeriod";
            pageIndustrialPeriod.Size = new Size(101, 25);
            pageIndustrialPeriod.TabIndex = 8;
            pageIndustrialPeriod.ForeColor = Color.FromArgb(25, 43, 67);
            pageIndustrialPeriod.Increment = 100M;
            pageIndustrialPeriod.Maximum = 86400000M;
            pageIndustrialPeriod.Minimum = 100M;
            pageIndustrialPeriod.Value = 1000M;
            pageIndustrialPeriod.ValueChanged += pageIndustrialPeriod_ValueChanged;
            //
            // pageIndustrialSettings
            //
            pageIndustrialSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageIndustrialSettings.Location = new Point(989, 65);
            pageIndustrialSettings.Name = "pageIndustrialSettings";
            pageIndustrialSettings.Size = new Size(86, 36);
            pageIndustrialSettings.TabIndex = 9;
            pageIndustrialSettings.BackColor = Color.White;
            pageIndustrialSettings.Cursor = Cursors.Hand;
            pageIndustrialSettings.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            pageIndustrialSettings.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            pageIndustrialSettings.FlatStyle = FlatStyle.Flat;
            pageIndustrialSettings.ForeColor = Color.FromArgb(25, 43, 67);
            pageIndustrialSettings.Text = "协议参数";
            pageIndustrialSettings.UseVisualStyleBackColor = false;
            pageIndustrialSettings.Click += pageIndustrialSettings_Click;
            //
            // pageIndustrialTest
            //
            pageIndustrialTest.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageIndustrialTest.Location = new Point(1085, 65);
            pageIndustrialTest.Name = "pageIndustrialTest";
            pageIndustrialTest.Size = new Size(86, 36);
            pageIndustrialTest.TabIndex = 10;
            pageIndustrialTest.BackColor = Color.White;
            pageIndustrialTest.Cursor = Cursors.Hand;
            pageIndustrialTest.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            pageIndustrialTest.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            pageIndustrialTest.FlatStyle = FlatStyle.Flat;
            pageIndustrialTest.ForeColor = Color.FromArgb(25, 43, 67);
            pageIndustrialTest.Text = "测试连接";
            pageIndustrialTest.UseVisualStyleBackColor = false;
            _tips.SetToolTip(pageIndustrialTest, "使用当前驱动打开并释放测试连接，不读取点位。");
            pageIndustrialTest.Click += pageIndustrialTest_Click;
            //
            // pageIndustrialConnect
            //
            pageIndustrialConnect.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageIndustrialConnect.Location = new Point(1181, 65);
            pageIndustrialConnect.Name = "pageIndustrialConnect";
            pageIndustrialConnect.Size = new Size(94, 36);
            pageIndustrialConnect.TabIndex = 11;
            pageIndustrialConnect.BackColor = Color.FromArgb(37, 99, 235);
            pageIndustrialConnect.Cursor = Cursors.Hand;
            pageIndustrialConnect.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            pageIndustrialConnect.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            pageIndustrialConnect.FlatStyle = FlatStyle.Flat;
            pageIndustrialConnect.ForeColor = Color.White;
            pageIndustrialConnect.Text = "连接监控";
            pageIndustrialConnect.UseVisualStyleBackColor = false;
            _tips.SetToolTip(pageIndustrialConnect, "启动持续监控，离线后自动重连。");
            pageIndustrialConnect.Click += pageIndustrialConnect_Click;
            //
            // tabMeter
            //
            tabMeter.Controls.Add(pageMeterConnectionTitle);
            tabMeter.Controls.Add(pageMeterCapability);
            tabMeter.Controls.Add(pageMeterStatus);
            tabMeter.Controls.Add(pageMeterEndpointFields);
            tabMeter.Controls.Add(pageMeterPortLabel);
            tabMeter.Controls.Add(pageMeterPort);
            tabMeter.Controls.Add(pageMeterPeriodLabel);
            tabMeter.Controls.Add(pageMeterPeriod);
            tabMeter.Controls.Add(pageMeterSettings);
            tabMeter.Controls.Add(pageMeterTest);
            tabMeter.Controls.Add(pageMeterConnect);
            tabMeter.Location = new Point(4, 34);
            tabMeter.Name = "tabMeter";
            tabMeter.Size = new Size(1292, 137);
            tabMeter.TabIndex = 11;
            tabMeter.Text = "仪表与驱动";
            tabMeter.BackColor = Color.White;
            //
            // pageMeterConnectionTitle
            //
            pageMeterConnectionTitle.Location = new Point(15, 9);
            pageMeterConnectionTitle.Name = "pageMeterConnectionTitle";
            pageMeterConnectionTitle.Size = new Size(96, 30);
            pageMeterConnectionTitle.TabIndex = 0;
            pageMeterConnectionTitle.AutoEllipsis = true;
            pageMeterConnectionTitle.ForeColor = Color.FromArgb(25, 43, 67);
            pageMeterConnectionTitle.Text = "设备连接";
            pageMeterConnectionTitle.TextAlign = ContentAlignment.MiddleLeft;
            pageMeterConnectionTitle.UseMnemonic = false;
            pageMeterConnectionTitle.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            //
            // pageMeterCapability
            //
            pageMeterCapability.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageMeterCapability.Location = new Point(111, 9);
            pageMeterCapability.Name = "pageMeterCapability";
            pageMeterCapability.Size = new Size(768, 30);
            pageMeterCapability.TabIndex = 1;
            pageMeterCapability.AutoEllipsis = true;
            pageMeterCapability.ForeColor = Color.FromArgb(83, 105, 132);
            pageMeterCapability.Text = "采集模式  ·  通信超时";
            pageMeterCapability.TextAlign = ContentAlignment.MiddleLeft;
            pageMeterCapability.UseMnemonic = false;
            //
            //
            //
            // pageMeterStatus
            //
            pageMeterStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageMeterStatus.Location = new Point(1122, 9);
            pageMeterStatus.Name = "pageMeterStatus";
            pageMeterStatus.Size = new Size(153, 30);
            pageMeterStatus.TabIndex = 3;
            pageMeterStatus.AutoEllipsis = true;
            pageMeterStatus.ForeColor = Color.FromArgb(83, 105, 132);
            pageMeterStatus.Text = "●  未连接";
            pageMeterStatus.TextAlign = ContentAlignment.MiddleRight;
            pageMeterStatus.UseMnemonic = false;
            pageMeterStatus.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            //
            // pageMeterEndpointFields
            //
            pageMeterEndpointFields.ColumnCount = 2;
            pageMeterEndpointFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            pageMeterEndpointFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            pageMeterEndpointFields.RowCount = 2;
            pageMeterEndpointFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            pageMeterEndpointFields.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pageMeterEndpointFields.Controls.Add(pageMeterDriverLabel, 0, 0);
            pageMeterEndpointFields.Controls.Add(pageMeterHostLabel, 1, 0);
            pageMeterEndpointFields.Controls.Add(pageMeterDriver, 0, 1);
            pageMeterEndpointFields.Controls.Add(pageMeterHost, 1, 1);
            pageMeterEndpointFields.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageMeterEndpointFields.Location = new Point(17, 45);
            pageMeterEndpointFields.Name = "pageMeterEndpointFields";
            pageMeterEndpointFields.Size = new Size(755, 57);
            pageMeterEndpointFields.TabIndex = 4;
            //
            // pageMeterDriverLabel
            //
            pageMeterDriverLabel.Location = new Point(0, 0);
            pageMeterDriverLabel.Name = "pageMeterDriverLabel";
            pageMeterDriverLabel.Size = new Size(407, 24);
            pageMeterDriverLabel.TabIndex = 0;
            pageMeterDriverLabel.AutoEllipsis = true;
            pageMeterDriverLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageMeterDriverLabel.Text = "设备协议";
            pageMeterDriverLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageMeterDriverLabel.UseMnemonic = false;
            pageMeterDriverLabel.Dock = DockStyle.Fill;
            pageMeterDriverLabel.Margin = new Padding(0);
            //
            // pageMeterHostLabel
            //
            pageMeterHostLabel.Location = new Point(415, 0);
            pageMeterHostLabel.Name = "pageMeterHostLabel";
            pageMeterHostLabel.Size = new Size(340, 24);
            pageMeterHostLabel.TabIndex = 1;
            pageMeterHostLabel.AutoEllipsis = true;
            pageMeterHostLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageMeterHostLabel.Text = "主机 / 地址";
            pageMeterHostLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageMeterHostLabel.UseMnemonic = false;
            pageMeterHostLabel.Dock = DockStyle.Fill;
            pageMeterHostLabel.Margin = new Padding(0);
            //
            // pageMeterDriver
            //
            pageMeterDriver.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageMeterDriver.Location = new Point(0, 25);
            pageMeterDriver.Name = "pageMeterDriver";
            pageMeterDriver.Size = new Size(405, 27);
            pageMeterDriver.TabIndex = 2;
            pageMeterDriver.DropDownStyle = ComboBoxStyle.DropDownList;
            pageMeterDriver.FormattingEnabled = true;
            pageMeterDriver.MaxDropDownItems = 14;
            pageMeterDriver.ForeColor = Color.FromArgb(25, 43, 67);
            pageMeterDriver.Margin = new Padding(0, 1, 10, 0);
            pageMeterDriver.SelectedIndexChanged += pageMeterDriver_SelectedIndexChanged;
            //
            // pageMeterHost
            //
            pageMeterHost.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageMeterHost.Location = new Point(415, 25);
            pageMeterHost.Name = "pageMeterHost";
            pageMeterHost.Size = new Size(340, 25);
            pageMeterHost.TabIndex = 3;
            pageMeterHost.ForeColor = Color.FromArgb(25, 43, 67);
            pageMeterHost.Margin = new Padding(0, 1, 0, 0);
            //
            // pageMeterPortLabel
            //
            pageMeterPortLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageMeterPortLabel.Location = new Point(782, 45);
            pageMeterPortLabel.Name = "pageMeterPortLabel";
            pageMeterPortLabel.Size = new Size(86, 24);
            pageMeterPortLabel.TabIndex = 5;
            pageMeterPortLabel.AutoEllipsis = true;
            pageMeterPortLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageMeterPortLabel.Text = "端口";
            pageMeterPortLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageMeterPortLabel.UseMnemonic = false;
            //
            // pageMeterPort
            //
            pageMeterPort.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageMeterPort.Location = new Point(782, 70);
            pageMeterPort.Name = "pageMeterPort";
            pageMeterPort.Size = new Size(86, 25);
            pageMeterPort.TabIndex = 6;
            pageMeterPort.ForeColor = Color.FromArgb(25, 43, 67);
            pageMeterPort.Increment = 1M;
            pageMeterPort.Maximum = 3000000M;
            pageMeterPort.Minimum = 0M;
            pageMeterPort.Value = 0M;
            //
            // pageMeterPeriodLabel
            //
            pageMeterPeriodLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageMeterPeriodLabel.Location = new Point(878, 45);
            pageMeterPeriodLabel.Name = "pageMeterPeriodLabel";
            pageMeterPeriodLabel.Size = new Size(101, 24);
            pageMeterPeriodLabel.TabIndex = 7;
            pageMeterPeriodLabel.AutoEllipsis = true;
            pageMeterPeriodLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageMeterPeriodLabel.Text = "设备周期 ms";
            pageMeterPeriodLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageMeterPeriodLabel.UseMnemonic = false;
            //
            // pageMeterPeriod
            //
            pageMeterPeriod.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageMeterPeriod.Location = new Point(878, 70);
            pageMeterPeriod.Name = "pageMeterPeriod";
            pageMeterPeriod.Size = new Size(101, 25);
            pageMeterPeriod.TabIndex = 8;
            pageMeterPeriod.ForeColor = Color.FromArgb(25, 43, 67);
            pageMeterPeriod.Increment = 100M;
            pageMeterPeriod.Maximum = 86400000M;
            pageMeterPeriod.Minimum = 100M;
            pageMeterPeriod.Value = 1000M;
            pageMeterPeriod.ValueChanged += pageMeterPeriod_ValueChanged;
            //
            // pageMeterSettings
            //
            pageMeterSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageMeterSettings.Location = new Point(989, 65);
            pageMeterSettings.Name = "pageMeterSettings";
            pageMeterSettings.Size = new Size(86, 36);
            pageMeterSettings.TabIndex = 9;
            pageMeterSettings.BackColor = Color.White;
            pageMeterSettings.Cursor = Cursors.Hand;
            pageMeterSettings.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            pageMeterSettings.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            pageMeterSettings.FlatStyle = FlatStyle.Flat;
            pageMeterSettings.ForeColor = Color.FromArgb(25, 43, 67);
            pageMeterSettings.Text = "协议参数";
            pageMeterSettings.UseVisualStyleBackColor = false;
            pageMeterSettings.Click += pageMeterSettings_Click;
            //
            // pageMeterTest
            //
            pageMeterTest.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageMeterTest.Location = new Point(1085, 65);
            pageMeterTest.Name = "pageMeterTest";
            pageMeterTest.Size = new Size(86, 36);
            pageMeterTest.TabIndex = 10;
            pageMeterTest.BackColor = Color.White;
            pageMeterTest.Cursor = Cursors.Hand;
            pageMeterTest.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            pageMeterTest.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            pageMeterTest.FlatStyle = FlatStyle.Flat;
            pageMeterTest.ForeColor = Color.FromArgb(25, 43, 67);
            pageMeterTest.Text = "测试连接";
            pageMeterTest.UseVisualStyleBackColor = false;
            _tips.SetToolTip(pageMeterTest, "使用当前驱动打开并释放测试连接，不读取点位。");
            pageMeterTest.Click += pageMeterTest_Click;
            //
            // pageMeterConnect
            //
            pageMeterConnect.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageMeterConnect.Location = new Point(1181, 65);
            pageMeterConnect.Name = "pageMeterConnect";
            pageMeterConnect.Size = new Size(94, 36);
            pageMeterConnect.TabIndex = 11;
            pageMeterConnect.BackColor = Color.FromArgb(37, 99, 235);
            pageMeterConnect.Cursor = Cursors.Hand;
            pageMeterConnect.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            pageMeterConnect.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            pageMeterConnect.FlatStyle = FlatStyle.Flat;
            pageMeterConnect.ForeColor = Color.White;
            pageMeterConnect.Text = "连接监控";
            pageMeterConnect.UseVisualStyleBackColor = false;
            _tips.SetToolTip(pageMeterConnect, "启动持续监控，离线后自动重连。");
            pageMeterConnect.Click += pageMeterConnect_Click;
            //
            // tabEquipment
            //
            tabEquipment.Controls.Add(pageEquipmentConnectionTitle);
            tabEquipment.Controls.Add(pageEquipmentCapability);
            tabEquipment.Controls.Add(pageEquipmentStatus);
            tabEquipment.Controls.Add(pageEquipmentEndpointFields);
            tabEquipment.Controls.Add(pageEquipmentPortLabel);
            tabEquipment.Controls.Add(pageEquipmentPort);
            tabEquipment.Controls.Add(pageEquipmentPeriodLabel);
            tabEquipment.Controls.Add(pageEquipmentPeriod);
            tabEquipment.Controls.Add(pageEquipmentSettings);
            tabEquipment.Controls.Add(pageEquipmentTest);
            tabEquipment.Controls.Add(pageEquipmentConnect);
            tabEquipment.Location = new Point(4, 34);
            tabEquipment.Name = "tabEquipment";
            tabEquipment.Size = new Size(1292, 137);
            tabEquipment.TabIndex = 12;
            tabEquipment.Text = "生产设备";
            tabEquipment.BackColor = Color.White;
            //
            // pageEquipmentConnectionTitle
            //
            pageEquipmentConnectionTitle.Location = new Point(15, 9);
            pageEquipmentConnectionTitle.Name = "pageEquipmentConnectionTitle";
            pageEquipmentConnectionTitle.Size = new Size(96, 30);
            pageEquipmentConnectionTitle.TabIndex = 0;
            pageEquipmentConnectionTitle.AutoEllipsis = true;
            pageEquipmentConnectionTitle.ForeColor = Color.FromArgb(25, 43, 67);
            pageEquipmentConnectionTitle.Text = "设备连接";
            pageEquipmentConnectionTitle.TextAlign = ContentAlignment.MiddleLeft;
            pageEquipmentConnectionTitle.UseMnemonic = false;
            pageEquipmentConnectionTitle.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            //
            // pageEquipmentCapability
            //
            pageEquipmentCapability.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageEquipmentCapability.Location = new Point(111, 9);
            pageEquipmentCapability.Name = "pageEquipmentCapability";
            pageEquipmentCapability.Size = new Size(768, 30);
            pageEquipmentCapability.TabIndex = 1;
            pageEquipmentCapability.AutoEllipsis = true;
            pageEquipmentCapability.ForeColor = Color.FromArgb(83, 105, 132);
            pageEquipmentCapability.Text = "采集模式  ·  通信超时";
            pageEquipmentCapability.TextAlign = ContentAlignment.MiddleLeft;
            pageEquipmentCapability.UseMnemonic = false;
            //
            //
            //
            // pageEquipmentStatus
            //
            pageEquipmentStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageEquipmentStatus.Location = new Point(1122, 9);
            pageEquipmentStatus.Name = "pageEquipmentStatus";
            pageEquipmentStatus.Size = new Size(153, 30);
            pageEquipmentStatus.TabIndex = 3;
            pageEquipmentStatus.AutoEllipsis = true;
            pageEquipmentStatus.ForeColor = Color.FromArgb(83, 105, 132);
            pageEquipmentStatus.Text = "●  未连接";
            pageEquipmentStatus.TextAlign = ContentAlignment.MiddleRight;
            pageEquipmentStatus.UseMnemonic = false;
            pageEquipmentStatus.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            //
            // pageEquipmentEndpointFields
            //
            pageEquipmentEndpointFields.ColumnCount = 2;
            pageEquipmentEndpointFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            pageEquipmentEndpointFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            pageEquipmentEndpointFields.RowCount = 2;
            pageEquipmentEndpointFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            pageEquipmentEndpointFields.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pageEquipmentEndpointFields.Controls.Add(pageEquipmentDriverLabel, 0, 0);
            pageEquipmentEndpointFields.Controls.Add(pageEquipmentHostLabel, 1, 0);
            pageEquipmentEndpointFields.Controls.Add(pageEquipmentDriver, 0, 1);
            pageEquipmentEndpointFields.Controls.Add(pageEquipmentHost, 1, 1);
            pageEquipmentEndpointFields.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageEquipmentEndpointFields.Location = new Point(17, 45);
            pageEquipmentEndpointFields.Name = "pageEquipmentEndpointFields";
            pageEquipmentEndpointFields.Size = new Size(755, 57);
            pageEquipmentEndpointFields.TabIndex = 4;
            //
            // pageEquipmentDriverLabel
            //
            pageEquipmentDriverLabel.Location = new Point(0, 0);
            pageEquipmentDriverLabel.Name = "pageEquipmentDriverLabel";
            pageEquipmentDriverLabel.Size = new Size(407, 24);
            pageEquipmentDriverLabel.TabIndex = 0;
            pageEquipmentDriverLabel.AutoEllipsis = true;
            pageEquipmentDriverLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageEquipmentDriverLabel.Text = "设备协议";
            pageEquipmentDriverLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageEquipmentDriverLabel.UseMnemonic = false;
            pageEquipmentDriverLabel.Dock = DockStyle.Fill;
            pageEquipmentDriverLabel.Margin = new Padding(0);
            //
            // pageEquipmentHostLabel
            //
            pageEquipmentHostLabel.Location = new Point(415, 0);
            pageEquipmentHostLabel.Name = "pageEquipmentHostLabel";
            pageEquipmentHostLabel.Size = new Size(340, 24);
            pageEquipmentHostLabel.TabIndex = 1;
            pageEquipmentHostLabel.AutoEllipsis = true;
            pageEquipmentHostLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageEquipmentHostLabel.Text = "主机 / 地址";
            pageEquipmentHostLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageEquipmentHostLabel.UseMnemonic = false;
            pageEquipmentHostLabel.Dock = DockStyle.Fill;
            pageEquipmentHostLabel.Margin = new Padding(0);
            //
            // pageEquipmentDriver
            //
            pageEquipmentDriver.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageEquipmentDriver.Location = new Point(0, 25);
            pageEquipmentDriver.Name = "pageEquipmentDriver";
            pageEquipmentDriver.Size = new Size(405, 27);
            pageEquipmentDriver.TabIndex = 2;
            pageEquipmentDriver.DropDownStyle = ComboBoxStyle.DropDownList;
            pageEquipmentDriver.FormattingEnabled = true;
            pageEquipmentDriver.MaxDropDownItems = 14;
            pageEquipmentDriver.ForeColor = Color.FromArgb(25, 43, 67);
            pageEquipmentDriver.Margin = new Padding(0, 1, 10, 0);
            pageEquipmentDriver.SelectedIndexChanged += pageEquipmentDriver_SelectedIndexChanged;
            //
            // pageEquipmentHost
            //
            pageEquipmentHost.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pageEquipmentHost.Location = new Point(415, 25);
            pageEquipmentHost.Name = "pageEquipmentHost";
            pageEquipmentHost.Size = new Size(340, 25);
            pageEquipmentHost.TabIndex = 3;
            pageEquipmentHost.ForeColor = Color.FromArgb(25, 43, 67);
            pageEquipmentHost.Margin = new Padding(0, 1, 0, 0);
            //
            // pageEquipmentPortLabel
            //
            pageEquipmentPortLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageEquipmentPortLabel.Location = new Point(782, 45);
            pageEquipmentPortLabel.Name = "pageEquipmentPortLabel";
            pageEquipmentPortLabel.Size = new Size(86, 24);
            pageEquipmentPortLabel.TabIndex = 5;
            pageEquipmentPortLabel.AutoEllipsis = true;
            pageEquipmentPortLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageEquipmentPortLabel.Text = "端口";
            pageEquipmentPortLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageEquipmentPortLabel.UseMnemonic = false;
            //
            // pageEquipmentPort
            //
            pageEquipmentPort.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageEquipmentPort.Location = new Point(782, 70);
            pageEquipmentPort.Name = "pageEquipmentPort";
            pageEquipmentPort.Size = new Size(86, 25);
            pageEquipmentPort.TabIndex = 6;
            pageEquipmentPort.ForeColor = Color.FromArgb(25, 43, 67);
            pageEquipmentPort.Increment = 1M;
            pageEquipmentPort.Maximum = 3000000M;
            pageEquipmentPort.Minimum = 0M;
            pageEquipmentPort.Value = 0M;
            //
            // pageEquipmentPeriodLabel
            //
            pageEquipmentPeriodLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageEquipmentPeriodLabel.Location = new Point(878, 45);
            pageEquipmentPeriodLabel.Name = "pageEquipmentPeriodLabel";
            pageEquipmentPeriodLabel.Size = new Size(101, 24);
            pageEquipmentPeriodLabel.TabIndex = 7;
            pageEquipmentPeriodLabel.AutoEllipsis = true;
            pageEquipmentPeriodLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pageEquipmentPeriodLabel.Text = "设备周期 ms";
            pageEquipmentPeriodLabel.TextAlign = ContentAlignment.MiddleLeft;
            pageEquipmentPeriodLabel.UseMnemonic = false;
            //
            // pageEquipmentPeriod
            //
            pageEquipmentPeriod.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageEquipmentPeriod.Location = new Point(878, 70);
            pageEquipmentPeriod.Name = "pageEquipmentPeriod";
            pageEquipmentPeriod.Size = new Size(101, 25);
            pageEquipmentPeriod.TabIndex = 8;
            pageEquipmentPeriod.ForeColor = Color.FromArgb(25, 43, 67);
            pageEquipmentPeriod.Increment = 100M;
            pageEquipmentPeriod.Maximum = 86400000M;
            pageEquipmentPeriod.Minimum = 100M;
            pageEquipmentPeriod.Value = 1000M;
            pageEquipmentPeriod.ValueChanged += pageEquipmentPeriod_ValueChanged;
            //
            // pageEquipmentSettings
            //
            pageEquipmentSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageEquipmentSettings.Location = new Point(989, 65);
            pageEquipmentSettings.Name = "pageEquipmentSettings";
            pageEquipmentSettings.Size = new Size(86, 36);
            pageEquipmentSettings.TabIndex = 9;
            pageEquipmentSettings.BackColor = Color.White;
            pageEquipmentSettings.Cursor = Cursors.Hand;
            pageEquipmentSettings.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            pageEquipmentSettings.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            pageEquipmentSettings.FlatStyle = FlatStyle.Flat;
            pageEquipmentSettings.ForeColor = Color.FromArgb(25, 43, 67);
            pageEquipmentSettings.Text = "协议参数";
            pageEquipmentSettings.UseVisualStyleBackColor = false;
            pageEquipmentSettings.Click += pageEquipmentSettings_Click;
            //
            // pageEquipmentTest
            //
            pageEquipmentTest.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageEquipmentTest.Location = new Point(1085, 65);
            pageEquipmentTest.Name = "pageEquipmentTest";
            pageEquipmentTest.Size = new Size(86, 36);
            pageEquipmentTest.TabIndex = 10;
            pageEquipmentTest.BackColor = Color.White;
            pageEquipmentTest.Cursor = Cursors.Hand;
            pageEquipmentTest.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            pageEquipmentTest.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            pageEquipmentTest.FlatStyle = FlatStyle.Flat;
            pageEquipmentTest.ForeColor = Color.FromArgb(25, 43, 67);
            pageEquipmentTest.Text = "测试连接";
            pageEquipmentTest.UseVisualStyleBackColor = false;
            _tips.SetToolTip(pageEquipmentTest, "使用当前驱动打开并释放测试连接，不读取点位。");
            pageEquipmentTest.Click += pageEquipmentTest_Click;
            //
            // pageEquipmentConnect
            //
            pageEquipmentConnect.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pageEquipmentConnect.Location = new Point(1181, 65);
            pageEquipmentConnect.Name = "pageEquipmentConnect";
            pageEquipmentConnect.Size = new Size(94, 36);
            pageEquipmentConnect.TabIndex = 11;
            pageEquipmentConnect.BackColor = Color.FromArgb(37, 99, 235);
            pageEquipmentConnect.Cursor = Cursors.Hand;
            pageEquipmentConnect.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            pageEquipmentConnect.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            pageEquipmentConnect.FlatStyle = FlatStyle.Flat;
            pageEquipmentConnect.ForeColor = Color.White;
            pageEquipmentConnect.Text = "连接监控";
            pageEquipmentConnect.UseVisualStyleBackColor = false;
            _tips.SetToolTip(pageEquipmentConnect, "启动持续监控，离线后自动重连。");
            pageEquipmentConnect.Click += pageEquipmentConnect_Click;
            //
            // monitorPanel
            //
            monitorPanel.Controls.Add(monitorTitle);
            monitorPanel.Controls.Add(_count);
            monitorPanel.Controls.Add(filterLabel);
            monitorPanel.Controls.Add(_search);
            monitorPanel.Controls.Add(_changes);
            monitorPanel.Controls.Add(_write);
            monitorPanel.Controls.Add(_edit);
            monitorPanel.Controls.Add(_remove);
            monitorPanel.Controls.Add(pointFields);
            monitorPanel.Controls.Add(typeLabel);
            monitorPanel.Controls.Add(_type);
            monitorPanel.Controls.Add(lengthLabel);
            monitorPanel.Controls.Add(_length);
            monitorPanel.Controls.Add(offsetLabel);
            monitorPanel.Controls.Add(_offset);
            monitorPanel.Controls.Add(tagPeriodLabel);
            monitorPanel.Controls.Add(_tagPeriod);
            monitorPanel.Controls.Add(_save);
            monitorPanel.Controls.Add(_grid);
            monitorPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            monitorPanel.Location = new Point(14, 242);
            monitorPanel.Name = "monitorPanel";
            monitorPanel.Size = new Size(1292, 500);
            monitorPanel.TabIndex = 3;
            monitorPanel.BackColor = Color.White;
            //
            // monitorTitle
            //
            monitorTitle.Location = new Point(15, 11);
            monitorTitle.Name = "monitorTitle";
            monitorTitle.Size = new Size(96, 34);
            monitorTitle.TabIndex = 0;
            monitorTitle.AutoEllipsis = true;
            monitorTitle.ForeColor = Color.FromArgb(25, 43, 67);
            monitorTitle.Text = "点位监控";
            monitorTitle.TextAlign = ContentAlignment.MiddleLeft;
            monitorTitle.UseMnemonic = false;
            monitorTitle.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            //
            // _count
            //
            _count.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _count.Location = new Point(111, 11);
            _count.Name = "_count";
            _count.Size = new Size(634, 34);
            _count.TabIndex = 1;
            _count.AutoEllipsis = true;
            _count.ForeColor = Color.FromArgb(83, 105, 132);
            _count.Text = "0 个点位";
            _count.TextAlign = ContentAlignment.MiddleLeft;
            _count.UseMnemonic = false;
            //
            // filterLabel
            //
            filterLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            filterLabel.Location = new Point(758, 11);
            filterLabel.Name = "filterLabel";
            filterLabel.Size = new Size(43, 34);
            filterLabel.TabIndex = 2;
            filterLabel.AutoEllipsis = true;
            filterLabel.ForeColor = Color.FromArgb(83, 105, 132);
            filterLabel.Text = "筛选";
            filterLabel.TextAlign = ContentAlignment.MiddleLeft;
            filterLabel.UseMnemonic = false;
            //
            // _search
            //
            _search.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _search.Location = new Point(802, 15);
            _search.Name = "_search";
            _search.Size = new Size(122, 25);
            _search.TabIndex = 3;
            _search.ForeColor = Color.FromArgb(25, 43, 67);
            _search.PlaceholderText = "名称或地址";
            _search.TextChanged += Search_TextChanged;
            //
            // _changes
            //
            _changes.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _changes.Location = new Point(934, 11);
            _changes.Name = "_changes";
            _changes.Size = new Size(98, 34);
            _changes.TabIndex = 4;
            _changes.BackColor = Color.White;
            _changes.Cursor = Cursors.Hand;
            _changes.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            _changes.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            _changes.FlatStyle = FlatStyle.Flat;
            _changes.ForeColor = Color.FromArgb(25, 43, 67);
            _changes.Text = "变化记录";
            _changes.UseVisualStyleBackColor = false;
            _changes.Click += Changes_Click;
            //
            // _write
            //
            _write.Enabled = false;
            _write.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _write.Location = new Point(1042, 11);
            _write.Name = "_write";
            _write.Size = new Size(71, 34);
            _write.TabIndex = 5;
            _write.BackColor = Color.White;
            _write.Cursor = Cursors.Hand;
            _write.FlatAppearance.BorderColor = Color.FromArgb(149, 183, 227);
            _write.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            _write.FlatStyle = FlatStyle.Flat;
            _write.ForeColor = Color.FromArgb(34, 92, 177);
            _write.Text = "写入";
            _write.UseVisualStyleBackColor = false;
            _write.Click += Write_Click;
            //
            // _edit
            //
            _edit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _edit.Location = new Point(1123, 11);
            _edit.Name = "_edit";
            _edit.Size = new Size(71, 34);
            _edit.TabIndex = 6;
            _edit.BackColor = Color.White;
            _edit.Cursor = Cursors.Hand;
            _edit.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            _edit.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            _edit.FlatStyle = FlatStyle.Flat;
            _edit.ForeColor = Color.FromArgb(25, 43, 67);
            _edit.Text = "编辑";
            _edit.UseVisualStyleBackColor = false;
            _edit.Click += Edit_Click;
            //
            // _remove
            //
            _remove.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _remove.Location = new Point(1204, 11);
            _remove.Name = "_remove";
            _remove.Size = new Size(71, 34);
            _remove.TabIndex = 7;
            _remove.BackColor = Color.White;
            _remove.Cursor = Cursors.Hand;
            _remove.FlatAppearance.BorderColor = Color.FromArgb(211, 221, 234);
            _remove.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 244, 249);
            _remove.FlatStyle = FlatStyle.Flat;
            _remove.ForeColor = Color.FromArgb(192, 54, 48);
            _remove.Text = "移除";
            _remove.UseVisualStyleBackColor = false;
            _remove.Click += Remove_Click;
            //
            // pointFields
            //
            pointFields.ColumnCount = 2;
            pointFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
            pointFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            pointFields.RowCount = 2;
            pointFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            pointFields.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pointFields.Controls.Add(_addressLabel, 0, 0);
            pointFields.Controls.Add(pointNameLabel, 1, 0);
            pointFields.Controls.Add(_address, 0, 1);
            pointFields.Controls.Add(_pointName, 1, 1);
            pointFields.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pointFields.Location = new Point(17, 54);
            pointFields.Name = "pointFields";
            pointFields.Size = new Size(681, 57);
            pointFields.TabIndex = 8;
            //
            // _addressLabel
            //
            _addressLabel.Location = new Point(0, 0);
            _addressLabel.Name = "_addressLabel";
            _addressLabel.Size = new Size(360, 24);
            _addressLabel.TabIndex = 0;
            _addressLabel.AutoEllipsis = true;
            _addressLabel.ForeColor = Color.FromArgb(83, 105, 132);
            _addressLabel.Text = "点位地址";
            _addressLabel.TextAlign = ContentAlignment.MiddleLeft;
            _addressLabel.UseMnemonic = false;
            _addressLabel.Dock = DockStyle.Fill;
            _addressLabel.Margin = new Padding(0);
            //
            // pointNameLabel
            //
            pointNameLabel.Location = new Point(368, 0);
            pointNameLabel.Name = "pointNameLabel";
            pointNameLabel.Size = new Size(313, 24);
            pointNameLabel.TabIndex = 1;
            pointNameLabel.AutoEllipsis = true;
            pointNameLabel.ForeColor = Color.FromArgb(83, 105, 132);
            pointNameLabel.Text = "点位名称";
            pointNameLabel.TextAlign = ContentAlignment.MiddleLeft;
            pointNameLabel.UseMnemonic = false;
            pointNameLabel.Dock = DockStyle.Fill;
            pointNameLabel.Margin = new Padding(0);
            //
            // _address
            //
            _address.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _address.Location = new Point(0, 25);
            _address.Name = "_address";
            _address.Size = new Size(358, 27);
            _address.TabIndex = 2;
            _address.ForeColor = Color.FromArgb(25, 43, 67);
            _address.PlaceholderText = "输入地址";
            _address.Margin = new Padding(0, 1, 10, 0);
            _address.KeyDown += PointInput_KeyDown;
            //
            // _pointName
            //
            _pointName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _pointName.Location = new Point(368, 25);
            _pointName.Name = "_pointName";
            _pointName.Size = new Size(313, 25);
            _pointName.TabIndex = 3;
            _pointName.ForeColor = Color.FromArgb(25, 43, 67);
            _pointName.PlaceholderText = "默认使用地址";
            _pointName.Margin = new Padding(0, 1, 0, 0);
            _pointName.KeyDown += PointInput_KeyDown;
            //
            // typeLabel
            //
            typeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            typeLabel.Location = new Point(708, 54);
            typeLabel.Name = "typeLabel";
            typeLabel.Size = new Size(128, 24);
            typeLabel.TabIndex = 9;
            typeLabel.AutoEllipsis = true;
            typeLabel.ForeColor = Color.FromArgb(83, 105, 132);
            typeLabel.Text = "数据类型";
            typeLabel.TextAlign = ContentAlignment.MiddleLeft;
            typeLabel.UseMnemonic = false;
            //
            // _type
            //
            _type.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _type.Location = new Point(708, 79);
            _type.Name = "_type";
            _type.Size = new Size(128, 28);
            _type.TabIndex = 10;
            _type.DropDownStyle = ComboBoxStyle.DropDownList;
            _type.FormattingEnabled = true;
            _type.MaxDropDownItems = 14;
            _type.ForeColor = Color.FromArgb(25, 43, 67);
            _type.SelectedIndexChanged += Type_SelectedIndexChanged;
            //
            // lengthLabel
            //
            lengthLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lengthLabel.Location = new Point(846, 54);
            lengthLabel.Name = "lengthLabel";
            lengthLabel.Size = new Size(74, 24);
            lengthLabel.TabIndex = 11;
            lengthLabel.AutoEllipsis = true;
            lengthLabel.ForeColor = Color.FromArgb(83, 105, 132);
            lengthLabel.Text = "长度";
            lengthLabel.TextAlign = ContentAlignment.MiddleLeft;
            lengthLabel.UseMnemonic = false;
            //
            // _length
            //
            _length.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _length.Location = new Point(846, 79);
            _length.Name = "_length";
            _length.Size = new Size(74, 25);
            _length.TabIndex = 12;
            _length.ForeColor = Color.FromArgb(25, 43, 67);
            _length.Increment = 1M;
            _length.Maximum = 65535M;
            _length.Minimum = 1M;
            _length.Value = 1M;
            _tips.SetToolTip(_length, "数组的元素个数，或字符串长度。");
            //
            // offsetLabel
            //
            offsetLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            offsetLabel.Location = new Point(930, 54);
            offsetLabel.Name = "offsetLabel";
            offsetLabel.Size = new Size(78, 24);
            offsetLabel.TabIndex = 13;
            offsetLabel.AutoEllipsis = true;
            offsetLabel.ForeColor = Color.FromArgb(83, 105, 132);
            offsetLabel.Text = "元素偏移";
            offsetLabel.TextAlign = ContentAlignment.MiddleLeft;
            offsetLabel.UseMnemonic = false;
            //
            // _offset
            //
            _offset.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _offset.Location = new Point(930, 79);
            _offset.Name = "_offset";
            _offset.Size = new Size(78, 25);
            _offset.TabIndex = 14;
            _offset.ForeColor = Color.FromArgb(25, 43, 67);
            _offset.Increment = 1M;
            _offset.Maximum = 10000000M;
            _offset.Minimum = 0M;
            _offset.Value = 0M;
            //
            // tagPeriodLabel
            //
            tagPeriodLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            tagPeriodLabel.Location = new Point(1018, 54);
            tagPeriodLabel.Name = "tagPeriodLabel";
            tagPeriodLabel.Size = new Size(153, 24);
            tagPeriodLabel.TabIndex = 15;
            tagPeriodLabel.AutoEllipsis = true;
            tagPeriodLabel.ForeColor = Color.FromArgb(83, 105, 132);
            tagPeriodLabel.Text = "周期 (ms) · 0 跟随";
            tagPeriodLabel.TextAlign = ContentAlignment.MiddleLeft;
            tagPeriodLabel.UseMnemonic = false;
            //
            // _tagPeriod
            //
            _tagPeriod.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _tagPeriod.Location = new Point(1018, 79);
            _tagPeriod.Name = "_tagPeriod";
            _tagPeriod.Size = new Size(153, 25);
            _tagPeriod.TabIndex = 16;
            _tagPeriod.ForeColor = Color.FromArgb(25, 43, 67);
            _tagPeriod.Increment = 100M;
            _tagPeriod.Maximum = 86400000M;
            _tagPeriod.Minimum = 0M;
            _tagPeriod.Value = 0M;
            _tips.SetToolTip(_tagPeriod, "0 表示跟随设备，单独设置时最小值为 100 ms。");
            //
            // _save
            //
            _save.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _save.Location = new Point(1181, 74);
            _save.Name = "_save";
            _save.Size = new Size(94, 36);
            _save.TabIndex = 17;
            _save.BackColor = Color.FromArgb(37, 99, 235);
            _save.Cursor = Cursors.Hand;
            _save.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            _save.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            _save.FlatStyle = FlatStyle.Flat;
            _save.ForeColor = Color.White;
            _save.Text = "添加点位";
            _save.UseVisualStyleBackColor = false;
            _save.Click += Save_Click;
            //
            // _grid
            //
            dataGridViewCellStyle1.BackColor = Color.FromArgb(240, 244, 249);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(83, 105, 132);
            dataGridViewCellStyle1.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.Padding = new Padding(7, 0, 2, 0);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(240, 244, 249);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(83, 105, 132);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(25, 43, 67);
            dataGridViewCellStyle2.Padding = new Padding(7, 0, 2, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(231, 241, 255);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(25, 43, 67);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(249, 251, 254);
            _grid.Columns.AddRange(new DataGridViewColumn[] { colPoint, colAddress, colType, colPeriod, colValue, colPrevious, colQuality, colChanges, colTime, colError });
            _grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _grid.Location = new Point(17, 122);
            _grid.Name = "_grid";
            _grid.Size = new Size(1258, 378);
            _grid.TabIndex = 18;
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.AllowUserToResizeRows = false;
            _grid.BackgroundColor = Color.White;
            _grid.BorderStyle = BorderStyle.None;
            _grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            _grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            _grid.ColumnHeadersHeight = 38;
            _grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _grid.DefaultCellStyle = dataGridViewCellStyle2;
            _grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            _grid.EnableHeadersVisualStyles = false;
            _grid.GridColor = Color.FromArgb(229, 236, 244);
            _grid.MultiSelect = false;
            _grid.ReadOnly = true;
            _grid.RowHeadersVisible = false;
            _grid.RowTemplate.Height = 39;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.VirtualMode = true;
            _grid.CellDoubleClick += Grid_CellDoubleClick;
            _grid.CellFormatting += Grid_CellFormatting;
            _grid.CellValueNeeded += Grid_CellValueNeeded;
            _grid.SelectionChanged += Grid_SelectionChanged;
            _grid.CurrentCellChanged += Grid_SelectionChanged;
            _grid.KeyDown += Grid_KeyDown;
            _grid.Paint += Grid_Paint;
            //
            // colPoint
            //
            colPoint.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colPoint.FillWeight = 126F;
            colPoint.HeaderText = "点位名称";
            colPoint.MinimumWidth = 102;
            colPoint.Name = "colPoint";
            colPoint.ReadOnly = true;
            colPoint.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colAddress
            //
            colAddress.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colAddress.FillWeight = 114F;
            colAddress.HeaderText = "地址";
            colAddress.MinimumWidth = 94;
            colAddress.Name = "colAddress";
            colAddress.ReadOnly = true;
            colAddress.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colType
            //
            colType.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colType.FillWeight = 97F;
            colType.HeaderText = "类型";
            colType.MinimumWidth = 97;
            colType.Name = "colType";
            colType.ReadOnly = true;
            colType.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colPeriod
            //
            colPeriod.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colPeriod.FillWeight = 80F;
            colPeriod.HeaderText = "周期 ms";
            colPeriod.MinimumWidth = 86;
            colPeriod.Name = "colPeriod";
            colPeriod.ReadOnly = true;
            colPeriod.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colValue
            //
            dataGridViewCellStyle4.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(37, 99, 235);
            colValue.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colValue.DefaultCellStyle = dataGridViewCellStyle4;
            colValue.FillWeight = 118F;
            colValue.HeaderText = "当前值";
            colValue.MinimumWidth = 94;
            colValue.Name = "colValue";
            colValue.ReadOnly = true;
            colValue.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colPrevious
            //
            colPrevious.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colPrevious.FillWeight = 106F;
            colPrevious.HeaderText = "上一次值";
            colPrevious.MinimumWidth = 96;
            colPrevious.Name = "colPrevious";
            colPrevious.ReadOnly = true;
            colPrevious.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colQuality
            //
            colQuality.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colQuality.FillWeight = 88F;
            colQuality.HeaderText = "质量";
            colQuality.MinimumWidth = 94;
            colQuality.Name = "colQuality";
            colQuality.ReadOnly = true;
            colQuality.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colChanges
            //
            colChanges.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colChanges.FillWeight = 82F;
            colChanges.HeaderText = "变化次数";
            colChanges.MinimumWidth = 86;
            colChanges.Name = "colChanges";
            colChanges.ReadOnly = true;
            colChanges.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colTime
            //
            colTime.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colTime.FillWeight = 120F;
            colTime.HeaderText = "采样时间";
            colTime.MinimumWidth = 124;
            colTime.Name = "colTime";
            colTime.ReadOnly = true;
            colTime.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // colError
            //
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(192, 54, 48);
            colError.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colError.DefaultCellStyle = dataGridViewCellStyle5;
            colError.FillWeight = 172F;
            colError.HeaderText = "最近错误";
            colError.MinimumWidth = 122;
            colError.Name = "colError";
            colError.ReadOnly = true;
            colError.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // _message
            //
            _message.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _message.Location = new Point(18, 742);
            _message.Name = "_message";
            _message.Size = new Size(980, 38);
            _message.TabIndex = 4;
            _message.AutoEllipsis = true;
            _message.ForeColor = Color.FromArgb(83, 105, 132);
            _message.Text = "运行信息";
            _message.TextAlign = ContentAlignment.MiddleLeft;
            _message.UseMnemonic = false;
            _message.Cursor = Cursors.Hand;
            _tips.SetToolTip(_message, "单击查看完整消息");
            _message.Click += Message_Click;
            //
            // _reads
            //
            _reads.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            _reads.Location = new Point(1002, 742);
            _reads.Name = "_reads";
            _reads.Size = new Size(300, 38);
            _reads.TabIndex = 5;
            _reads.AutoEllipsis = true;
            _reads.ForeColor = Color.FromArgb(83, 105, 132);
            _reads.Text = "双击表格行查看完整数据";
            _reads.TextAlign = ContentAlignment.MiddleRight;
            _reads.UseMnemonic = false;
            //
            // _tips
            //
            _tips.AutoPopDelay = 20000;
            _tips.InitialDelay = 500;
            _tips.ReshowDelay = 100;
            //
            // _refresh
            //
            _refresh.Interval = 180;
            _refresh.Tick += Refresh_Tick;
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            AutoScrollMinSize = new Size(800, 500);
            BackColor = Color.FromArgb(240, 244, 249);
            ClientSize = new Size(1320, 780);
            Controls.Add(headerPanel);
            Controls.Add(deviceTabs);
            Controls.Add(monitorPanel);
            Controls.Add(_message);
            Controls.Add(_reads);
            DoubleBuffered = true;
            Font = new Font("Microsoft YaHei UI", 10F);
            ForeColor = Color.FromArgb(25, 43, 67);
            MinimumSize = new Size(816, 540);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "IPCClient · PLC 监控台";
            Load += MainForm_Load;
            FormClosing += MainForm_FormClosing;
            ((System.ComponentModel.ISupportInitialize)_grid).EndInit();
            ((System.ComponentModel.ISupportInitialize)_tagPeriod).EndInit();
            ((System.ComponentModel.ISupportInitialize)_offset).EndInit();
            ((System.ComponentModel.ISupportInitialize)_length).EndInit();
            pointFields.ResumeLayout(false);
            pointFields.PerformLayout();
            monitorPanel.ResumeLayout(false);
            monitorPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pageVirtualPeriod).EndInit();
            ((System.ComponentModel.ISupportInitialize)pageVirtualPort).EndInit();
            pageVirtualEndpointFields.ResumeLayout(false);
            pageVirtualEndpointFields.PerformLayout();
            tabVirtual.ResumeLayout(false);
            tabVirtual.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pageSiemensPeriod).EndInit();
            ((System.ComponentModel.ISupportInitialize)pageSiemensPort).EndInit();
            pageSiemensEndpointFields.ResumeLayout(false);
            pageSiemensEndpointFields.PerformLayout();
            tabSiemens.ResumeLayout(false);
            tabSiemens.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pageMitsubishiPeriod).EndInit();
            ((System.ComponentModel.ISupportInitialize)pageMitsubishiPort).EndInit();
            pageMitsubishiEndpointFields.ResumeLayout(false);
            pageMitsubishiEndpointFields.PerformLayout();
            tabMitsubishi.ResumeLayout(false);
            tabMitsubishi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pageModbusPeriod).EndInit();
            ((System.ComponentModel.ISupportInitialize)pageModbusPort).EndInit();
            pageModbusEndpointFields.ResumeLayout(false);
            pageModbusEndpointFields.PerformLayout();
            tabModbus.ResumeLayout(false);
            tabModbus.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pageOmronPeriod).EndInit();
            ((System.ComponentModel.ISupportInitialize)pageOmronPort).EndInit();
            pageOmronEndpointFields.ResumeLayout(false);
            pageOmronEndpointFields.PerformLayout();
            tabOmron.ResumeLayout(false);
            tabOmron.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pageRockwellPeriod).EndInit();
            ((System.ComponentModel.ISupportInitialize)pageRockwellPort).EndInit();
            pageRockwellEndpointFields.ResumeLayout(false);
            pageRockwellEndpointFields.PerformLayout();
            tabRockwell.ResumeLayout(false);
            tabRockwell.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pageBeckhoffPeriod).EndInit();
            ((System.ComponentModel.ISupportInitialize)pageBeckhoffPort).EndInit();
            pageBeckhoffEndpointFields.ResumeLayout(false);
            pageBeckhoffEndpointFields.PerformLayout();
            tabBeckhoff.ResumeLayout(false);
            tabBeckhoff.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pageLocalPlcPeriod).EndInit();
            ((System.ComponentModel.ISupportInitialize)pageLocalPlcPort).EndInit();
            pageLocalPlcEndpointFields.ResumeLayout(false);
            pageLocalPlcEndpointFields.PerformLayout();
            tabLocalPlc.ResumeLayout(false);
            tabLocalPlc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pageOtherPlcPeriod).EndInit();
            ((System.ComponentModel.ISupportInitialize)pageOtherPlcPort).EndInit();
            pageOtherPlcEndpointFields.ResumeLayout(false);
            pageOtherPlcEndpointFields.PerformLayout();
            tabOtherPlc.ResumeLayout(false);
            tabOtherPlc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pageRobotPeriod).EndInit();
            ((System.ComponentModel.ISupportInitialize)pageRobotPort).EndInit();
            pageRobotEndpointFields.ResumeLayout(false);
            pageRobotEndpointFields.PerformLayout();
            tabRobot.ResumeLayout(false);
            tabRobot.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pageIndustrialPeriod).EndInit();
            ((System.ComponentModel.ISupportInitialize)pageIndustrialPort).EndInit();
            pageIndustrialEndpointFields.ResumeLayout(false);
            pageIndustrialEndpointFields.PerformLayout();
            tabIndustrial.ResumeLayout(false);
            tabIndustrial.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pageMeterPeriod).EndInit();
            ((System.ComponentModel.ISupportInitialize)pageMeterPort).EndInit();
            pageMeterEndpointFields.ResumeLayout(false);
            pageMeterEndpointFields.PerformLayout();
            tabMeter.ResumeLayout(false);
            tabMeter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pageEquipmentPeriod).EndInit();
            ((System.ComponentModel.ISupportInitialize)pageEquipmentPort).EndInit();
            pageEquipmentEndpointFields.ResumeLayout(false);
            pageEquipmentEndpointFields.PerformLayout();
            tabEquipment.ResumeLayout(false);
            tabEquipment.PerformLayout();
            deviceTabs.ResumeLayout(false);
            deviceTabs.PerformLayout();
            signalMark.ResumeLayout(false);
            signalMark.PerformLayout();
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel headerPanel;
        private Panel signalMark;
        private Label titleLabel;
        private Label _global;
        private Button _import;
        private Button _export;
        private TabControl deviceTabs;
        private TabPage tabVirtual;
        private Label pageVirtualConnectionTitle;
        private Label pageVirtualCapability;
        private CheckBox pageVirtualSimulate;
        private Label pageVirtualStatus;
        private TableLayoutPanel pageVirtualEndpointFields;
        private Label pageVirtualDriverLabel;
        private Label pageVirtualHostLabel;
        private ComboBox pageVirtualDriver;
        private TextBox pageVirtualHost;
        private Label pageVirtualPortLabel;
        private NumericUpDown pageVirtualPort;
        private Label pageVirtualPeriodLabel;
        private NumericUpDown pageVirtualPeriod;
        private Button pageVirtualSettings;
        private Button pageVirtualTest;
        private Button pageVirtualConnect;
        private TabPage tabSiemens;
        private Label pageSiemensConnectionTitle;
        private Label pageSiemensCapability;
        private Label pageSiemensStatus;
        private TableLayoutPanel pageSiemensEndpointFields;
        private Label pageSiemensDriverLabel;
        private Label pageSiemensHostLabel;
        private ComboBox pageSiemensDriver;
        private TextBox pageSiemensHost;
        private Label pageSiemensPortLabel;
        private NumericUpDown pageSiemensPort;
        private Label pageSiemensPeriodLabel;
        private NumericUpDown pageSiemensPeriod;
        private Button pageSiemensSettings;
        private Button pageSiemensTest;
        private Button pageSiemensConnect;
        private TabPage tabMitsubishi;
        private Label pageMitsubishiConnectionTitle;
        private Label pageMitsubishiCapability;
        private Label pageMitsubishiStatus;
        private TableLayoutPanel pageMitsubishiEndpointFields;
        private Label pageMitsubishiDriverLabel;
        private Label pageMitsubishiHostLabel;
        private ComboBox pageMitsubishiDriver;
        private TextBox pageMitsubishiHost;
        private Label pageMitsubishiPortLabel;
        private NumericUpDown pageMitsubishiPort;
        private Label pageMitsubishiPeriodLabel;
        private NumericUpDown pageMitsubishiPeriod;
        private Button pageMitsubishiSettings;
        private Button pageMitsubishiTest;
        private Button pageMitsubishiConnect;
        private TabPage tabModbus;
        private Label pageModbusConnectionTitle;
        private Label pageModbusCapability;
        private Label pageModbusStatus;
        private TableLayoutPanel pageModbusEndpointFields;
        private Label pageModbusDriverLabel;
        private Label pageModbusHostLabel;
        private ComboBox pageModbusDriver;
        private TextBox pageModbusHost;
        private Label pageModbusPortLabel;
        private NumericUpDown pageModbusPort;
        private Label pageModbusPeriodLabel;
        private NumericUpDown pageModbusPeriod;
        private Button pageModbusSettings;
        private Button pageModbusTest;
        private Button pageModbusConnect;
        private TabPage tabOmron;
        private Label pageOmronConnectionTitle;
        private Label pageOmronCapability;
        private Label pageOmronStatus;
        private TableLayoutPanel pageOmronEndpointFields;
        private Label pageOmronDriverLabel;
        private Label pageOmronHostLabel;
        private ComboBox pageOmronDriver;
        private TextBox pageOmronHost;
        private Label pageOmronPortLabel;
        private NumericUpDown pageOmronPort;
        private Label pageOmronPeriodLabel;
        private NumericUpDown pageOmronPeriod;
        private Button pageOmronSettings;
        private Button pageOmronTest;
        private Button pageOmronConnect;
        private TabPage tabRockwell;
        private Label pageRockwellConnectionTitle;
        private Label pageRockwellCapability;
        private Label pageRockwellStatus;
        private TableLayoutPanel pageRockwellEndpointFields;
        private Label pageRockwellDriverLabel;
        private Label pageRockwellHostLabel;
        private ComboBox pageRockwellDriver;
        private TextBox pageRockwellHost;
        private Label pageRockwellPortLabel;
        private NumericUpDown pageRockwellPort;
        private Label pageRockwellPeriodLabel;
        private NumericUpDown pageRockwellPeriod;
        private Button pageRockwellSettings;
        private Button pageRockwellTest;
        private Button pageRockwellConnect;
        private TabPage tabBeckhoff;
        private Label pageBeckhoffConnectionTitle;
        private Label pageBeckhoffCapability;
        private Label pageBeckhoffStatus;
        private TableLayoutPanel pageBeckhoffEndpointFields;
        private Label pageBeckhoffDriverLabel;
        private Label pageBeckhoffHostLabel;
        private ComboBox pageBeckhoffDriver;
        private TextBox pageBeckhoffHost;
        private Label pageBeckhoffPortLabel;
        private NumericUpDown pageBeckhoffPort;
        private Label pageBeckhoffPeriodLabel;
        private NumericUpDown pageBeckhoffPeriod;
        private Button pageBeckhoffSettings;
        private Button pageBeckhoffTest;
        private Button pageBeckhoffConnect;
        private TabPage tabLocalPlc;
        private Label pageLocalPlcConnectionTitle;
        private Label pageLocalPlcCapability;
        private Label pageLocalPlcStatus;
        private TableLayoutPanel pageLocalPlcEndpointFields;
        private Label pageLocalPlcDriverLabel;
        private Label pageLocalPlcHostLabel;
        private ComboBox pageLocalPlcDriver;
        private TextBox pageLocalPlcHost;
        private Label pageLocalPlcPortLabel;
        private NumericUpDown pageLocalPlcPort;
        private Label pageLocalPlcPeriodLabel;
        private NumericUpDown pageLocalPlcPeriod;
        private Button pageLocalPlcSettings;
        private Button pageLocalPlcTest;
        private Button pageLocalPlcConnect;
        private TabPage tabOtherPlc;
        private Label pageOtherPlcConnectionTitle;
        private Label pageOtherPlcCapability;
        private Label pageOtherPlcStatus;
        private TableLayoutPanel pageOtherPlcEndpointFields;
        private Label pageOtherPlcDriverLabel;
        private Label pageOtherPlcHostLabel;
        private ComboBox pageOtherPlcDriver;
        private TextBox pageOtherPlcHost;
        private Label pageOtherPlcPortLabel;
        private NumericUpDown pageOtherPlcPort;
        private Label pageOtherPlcPeriodLabel;
        private NumericUpDown pageOtherPlcPeriod;
        private Button pageOtherPlcSettings;
        private Button pageOtherPlcTest;
        private Button pageOtherPlcConnect;
        private TabPage tabRobot;
        private Label pageRobotConnectionTitle;
        private Label pageRobotCapability;
        private Label pageRobotStatus;
        private TableLayoutPanel pageRobotEndpointFields;
        private Label pageRobotDriverLabel;
        private Label pageRobotHostLabel;
        private ComboBox pageRobotDriver;
        private TextBox pageRobotHost;
        private Label pageRobotPortLabel;
        private NumericUpDown pageRobotPort;
        private Label pageRobotPeriodLabel;
        private NumericUpDown pageRobotPeriod;
        private Button pageRobotSettings;
        private Button pageRobotTest;
        private Button pageRobotConnect;
        private TabPage tabIndustrial;
        private Label pageIndustrialConnectionTitle;
        private Label pageIndustrialCapability;
        private Label pageIndustrialStatus;
        private TableLayoutPanel pageIndustrialEndpointFields;
        private Label pageIndustrialDriverLabel;
        private Label pageIndustrialHostLabel;
        private ComboBox pageIndustrialDriver;
        private TextBox pageIndustrialHost;
        private Label pageIndustrialPortLabel;
        private NumericUpDown pageIndustrialPort;
        private Label pageIndustrialPeriodLabel;
        private NumericUpDown pageIndustrialPeriod;
        private Button pageIndustrialSettings;
        private Button pageIndustrialTest;
        private Button pageIndustrialConnect;
        private TabPage tabMeter;
        private Label pageMeterConnectionTitle;
        private Label pageMeterCapability;
        private Label pageMeterStatus;
        private TableLayoutPanel pageMeterEndpointFields;
        private Label pageMeterDriverLabel;
        private Label pageMeterHostLabel;
        private ComboBox pageMeterDriver;
        private TextBox pageMeterHost;
        private Label pageMeterPortLabel;
        private NumericUpDown pageMeterPort;
        private Label pageMeterPeriodLabel;
        private NumericUpDown pageMeterPeriod;
        private Button pageMeterSettings;
        private Button pageMeterTest;
        private Button pageMeterConnect;
        private TabPage tabEquipment;
        private Label pageEquipmentConnectionTitle;
        private Label pageEquipmentCapability;
        private Label pageEquipmentStatus;
        private TableLayoutPanel pageEquipmentEndpointFields;
        private Label pageEquipmentDriverLabel;
        private Label pageEquipmentHostLabel;
        private ComboBox pageEquipmentDriver;
        private TextBox pageEquipmentHost;
        private Label pageEquipmentPortLabel;
        private NumericUpDown pageEquipmentPort;
        private Label pageEquipmentPeriodLabel;
        private NumericUpDown pageEquipmentPeriod;
        private Button pageEquipmentSettings;
        private Button pageEquipmentTest;
        private Button pageEquipmentConnect;
        private Panel monitorPanel;
        private Label monitorTitle;
        private Label _count;
        private Label filterLabel;
        private TextBox _search;
        private Button _changes;
        private Button _write;
        private Button _edit;
        private Button _remove;
        private TableLayoutPanel pointFields;
        private Label _addressLabel;
        private Label pointNameLabel;
        private TextBox _address;
        private TextBox _pointName;
        private Label typeLabel;
        private ComboBox _type;
        private Label lengthLabel;
        private NumericUpDown _length;
        private Label offsetLabel;
        private NumericUpDown _offset;
        private Label tagPeriodLabel;
        private NumericUpDown _tagPeriod;
        private Button _save;
        private DataGridView _grid;
        private DataGridViewTextBoxColumn colPoint;
        private DataGridViewTextBoxColumn colAddress;
        private DataGridViewTextBoxColumn colType;
        private DataGridViewTextBoxColumn colPeriod;
        private DataGridViewTextBoxColumn colValue;
        private DataGridViewTextBoxColumn colPrevious;
        private DataGridViewTextBoxColumn colQuality;
        private DataGridViewTextBoxColumn colChanges;
        private DataGridViewTextBoxColumn colTime;
        private DataGridViewTextBoxColumn colError;
        private Label _message;
        private Label _reads;
        private ToolTip _tips;
        private System.Windows.Forms.Timer _refresh;
    }
}
