namespace LibraryProject.Views.Readers
{
    partial class ReadersView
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            lblPageTitle = new Label();
            lblPageDescription = new Label();
            pnlReaderToolbar = new Panel();
            txtReaderSearch = new TextBox();
            pnlReaderActions = new Panel();
            btnDeleteReader = new Button();
            btnEditReader = new Button();
            btnAddReader = new Button();
            dgvReaders = new DataGridView();
            lblReaderCount = new Label();
            pnlReaderToolbar.SuspendLayout();
            pnlReaderActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReaders).BeginInit();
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
            lblPageTitle.Text = "Читатели";
            lblPageTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPageDescription
            // 
            lblPageDescription.BackColor = Color.Transparent;
            lblPageDescription.ForeColor = Color.FromArgb(185, 121, 145);
            lblPageDescription.Location = new Point(30, 75);
            lblPageDescription.Name = "lblPageDescription";
            lblPageDescription.Size = new Size(650, 30);
            lblPageDescription.TabIndex = 1;
            lblPageDescription.Text = "Управление читателями библиотеки";
            lblPageDescription.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlReaderToolbar
            // 
            pnlReaderToolbar.Controls.Add(txtReaderSearch);
            pnlReaderToolbar.Location = new Point(30, 118);
            pnlReaderToolbar.Name = "pnlReaderToolbar";
            pnlReaderToolbar.Size = new Size(850, 65);
            pnlReaderToolbar.TabIndex = 2;
            // 
            // txtReaderSearch
            // 
            txtReaderSearch.BackColor = Color.White;
            txtReaderSearch.BorderStyle = BorderStyle.FixedSingle;
            txtReaderSearch.ForeColor = Color.FromArgb(104, 70, 83);
            txtReaderSearch.Location = new Point(0, 16);
            txtReaderSearch.Name = "txtReaderSearch";
            txtReaderSearch.Size = new Size(365, 34);
            txtReaderSearch.TabIndex = 0;
            // 
            // pnlReaderActions
            // 
            pnlReaderActions.BackColor = Color.Transparent;
            pnlReaderActions.Controls.Add(btnDeleteReader);
            pnlReaderActions.Controls.Add(btnEditReader);
            pnlReaderActions.Controls.Add(btnAddReader);
            pnlReaderActions.Location = new Point(30, 189);
            pnlReaderActions.Name = "pnlReaderActions";
            pnlReaderActions.Size = new Size(850, 55);
            pnlReaderActions.TabIndex = 3;
            // 
            // btnDeleteReader
            // 
            btnDeleteReader.BackColor = Color.FromArgb(246, 220, 229);
            btnDeleteReader.Cursor = Cursors.Hand;
            btnDeleteReader.FlatAppearance.BorderSize = 0;
            btnDeleteReader.FlatStyle = FlatStyle.Flat;
            btnDeleteReader.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnDeleteReader.ForeColor = Color.FromArgb(104, 70, 83);
            btnDeleteReader.Location = new Point(570, 0);
            btnDeleteReader.Name = "btnDeleteReader";
            btnDeleteReader.Size = new Size(280, 40);
            btnDeleteReader.TabIndex = 2;
            btnDeleteReader.Text = "Удалить";
            btnDeleteReader.UseVisualStyleBackColor = false;
            // 
            // btnEditReader
            // 
            btnEditReader.BackColor = Color.FromArgb(233, 184, 201);
            btnEditReader.Cursor = Cursors.Hand;
            btnEditReader.FlatAppearance.BorderSize = 0;
            btnEditReader.FlatStyle = FlatStyle.Flat;
            btnEditReader.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnEditReader.ForeColor = Color.FromArgb(104, 70, 83);
            btnEditReader.Location = new Point(286, 0);
            btnEditReader.Name = "btnEditReader";
            btnEditReader.Size = new Size(280, 40);
            btnEditReader.TabIndex = 1;
            btnEditReader.Text = "Редактировать";
            btnEditReader.UseVisualStyleBackColor = false;
            // 
            // btnAddReader
            // 
            btnAddReader.BackColor = Color.FromArgb(185, 121, 145);
            btnAddReader.Cursor = Cursors.Hand;
            btnAddReader.FlatAppearance.BorderSize = 0;
            btnAddReader.FlatStyle = FlatStyle.Flat;
            btnAddReader.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnAddReader.ForeColor = Color.White;
            btnAddReader.Location = new Point(0, 0);
            btnAddReader.Name = "btnAddReader";
            btnAddReader.Size = new Size(280, 40);
            btnAddReader.TabIndex = 0;
            btnAddReader.Text = "+ Добавить";
            btnAddReader.UseVisualStyleBackColor = false;
            // 
            // dgvReaders
            // 
            dgvReaders.AllowUserToAddRows = false;
            dgvReaders.AllowUserToDeleteRows = false;
            dgvReaders.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvReaders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReaders.BackgroundColor = Color.White;
            dgvReaders.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(246, 220, 229);
            dataGridViewCellStyle3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(104, 70, 83);
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvReaders.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvReaders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(104, 70, 83);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(233, 184, 201);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(104, 70, 83);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvReaders.DefaultCellStyle = dataGridViewCellStyle4;
            dgvReaders.EnableHeadersVisualStyles = false;
            dgvReaders.GridColor = Color.FromArgb(246, 220, 229);
            dgvReaders.Location = new Point(30, 250);
            dgvReaders.MultiSelect = false;
            dgvReaders.Name = "dgvReaders";
            dgvReaders.ReadOnly = true;
            dgvReaders.RowHeadersVisible = false;
            dgvReaders.RowHeadersWidth = 62;
            dgvReaders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReaders.Size = new Size(850, 400);
            dgvReaders.TabIndex = 4;
            // 
            // lblReaderCount
            // 
            lblReaderCount.BackColor = Color.Transparent;
            lblReaderCount.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblReaderCount.ForeColor = Color.FromArgb(185, 121, 145);
            lblReaderCount.Location = new Point(30, 653);
            lblReaderCount.Name = "lblReaderCount";
            lblReaderCount.Size = new Size(300, 25);
            lblReaderCount.TabIndex = 5;
            lblReaderCount.Text = "Всего читателей: 0";
            lblReaderCount.TextAlign = ContentAlignment.MiddleLeft;
            lblReaderCount.Click += lblReaderCount_Click;
            // 
            // ReadersView
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 245, 247);
            Controls.Add(lblReaderCount);
            Controls.Add(dgvReaders);
            Controls.Add(pnlReaderActions);
            Controls.Add(pnlReaderToolbar);
            Controls.Add(lblPageDescription);
            Controls.Add(lblPageTitle);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Name = "ReadersView";
            Size = new Size(900, 700);
            pnlReaderToolbar.ResumeLayout(false);
            pnlReaderToolbar.PerformLayout();
            pnlReaderActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReaders).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblPageTitle;
        private Label lblPageDescription;
        private Panel pnlReaderToolbar;
        private TextBox txtReaderSearch;
        private Panel pnlReaderActions;
        private Button btnAddReader;
        private Button btnEditReader;
        private Button btnDeleteReader;
        private DataGridView dgvReaders;
        private Label lblReaderCount;
    }
}
