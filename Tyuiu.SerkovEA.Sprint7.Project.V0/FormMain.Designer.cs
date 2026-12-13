namespace Tyuiu.SerkovEA.Sprint7.Project.V0
{
    partial class FormMain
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.menuStripMain_SEA = new System.Windows.Forms.MenuStrip();
            this.файлToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemOpen_SEA = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemSave_SEA = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.menuItemExit_SEA = new System.Windows.Forms.ToolStripMenuItem();
            this.справкаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemManual_SEA = new System.Windows.Forms.ToolStripMenuItem();
            this.menuItemAbout_SEA = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMain_SEA = new System.Windows.Forms.ToolStrip();
            this.buttonOpenFile_SEA = new System.Windows.Forms.ToolStripButton();
            this.buttonSaveFile_SEA = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolTipInfo_SEA = new System.Windows.Forms.ToolTip(this.components);
            this.panelLeft_SEA = new System.Windows.Forms.Panel();
            this.labelStats_SEA = new System.Windows.Forms.Label();
            this.groupBoxSearch_SEA = new System.Windows.Forms.GroupBox();
            this.buttonResetSearch_SEA = new System.Windows.Forms.Button();
            this.buttonSearch_SEA = new System.Windows.Forms.Button();
            this.textBoxSearchTopic_SEA = new System.Windows.Forms.TextBox();
            this.labelSearchTopic_SEA = new System.Windows.Forms.Label();
            this.groupBoxInput_SEA = new System.Windows.Forms.GroupBox();
            this.buttonDeleteRecord_SEA = new System.Windows.Forms.Button();
            this.buttonAddRecord_SEA = new System.Windows.Forms.Button();
            this.textBoxActorRole_SEA = new System.Windows.Forms.TextBox();
            this.labelActorRole_SEA = new System.Windows.Forms.Label();
            this.textBoxActorName_SEA = new System.Windows.Forms.TextBox();
            this.labelActorName_SEA = new System.Windows.Forms.Label();
            this.numericUpDownCost_SEA = new System.Windows.Forms.NumericUpDown();
            this.labelCost_SEA = new System.Windows.Forms.Label();
            this.textBoxTopic_SEA = new System.Windows.Forms.TextBox();
            this.labelTopic_SEA = new System.Windows.Forms.Label();
            this.numericUpDownDuration_SEA = new System.Windows.Forms.NumericUpDown();
            this.labelDuration_SEA = new System.Windows.Forms.Label();
            this.dateTimePickerDate_SEA = new System.Windows.Forms.DateTimePicker();
            this.labelDate_SEA = new System.Windows.Forms.Label();
            this.textBoxCode_SEA = new System.Windows.Forms.TextBox();
            this.labelCode_SEA = new System.Windows.Forms.Label();
            this.chartCosts_SEA = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dataGridViewClips_SEA = new System.Windows.Forms.DataGridView();
            this.menuStripMain_SEA.SuspendLayout();
            this.toolStripMain_SEA.SuspendLayout();
            this.panelLeft_SEA.SuspendLayout();
            this.groupBoxSearch_SEA.SuspendLayout();
            this.groupBoxInput_SEA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCost_SEA)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDuration_SEA)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartCosts_SEA)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewClips_SEA)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStripMain_SEA
            // 
            this.menuStripMain_SEA.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.файлToolStripMenuItem,
            this.справкаToolStripMenuItem});
            this.menuStripMain_SEA.Location = new System.Drawing.Point(0, 0);
            this.menuStripMain_SEA.Name = "menuStripMain_SEA";
            this.menuStripMain_SEA.Size = new System.Drawing.Size(984, 24);
            this.menuStripMain_SEA.TabIndex = 0;
            // 
            // файлToolStripMenuItem
            // 
            this.файлToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuItemOpen_SEA,
            this.menuItemSave_SEA,
            this.toolStripSeparator1,
            this.menuItemExit_SEA});
            this.файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            this.файлToolStripMenuItem.Size = new System.Drawing.Size(48, 20);
            this.файлToolStripMenuItem.Text = "Файл";
            // 
            // menuItemOpen_SEA
            // 
            this.menuItemOpen_SEA.Name = "menuItemOpen_SEA";
            this.menuItemOpen_SEA.Size = new System.Drawing.Size(132, 22);
            this.menuItemOpen_SEA.Text = "Открыть";
            this.menuItemOpen_SEA.Click += new System.EventHandler(this.buttonOpenFile_Click);
            // 
            // menuItemSave_SEA
            // 
            this.menuItemSave_SEA.Name = "menuItemSave_SEA";
            this.menuItemSave_SEA.Size = new System.Drawing.Size(132, 22);
            this.menuItemSave_SEA.Text = "Сохранить";
            this.menuItemSave_SEA.Click += new System.EventHandler(this.buttonSaveFile_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(129, 6);
            // 
            // menuItemExit_SEA
            // 
            this.menuItemExit_SEA.Name = "menuItemExit_SEA";
            this.menuItemExit_SEA.Size = new System.Drawing.Size(132, 22);
            this.menuItemExit_SEA.Text = "Выход";
            this.menuItemExit_SEA.Click += new System.EventHandler(this.menuItemExit_Click);
            // 
            // справкаToolStripMenuItem
            // 
            this.справкаToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuItemManual_SEA,
            this.menuItemAbout_SEA});
            this.справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            this.справкаToolStripMenuItem.Size = new System.Drawing.Size(65, 20);
            this.справкаToolStripMenuItem.Text = "Справка";
            // 
            // menuItemManual_SEA
            // 
            this.menuItemManual_SEA.Name = "menuItemManual_SEA";
            this.menuItemManual_SEA.Size = new System.Drawing.Size(180, 22);
            this.menuItemManual_SEA.Text = "Руководство";
            this.menuItemManual_SEA.Click += new System.EventHandler(this.menuItemManual_Click);
            // 
            // menuItemAbout_SEA
            // 
            this.menuItemAbout_SEA.Name = "menuItemAbout_SEA";
            this.menuItemAbout_SEA.Size = new System.Drawing.Size(180, 22);
            this.menuItemAbout_SEA.Text = "О программе";
            this.menuItemAbout_SEA.Click += new System.EventHandler(this.menuItemAbout_Click);
            // 
            // toolStripMain_SEA
            // 
            this.toolStripMain_SEA.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.buttonOpenFile_SEA,
            this.buttonSaveFile_SEA,
            this.toolStripSeparator2});
            this.toolStripMain_SEA.Location = new System.Drawing.Point(0, 24);
            this.toolStripMain_SEA.Name = "toolStripMain_SEA";
            this.toolStripMain_SEA.Size = new System.Drawing.Size(984, 25);
            this.toolStripMain_SEA.TabIndex = 1;
            // 
            // buttonOpenFile_SEA
            // 
            this.buttonOpenFile_SEA.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.buttonOpenFile_SEA.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.buttonOpenFile_SEA.Name = "buttonOpenFile_SEA";
            this.buttonOpenFile_SEA.Size = new System.Drawing.Size(59, 22);
            this.buttonOpenFile_SEA.Text = "Открыть";
            this.buttonOpenFile_SEA.ToolTipText = "Загрузить данные из CSV файла";
            this.buttonOpenFile_SEA.Click += new System.EventHandler(this.buttonOpenFile_Click);
            // 
            // buttonSaveFile_SEA
            // 
            this.buttonSaveFile_SEA.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.buttonSaveFile_SEA.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.buttonSaveFile_SEA.Name = "buttonSaveFile_SEA";
            this.buttonSaveFile_SEA.Size = new System.Drawing.Size(69, 22);
            this.buttonSaveFile_SEA.Text = "Сохранить";
            this.buttonSaveFile_SEA.ToolTipText = "Сохранить текущие данные в CSV файл";
            this.buttonSaveFile_SEA.Click += new System.EventHandler(this.buttonSaveFile_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // panelLeft_SEA
            // 
            this.panelLeft_SEA.Controls.Add(this.labelStats_SEA);
            this.panelLeft_SEA.Controls.Add(this.groupBoxSearch_SEA);
            this.panelLeft_SEA.Controls.Add(this.groupBoxInput_SEA);
            this.panelLeft_SEA.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft_SEA.Location = new System.Drawing.Point(0, 49);
            this.panelLeft_SEA.Name = "panelLeft_SEA";
            this.panelLeft_SEA.Size = new System.Drawing.Size(280, 612);
            this.panelLeft_SEA.TabIndex = 2;
            // 
            // labelStats_SEA
            // 
            this.labelStats_SEA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelStats_SEA.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.labelStats_SEA.Location = new System.Drawing.Point(0, 440);
            this.labelStats_SEA.Name = "labelStats_SEA";
            this.labelStats_SEA.Padding = new System.Windows.Forms.Padding(10);
            this.labelStats_SEA.Size = new System.Drawing.Size(280, 172);
            this.labelStats_SEA.TabIndex = 2;
            this.labelStats_SEA.Text = "Статистика:\r\nНет данных";
            // 
            // groupBoxSearch_SEA
            // 
            this.groupBoxSearch_SEA.Controls.Add(this.buttonResetSearch_SEA);
            this.groupBoxSearch_SEA.Controls.Add(this.buttonSearch_SEA);
            this.groupBoxSearch_SEA.Controls.Add(this.textBoxSearchTopic_SEA);
            this.groupBoxSearch_SEA.Controls.Add(this.labelSearchTopic_SEA);
            this.groupBoxSearch_SEA.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxSearch_SEA.Location = new System.Drawing.Point(0, 330);
            this.groupBoxSearch_SEA.Name = "groupBoxSearch_SEA";
            this.groupBoxSearch_SEA.Size = new System.Drawing.Size(280, 110);
            this.groupBoxSearch_SEA.TabIndex = 1;
            this.groupBoxSearch_SEA.TabStop = false;
            this.groupBoxSearch_SEA.Text = "Поиск";
            // 
            // buttonResetSearch_SEA
            // 
            this.buttonResetSearch_SEA.Location = new System.Drawing.Point(155, 65);
            this.buttonResetSearch_SEA.Name = "buttonResetSearch_SEA";
            this.buttonResetSearch_SEA.Size = new System.Drawing.Size(100, 30);
            this.buttonResetSearch_SEA.TabIndex = 3;
            this.buttonResetSearch_SEA.Text = "Сброс";
            this.toolTipInfo_SEA.SetToolTip(this.buttonResetSearch_SEA, "Очистить фильтр и показать все записи");
            this.buttonResetSearch_SEA.UseVisualStyleBackColor = true;
            this.buttonResetSearch_SEA.Click += new System.EventHandler(this.buttonResetSearch_SEA_Click);
            // 
            // buttonSearch_SEA
            // 
            this.buttonSearch_SEA.Location = new System.Drawing.Point(20, 65);
            this.buttonSearch_SEA.Name = "buttonSearch_SEA";
            this.buttonSearch_SEA.Size = new System.Drawing.Size(100, 30);
            this.buttonSearch_SEA.TabIndex = 2;
            this.buttonSearch_SEA.Text = "Найти";
            this.toolTipInfo_SEA.SetToolTip(this.buttonSearch_SEA, "Найти записи по теме");
            this.buttonSearch_SEA.UseVisualStyleBackColor = true;
            this.buttonSearch_SEA.Click += new System.EventHandler(this.buttonSearch_SEA_Click);
            // 
            // textBoxSearchTopic_SEA
            // 
            this.textBoxSearchTopic_SEA.Location = new System.Drawing.Point(20, 40);
            this.textBoxSearchTopic_SEA.Name = "textBoxSearchTopic_SEA";
            this.textBoxSearchTopic_SEA.Size = new System.Drawing.Size(235, 23);
            this.textBoxSearchTopic_SEA.TabIndex = 1;
            // 
            // labelSearchTopic_SEA
            // 
            this.labelSearchTopic_SEA.AutoSize = true;
            this.labelSearchTopic_SEA.Location = new System.Drawing.Point(20, 22);
            this.labelSearchTopic_SEA.Name = "labelSearchTopic_SEA";
            this.labelSearchTopic_SEA.Size = new System.Drawing.Size(137, 15);
            this.labelSearchTopic_SEA.TabIndex = 0;
            this.labelSearchTopic_SEA.Text = "Введите тему для поиска:";
            // 
            // groupBoxInput_SEA
            // 
            this.groupBoxInput_SEA.Controls.Add(this.buttonDeleteRecord_SEA);
            this.groupBoxInput_SEA.Controls.Add(this.buttonAddRecord_SEA);
            this.groupBoxInput_SEA.Controls.Add(this.textBoxActorRole_SEA);
            this.groupBoxInput_SEA.Controls.Add(this.labelActorRole_SEA);
            this.groupBoxInput_SEA.Controls.Add(this.textBoxActorName_SEA);
            this.groupBoxInput_SEA.Controls.Add(this.labelActorName_SEA);
            this.groupBoxInput_SEA.Controls.Add(this.numericUpDownCost_SEA);
            this.groupBoxInput_SEA.Controls.Add(this.labelCost_SEA);
            this.groupBoxInput_SEA.Controls.Add(this.textBoxTopic_SEA);
            this.groupBoxInput_SEA.Controls.Add(this.labelTopic_SEA);
            this.groupBoxInput_SEA.Controls.Add(this.numericUpDownDuration_SEA);
            this.groupBoxInput_SEA.Controls.Add(this.labelDuration_SEA);
            this.groupBoxInput_SEA.Controls.Add(this.dateTimePickerDate_SEA);
            this.groupBoxInput_SEA.Controls.Add(this.labelDate_SEA);
            this.groupBoxInput_SEA.Controls.Add(this.textBoxCode_SEA);
            this.groupBoxInput_SEA.Controls.Add(this.labelCode_SEA);
            this.groupBoxInput_SEA.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBoxInput_SEA.Location = new System.Drawing.Point(0, 0);
            this.groupBoxInput_SEA.Name = "groupBoxInput_SEA";
            this.groupBoxInput_SEA.Size = new System.Drawing.Size(280, 330);
            this.groupBoxInput_SEA.TabIndex = 0;
            this.groupBoxInput_SEA.TabStop = false;
            this.groupBoxInput_SEA.Text = "Добавление / Редактирование";
            // 
            // buttonDeleteRecord_SEA
            // 
            this.buttonDeleteRecord_SEA.Location = new System.Drawing.Point(155, 290);
            this.buttonDeleteRecord_SEA.Name = "buttonDeleteRecord_SEA";
            this.buttonDeleteRecord_SEA.Size = new System.Drawing.Size(100, 30);
            this.buttonDeleteRecord_SEA.TabIndex = 15;
            this.buttonDeleteRecord_SEA.Text = "Удалить";
            this.toolTipInfo_SEA.SetToolTip(this.buttonDeleteRecord_SEA, "Удалить выбранную запись");
            this.buttonDeleteRecord_SEA.UseVisualStyleBackColor = true;
            this.buttonDeleteRecord_SEA.Click += new System.EventHandler(this.buttonDeleteRecord_SEA_Click);
            // 
            // buttonAddRecord_SEA
            // 
            this.buttonAddRecord_SEA.Location = new System.Drawing.Point(20, 290);
            this.buttonAddRecord_SEA.Name = "buttonAddRecord_SEA";
            this.buttonAddRecord_SEA.Size = new System.Drawing.Size(120, 30);
            this.buttonAddRecord_SEA.TabIndex = 14;
            this.buttonAddRecord_SEA.Text = "Добавить / Обновить";
            this.toolTipInfo_SEA.SetToolTip(this.buttonAddRecord_SEA, "Добавить новую запись");
            this.buttonAddRecord_SEA.UseVisualStyleBackColor = true;
            this.buttonAddRecord_SEA.Click += new System.EventHandler(this.buttonAddRecord_SEA_Click);
            // 
            // textBoxActorRole_SEA
            // 
            this.textBoxActorRole_SEA.Location = new System.Drawing.Point(20, 260);
            this.textBoxActorRole_SEA.Name = "textBoxActorRole_SEA";
            this.textBoxActorRole_SEA.Size = new System.Drawing.Size(235, 23);
            this.textBoxActorRole_SEA.TabIndex = 13;
            // 
            // labelActorRole_SEA
            // 
            this.labelActorRole_SEA.AutoSize = true;
            this.labelActorRole_SEA.Location = new System.Drawing.Point(20, 242);
            this.labelActorRole_SEA.Name = "labelActorRole_SEA";
            this.labelActorRole_SEA.Size = new System.Drawing.Size(53, 15);
            this.labelActorRole_SEA.TabIndex = 12;
            this.labelActorRole_SEA.Text = "Амплуа";
            // 
            // textBoxActorName_SEA
            // 
            this.textBoxActorName_SEA.Location = new System.Drawing.Point(20, 205);
            this.textBoxActorName_SEA.Name = "textBoxActorName_SEA";
            this.textBoxActorName_SEA.Size = new System.Drawing.Size(235, 23);
            this.textBoxActorName_SEA.TabIndex = 11;
            // 
            // labelActorName_SEA
            // 
            this.labelActorName_SEA.AutoSize = true;
            this.labelActorName_SEA.Location = new System.Drawing.Point(20, 187);
            this.labelActorName_SEA.Name = "labelActorName_SEA";
            this.labelActorName_SEA.Size = new System.Drawing.Size(122, 15);
            this.labelActorName_SEA.TabIndex = 10;
            this.labelActorName_SEA.Text = "ФИО Актёра";
            // 
            // numericUpDownCost_SEA
            // 
            this.numericUpDownCost_SEA.DecimalPlaces = 2;
            this.numericUpDownCost_SEA.Location = new System.Drawing.Point(20, 150);
            this.numericUpDownCost_SEA.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numericUpDownCost_SEA.Name = "numericUpDownCost_SEA";
            this.numericUpDownCost_SEA.Size = new System.Drawing.Size(235, 23);
            this.numericUpDownCost_SEA.TabIndex = 9;
            // 
            // labelCost_SEA
            // 
            this.labelCost_SEA.AutoSize = true;
            this.labelCost_SEA.Location = new System.Drawing.Point(20, 132);
            this.labelCost_SEA.Name = "labelCost_SEA";
            this.labelCost_SEA.Size = new System.Drawing.Size(67, 15);
            this.labelCost_SEA.TabIndex = 8;
            this.labelCost_SEA.Text = "Стоимость";
            // 
            // textBoxTopic_SEA
            // 
            this.textBoxTopic_SEA.Location = new System.Drawing.Point(20, 95);
            this.textBoxTopic_SEA.Name = "textBoxTopic_SEA";
            this.textBoxTopic_SEA.Size = new System.Drawing.Size(235, 23);
            this.textBoxTopic_SEA.TabIndex = 7;
            // 
            // labelTopic_SEA
            // 
            this.labelTopic_SEA.AutoSize = true;
            this.labelTopic_SEA.Location = new System.Drawing.Point(20, 77);
            this.labelTopic_SEA.Name = "labelTopic_SEA";
            this.labelTopic_SEA.Size = new System.Drawing.Size(39, 15);
            this.labelTopic_SEA.TabIndex = 6;
            this.labelTopic_SEA.Text = "Тема";
            // 
            // numericUpDownDuration_SEA
            // 
            this.numericUpDownDuration_SEA.DecimalPlaces = 1;
            this.numericUpDownDuration_SEA.Location = new System.Drawing.Point(155, 43);
            this.numericUpDownDuration_SEA.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numericUpDownDuration_SEA.Name = "numericUpDownDuration_SEA";
            this.numericUpDownDuration_SEA.Size = new System.Drawing.Size(100, 23);
            this.numericUpDownDuration_SEA.TabIndex = 5;
            // 
            // labelDuration_SEA
            // 
            this.labelDuration_SEA.AutoSize = true;
            this.labelDuration_SEA.Location = new System.Drawing.Point(155, 25);
            this.labelDuration_SEA.Name = "labelDuration_SEA";
            this.labelDuration_SEA.Size = new System.Drawing.Size(87, 15);
            this.labelDuration_SEA.TabIndex = 4;
            this.labelDuration_SEA.Text = "Длительность";
            // 
            // dateTimePickerDate_SEA
            // 
            this.dateTimePickerDate_SEA.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePickerDate_SEA.Location = new System.Drawing.Point(155, 95);
            this.dateTimePickerDate_SEA.Name = "dateTimePickerDate_SEA";
            this.dateTimePickerDate_SEA.Size = new System.Drawing.Size(100, 23);
            this.dateTimePickerDate_SEA.TabIndex = 3;
            // 
            // labelDate_SEA
            // 
            this.labelDate_SEA.AutoSize = true;
            this.labelDate_SEA.Location = new System.Drawing.Point(155, 77);
            this.labelDate_SEA.Name = "labelDate_SEA";
            this.labelDate_SEA.Size = new System.Drawing.Size(33, 15);
            this.labelDate_SEA.TabIndex = 2;
            this.labelDate_SEA.Text = "Дата";
            // 
            // textBoxCode_SEA
            // 
            this.textBoxCode_SEA.Location = new System.Drawing.Point(20, 43);
            this.textBoxCode_SEA.Name = "textBoxCode_SEA";
            this.textBoxCode_SEA.Size = new System.Drawing.Size(100, 23);
            this.textBoxCode_SEA.TabIndex = 1;
            // 
            // labelCode_SEA
            // 
            this.labelCode_SEA.AutoSize = true;
            this.labelCode_SEA.Location = new System.Drawing.Point(20, 25);
            this.labelCode_SEA.Name = "labelCode_SEA";
            this.labelCode_SEA.Size = new System.Drawing.Size(32, 15);
            this.labelCode_SEA.TabIndex = 0;
            this.labelCode_SEA.Text = "Код";
            // 
            // chartCosts_SEA
            // 
            chartArea1.Name = "ChartArea1";
            this.chartCosts_SEA.ChartAreas.Add(chartArea1);
            this.chartCosts_SEA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartCosts_SEA.Location = new System.Drawing.Point(280, 349);
            this.chartCosts_SEA.Name = "chartCosts_SEA";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            series1.Name = "Series1";
            this.chartCosts_SEA.Series.Add(series1);
            this.chartCosts_SEA.Size = new System.Drawing.Size(704, 312);
            this.chartCosts_SEA.TabIndex = 4;
            // 
            // dataGridViewClips_SEA
            // 
            this.dataGridViewClips_SEA.AllowUserToAddRows = false;
            this.dataGridViewClips_SEA.AllowUserToDeleteRows = false;
            this.dataGridViewClips_SEA.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewClips_SEA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewClips_SEA.Dock = System.Windows.Forms.DockStyle.Top;
            this.dataGridViewClips_SEA.Location = new System.Drawing.Point(280, 49);
            this.dataGridViewClips_SEA.Name = "dataGridViewClips_SEA";
            this.dataGridViewClips_SEA.ReadOnly = true;
            this.dataGridViewClips_SEA.RowHeadersVisible = false;
            this.dataGridViewClips_SEA.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewClips_SEA.Size = new System.Drawing.Size(704, 300);
            this.dataGridViewClips_SEA.TabIndex = 3;
            this.dataGridViewClips_SEA.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewClips_SEA_CellClick);
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 661);
            this.Controls.Add(this.chartCosts_SEA);
            this.Controls.Add(this.dataGridViewClips_SEA);
            this.Controls.Add(this.panelLeft_SEA);
            this.Controls.Add(this.toolStripMain_SEA);
            this.Controls.Add(this.menuStripMain_SEA);
            this.MainMenuStrip = this.menuStripMain_SEA;
            this.MinimumSize = new System.Drawing.Size(800, 600);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Каталог видеоклипов | Sprint 7 | SerkovEA";
            this.menuStripMain_SEA.ResumeLayout(false);
            this.menuStripMain_SEA.PerformLayout();
            this.toolStripMain_SEA.ResumeLayout(false);
            this.toolStripMain_SEA.PerformLayout();
            this.panelLeft_SEA.ResumeLayout(false);
            this.groupBoxSearch_SEA.ResumeLayout(false);
            this.groupBoxSearch_SEA.PerformLayout();
            this.groupBoxInput_SEA.ResumeLayout(false);
            this.groupBoxInput_SEA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownCost_SEA)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDuration_SEA)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartCosts_SEA)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewClips_SEA)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStripMain_SEA;
        private System.Windows.Forms.ToolStripMenuItem файлToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuItemOpen_SEA;
        private System.Windows.Forms.ToolStripMenuItem menuItemSave_SEA;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem menuItemExit_SEA;
        private System.Windows.Forms.ToolStripMenuItem справкаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuItemManual_SEA;
        private System.Windows.Forms.ToolStripMenuItem menuItemAbout_SEA;
        private System.Windows.Forms.ToolStrip toolStripMain_SEA;
        private System.Windows.Forms.ToolStripButton buttonOpenFile_SEA;
        private System.Windows.Forms.ToolStripButton buttonSaveFile_SEA;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolTip toolTipInfo_SEA;
        private System.Windows.Forms.Panel panelLeft_SEA;
        private System.Windows.Forms.GroupBox groupBoxInput_SEA;
        private System.Windows.Forms.DataGridView dataGridViewClips_SEA;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartCosts_SEA;
        private System.Windows.Forms.GroupBox groupBoxSearch_SEA;
        private System.Windows.Forms.Label labelStats_SEA;
        private System.Windows.Forms.Button buttonDeleteRecord_SEA;
        private System.Windows.Forms.Button buttonAddRecord_SEA;
        private System.Windows.Forms.TextBox textBoxActorRole_SEA;
        private System.Windows.Forms.Label labelActorRole_SEA;
        private System.Windows.Forms.TextBox textBoxActorName_SEA;
        private System.Windows.Forms.Label labelActorName_SEA;
        private System.Windows.Forms.NumericUpDown numericUpDownCost_SEA;
        private System.Windows.Forms.Label labelCost_SEA;
        private System.Windows.Forms.TextBox textBoxTopic_SEA;
        private System.Windows.Forms.Label labelTopic_SEA;
        private System.Windows.Forms.NumericUpDown numericUpDownDuration_SEA;
        private System.Windows.Forms.Label labelDuration_SEA;
        private System.Windows.Forms.DateTimePicker dateTimePickerDate_SEA;
        private System.Windows.Forms.Label labelDate_SEA;
        private System.Windows.Forms.TextBox textBoxCode_SEA;
        private System.Windows.Forms.Label labelCode_SEA;
        private System.Windows.Forms.Button buttonResetSearch_SEA;
        private System.Windows.Forms.Button buttonSearch_SEA;
        private System.Windows.Forms.TextBox textBoxSearchTopic_SEA;
        private System.Windows.Forms.Label labelSearchTopic_SEA;
    }
}