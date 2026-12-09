namespace LibraryProject.Views.Export
{
    partial class ExportView
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            lblPageTitle = new Label();
            lblPageDescription = new Label();
            pnlExportSettings = new Panel();
            cmbExportFormat = new ComboBox();
            lblExportFormat = new Label();
            cmbDataType = new ComboBox();
            lblDataType = new Label();
            lblSettingsTitle = new Label();
            btnExport = new Button();
            lblExportInfo = new Label();
            pnlExportSettings.SuspendLayout();
            SuspendLayout();
            // 
            // lblPageTitle
            // 
            lblPageTitle.BackColor = Color.Transparent;
            lblPageTitle.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblPageTitle.ForeColor = Color.FromArgb(104, 70, 83);
            lblPageTitle.Location = new Point(30, 25);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(600, 45);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "Экспорт данных";
            lblPageTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPageDescription
            // 
            lblPageDescription.BackColor = Color.Transparent;
            lblPageDescription.ForeColor = Color.FromArgb(185, 121, 145);
            lblPageDescription.Location = new Point(30, 75);
            lblPageDescription.Name = "lblPageDescription";
            lblPageDescription.Size = new Size(700, 30);
            lblPageDescription.TabIndex = 1;
            lblPageDescription.Text = "Сохранение данных библиотеки в выбранном формате";
            lblPageDescription.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlExportSettings
            // 
            pnlExportSettings.BackColor = Color.White;
            pnlExportSettings.BorderStyle = BorderStyle.FixedSingle;
            pnlExportSettings.Controls.Add(lblExportInfo);
            pnlExportSettings.Controls.Add(btnExport);
            pnlExportSettings.Controls.Add(cmbExportFormat);
            pnlExportSettings.Controls.Add(lblExportFormat);
            pnlExportSettings.Controls.Add(cmbDataType);
            pnlExportSettings.Controls.Add(lblDataType);
            pnlExportSettings.Controls.Add(lblSettingsTitle);
            pnlExportSettings.Location = new Point(30, 140);
            pnlExportSettings.Name = "pnlExportSettings";
            pnlExportSettings.Size = new Size(850, 390);
            pnlExportSettings.TabIndex = 2;
            // 
            // cmbExportFormat
            // 
            cmbExportFormat.BackColor = Color.White;
            cmbExportFormat.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbExportFormat.FlatStyle = FlatStyle.Flat;
            cmbExportFormat.ForeColor = Color.FromArgb(104, 70, 83);
            cmbExportFormat.FormattingEnabled = true;
            cmbExportFormat.Items.AddRange(new object[] { "CSV (.csv)", "JSON (.json)", "TXT (.txt)" });
            cmbExportFormat.Location = new Point(25, 242);
            cmbExportFormat.Name = "cmbExportFormat";
            cmbExportFormat.Size = new Size(350, 36);
            cmbExportFormat.TabIndex = 4;
            // 
            // lblExportFormat
            // 
            lblExportFormat.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblExportFormat.ForeColor = Color.FromArgb(104, 70, 83);
            lblExportFormat.Location = new Point(25, 214);
            lblExportFormat.Name = "lblExportFormat";
            lblExportFormat.Size = new Size(400, 25);
            lblExportFormat.TabIndex = 3;
            lblExportFormat.Text = "Выберите формат файла:";
            // 
            // cmbDataType
            // 
            cmbDataType.BackColor = Color.White;
            cmbDataType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDataType.FlatStyle = FlatStyle.Flat;
            cmbDataType.ForeColor = Color.FromArgb(104, 70, 83);
            cmbDataType.FormattingEnabled = true;
            cmbDataType.Items.AddRange(new object[] { "Книги", "Читатели", "Выдачи", "История операций" });
            cmbDataType.Location = new Point(25, 140);
            cmbDataType.Name = "cmbDataType";
            cmbDataType.Size = new Size(350, 36);
            cmbDataType.TabIndex = 2;
            // 
            // lblDataType
            // 
            lblDataType.AutoSize = true;
            lblDataType.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblDataType.ForeColor = Color.FromArgb(104, 70, 83);
            lblDataType.Location = new Point(25, 109);
            lblDataType.Name = "lblDataType";
            lblDataType.Size = new Size(314, 28);
            lblDataType.TabIndex = 1;
            lblDataType.Text = "Выберите данные для экспорта";
            lblDataType.Click += lblDataType_Click;
            // 
            // lblSettingsTitle
            // 
            lblSettingsTitle.BackColor = Color.Transparent;
            lblSettingsTitle.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblSettingsTitle.ForeColor = Color.FromArgb(104, 70, 83);
            lblSettingsTitle.Location = new Point(25, 12);
            lblSettingsTitle.Name = "lblSettingsTitle";
            lblSettingsTitle.Size = new Size(350, 35);
            lblSettingsTitle.TabIndex = 0;
            lblSettingsTitle.Text = "Настройки экспорта";
            lblSettingsTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnExport
            // 
            btnExport.BackColor = Color.FromArgb(185, 121, 145);
            btnExport.Cursor = Cursors.Hand;
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnExport.ForeColor = Color.White;
            btnExport.Location = new Point(25, 330);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(250, 45);
            btnExport.TabIndex = 5;
            btnExport.Text = "Экспортировать данные";
            btnExport.UseVisualStyleBackColor = false;
            // 
            // lblExportInfo
            // 
            lblExportInfo.BackColor = Color.Transparent;
            lblExportInfo.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblExportInfo.ForeColor = Color.FromArgb(185, 121, 145);
            lblExportInfo.Location = new Point(25, 47);
            lblExportInfo.Name = "lblExportInfo";
            lblExportInfo.Size = new Size(780, 62);
            lblExportInfo.TabIndex = 6;
            lblExportInfo.Text = "Выберите тип данных и формат файла, затем нажмите кнопку экспорта. Данные будут сохранены в выбранном вами месте.";
            lblExportInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // ExportView
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 245, 247);
            Controls.Add(pnlExportSettings);
            Controls.Add(lblPageDescription);
            Controls.Add(lblPageTitle);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Name = "ExportView";
            Size = new Size(900, 700);
            pnlExportSettings.ResumeLayout(false);
            pnlExportSettings.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblPageTitle;
        private Label lblPageDescription;
        private Panel pnlExportSettings;
        private Label lblSettingsTitle;
        private Label lblDataType;
        private ComboBox cmbDataType;
        private ComboBox cmbExportFormat;
        private Label lblExportFormat;
        private Label lblExportInfo;
        private Button btnExport;
    }
}
