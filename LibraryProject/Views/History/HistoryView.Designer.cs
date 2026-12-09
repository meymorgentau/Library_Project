namespace LibraryProject.Views.History
{
    partial class HistoryView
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblPageTitle = new Label();
            lblPageDescription = new Label();
            pnlHistoryToolbar = new Panel();
            txtHistorySearch = new TextBox();
            cmbHistoryFilter = new ComboBox();
            dgvHistory = new DataGridView();
            lblHistoryCount = new Label();
            pnlHistoryToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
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
            lblPageTitle.Text = "История операций";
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
            lblPageDescription.Text = "История действий с книгами и читателями";
            lblPageDescription.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlHistoryToolbar
            // 
            pnlHistoryToolbar.Controls.Add(cmbHistoryFilter);
            pnlHistoryToolbar.Controls.Add(txtHistorySearch);
            pnlHistoryToolbar.Location = new Point(30, 125);
            pnlHistoryToolbar.Name = "pnlHistoryToolbar";
            pnlHistoryToolbar.Size = new Size(850, 65);
            pnlHistoryToolbar.TabIndex = 2;
            // 
            // txtHistorySearch
            // 
            txtHistorySearch.BackColor = Color.White;
            txtHistorySearch.BorderStyle = BorderStyle.FixedSingle;
            txtHistorySearch.ForeColor = Color.FromArgb(104, 70, 83);
            txtHistorySearch.Location = new Point(0, 17);
            txtHistorySearch.Name = "txtHistorySearch";
            txtHistorySearch.Size = new Size(300, 34);
            txtHistorySearch.TabIndex = 0;
            // 
            // cmbHistoryFilter
            // 
            cmbHistoryFilter.BackColor = Color.White;
            cmbHistoryFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHistoryFilter.FlatStyle = FlatStyle.Flat;
            cmbHistoryFilter.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            cmbHistoryFilter.ForeColor = Color.FromArgb(104, 70, 83);
            cmbHistoryFilter.FormattingEnabled = true;
            cmbHistoryFilter.Items.AddRange(new object[] { "Все операции", "Выдача", "Возврат", "Продление" });
            cmbHistoryFilter.Location = new Point(306, 17);
            cmbHistoryFilter.Name = "cmbHistoryFilter";
            cmbHistoryFilter.Size = new Size(200, 33);
            cmbHistoryFilter.TabIndex = 1;
            // 
            // dgvHistory
            // 
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AllowUserToDeleteRows = false;
            dgvHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.BackgroundColor = Color.White;
            dgvHistory.BorderStyle = BorderStyle.None;
            dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(104, 70, 83);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(233, 184, 201);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(104, 70, 83);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvHistory.DefaultCellStyle = dataGridViewCellStyle1;
            dgvHistory.EnableHeadersVisualStyles = false;
            dgvHistory.GridColor = Color.FromArgb(246, 220, 229);
            dgvHistory.Location = new Point(30, 205);
            dgvHistory.MultiSelect = false;
            dgvHistory.Name = "dgvHistory";
            dgvHistory.ReadOnly = true;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(246, 220, 229);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(104, 70, 83);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvHistory.RowHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvHistory.RowHeadersVisible = false;
            dgvHistory.RowHeadersWidth = 62;
            dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistory.Size = new Size(850, 450);
            dgvHistory.TabIndex = 3;
            // 
            // lblHistoryCount
            // 
            lblHistoryCount.BackColor = Color.Transparent;
            lblHistoryCount.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblHistoryCount.ForeColor = Color.FromArgb(185, 121, 145);
            lblHistoryCount.Location = new Point(30, 658);
            lblHistoryCount.Name = "lblHistoryCount";
            lblHistoryCount.Size = new Size(300, 25);
            lblHistoryCount.TabIndex = 4;
            lblHistoryCount.Text = "Всего операций: 0";
            lblHistoryCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // HistoryView
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 245, 247);
            Controls.Add(lblHistoryCount);
            Controls.Add(dgvHistory);
            Controls.Add(pnlHistoryToolbar);
            Controls.Add(lblPageDescription);
            Controls.Add(lblPageTitle);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Name = "HistoryView";
            Size = new Size(900, 700);
            pnlHistoryToolbar.ResumeLayout(false);
            pnlHistoryToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblPageTitle;
        private Label lblPageDescription;
        private Panel pnlHistoryToolbar;
        private TextBox txtHistorySearch;
        private ComboBox cmbHistoryFilter;
        private DataGridView dgvHistory;
        private Label lblHistoryCount;
    }
}
