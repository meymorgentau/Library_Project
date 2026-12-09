namespace LibraryProject.Views.Loans
{
    partial class LoansView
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
            pnlLoanToolbar = new Panel();
            cmbLoanStatus = new ComboBox();
            txtLoanSearch = new TextBox();
            pnlLoanActions = new Panel();
            btnExtendLoan = new Button();
            btnReturnBook = new Button();
            btnIssueBook = new Button();
            dgvLoans = new DataGridView();
            lblLoanCount = new Label();
            pnlLoanToolbar.SuspendLayout();
            pnlLoanActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoans).BeginInit();
            SuspendLayout();
            // 
            // lblPageTitle
            // 
            lblPageTitle.BackColor = Color.Transparent;
            lblPageTitle.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblPageTitle.ForeColor = Color.FromArgb(104, 70, 83);
            lblPageTitle.Location = new Point(30, 25);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(650, 45);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "Выдача и возврат книг";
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
            lblPageDescription.Text = "Оформление выдачи, возврата и продления книг";
            lblPageDescription.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlLoanToolbar
            // 
            pnlLoanToolbar.Controls.Add(cmbLoanStatus);
            pnlLoanToolbar.Controls.Add(txtLoanSearch);
            pnlLoanToolbar.Location = new Point(30, 108);
            pnlLoanToolbar.Name = "pnlLoanToolbar";
            pnlLoanToolbar.Size = new Size(850, 65);
            pnlLoanToolbar.TabIndex = 2;
            // 
            // cmbLoanStatus
            // 
            cmbLoanStatus.BackColor = Color.White;
            cmbLoanStatus.Cursor = Cursors.Hand;
            cmbLoanStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLoanStatus.FlatStyle = FlatStyle.Flat;
            cmbLoanStatus.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            cmbLoanStatus.ForeColor = Color.FromArgb(104, 70, 83);
            cmbLoanStatus.FormattingEnabled = true;
            cmbLoanStatus.Items.AddRange(new object[] { "Все выдачи", "Активные", "Просроченные", "Завершённые" });
            cmbLoanStatus.Location = new Point(356, 17);
            cmbLoanStatus.Name = "cmbLoanStatus";
            cmbLoanStatus.Size = new Size(200, 33);
            cmbLoanStatus.TabIndex = 1;
            // 
            // txtLoanSearch
            // 
            txtLoanSearch.BackColor = Color.White;
            txtLoanSearch.BorderStyle = BorderStyle.FixedSingle;
            txtLoanSearch.ForeColor = Color.FromArgb(104, 70, 83);
            txtLoanSearch.Location = new Point(0, 17);
            txtLoanSearch.Name = "txtLoanSearch";
            txtLoanSearch.Size = new Size(350, 34);
            txtLoanSearch.TabIndex = 0;
            // 
            // pnlLoanActions
            // 
            pnlLoanActions.BackColor = Color.Transparent;
            pnlLoanActions.Controls.Add(btnExtendLoan);
            pnlLoanActions.Controls.Add(btnReturnBook);
            pnlLoanActions.Controls.Add(btnIssueBook);
            pnlLoanActions.Location = new Point(30, 179);
            pnlLoanActions.Name = "pnlLoanActions";
            pnlLoanActions.Size = new Size(850, 55);
            pnlLoanActions.TabIndex = 3;
            // 
            // btnExtendLoan
            // 
            btnExtendLoan.BackColor = Color.FromArgb(246, 220, 229);
            btnExtendLoan.Cursor = Cursors.Hand;
            btnExtendLoan.FlatAppearance.BorderSize = 0;
            btnExtendLoan.FlatStyle = FlatStyle.Flat;
            btnExtendLoan.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnExtendLoan.ForeColor = Color.FromArgb(104, 70, 83);
            btnExtendLoan.Location = new Point(570, 0);
            btnExtendLoan.Name = "btnExtendLoan";
            btnExtendLoan.Size = new Size(280, 40);
            btnExtendLoan.TabIndex = 2;
            btnExtendLoan.Text = "Продлить срок";
            btnExtendLoan.UseVisualStyleBackColor = false;
            // 
            // btnReturnBook
            // 
            btnReturnBook.BackColor = Color.FromArgb(233, 184, 201);
            btnReturnBook.Cursor = Cursors.Hand;
            btnReturnBook.FlatAppearance.BorderSize = 0;
            btnReturnBook.FlatStyle = FlatStyle.Flat;
            btnReturnBook.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnReturnBook.ForeColor = Color.FromArgb(104, 70, 83);
            btnReturnBook.Location = new Point(286, 0);
            btnReturnBook.Name = "btnReturnBook";
            btnReturnBook.Size = new Size(280, 40);
            btnReturnBook.TabIndex = 1;
            btnReturnBook.Text = "Вернуть книгу";
            btnReturnBook.UseVisualStyleBackColor = false;
            // 
            // btnIssueBook
            // 
            btnIssueBook.BackColor = Color.FromArgb(185, 121, 145);
            btnIssueBook.Cursor = Cursors.Hand;
            btnIssueBook.FlatAppearance.BorderSize = 0;
            btnIssueBook.FlatStyle = FlatStyle.Flat;
            btnIssueBook.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            btnIssueBook.ForeColor = Color.White;
            btnIssueBook.Location = new Point(0, 0);
            btnIssueBook.Name = "btnIssueBook";
            btnIssueBook.Size = new Size(280, 40);
            btnIssueBook.TabIndex = 0;
            btnIssueBook.Text = "+ Выдать книгу";
            btnIssueBook.UseVisualStyleBackColor = false;
            // 
            // dgvLoans
            // 
            dgvLoans.AllowUserToAddRows = false;
            dgvLoans.AllowUserToDeleteRows = false;
            dgvLoans.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvLoans.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLoans.BackgroundColor = Color.White;
            dgvLoans.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(246, 220, 229);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(104, 70, 83);
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvLoans.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvLoans.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(104, 70, 83);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(233, 184, 201);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(104, 70, 83);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvLoans.DefaultCellStyle = dataGridViewCellStyle4;
            dgvLoans.EnableHeadersVisualStyles = false;
            dgvLoans.GridColor = Color.FromArgb(246, 220, 229);
            dgvLoans.Location = new Point(30, 256);
            dgvLoans.MultiSelect = false;
            dgvLoans.Name = "dgvLoans";
            dgvLoans.ReadOnly = true;
            dgvLoans.RowHeadersVisible = false;
            dgvLoans.RowHeadersWidth = 62;
            dgvLoans.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLoans.Size = new Size(850, 400);
            dgvLoans.TabIndex = 4;
            // 
            // lblLoanCount
            // 
            lblLoanCount.BackColor = Color.Transparent;
            lblLoanCount.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblLoanCount.ForeColor = Color.FromArgb(185, 121, 145);
            lblLoanCount.Location = new Point(30, 659);
            lblLoanCount.Name = "lblLoanCount";
            lblLoanCount.Size = new Size(300, 25);
            lblLoanCount.TabIndex = 5;
            lblLoanCount.Text = "Всего выдач: 0";
            lblLoanCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // LoansView
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 245, 247);
            Controls.Add(lblLoanCount);
            Controls.Add(dgvLoans);
            Controls.Add(pnlLoanActions);
            Controls.Add(pnlLoanToolbar);
            Controls.Add(lblPageDescription);
            Controls.Add(lblPageTitle);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Name = "LoansView";
            Size = new Size(900, 700);
            pnlLoanToolbar.ResumeLayout(false);
            pnlLoanToolbar.PerformLayout();
            pnlLoanActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLoans).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblPageTitle;
        private Label lblPageDescription;
        private Panel pnlLoanToolbar;
        private TextBox txtLoanSearch;
        private ComboBox cmbLoanStatus;
        private Panel pnlLoanActions;
        private Button btnIssueBook;
        private Button btnReturnBook;
        private Button btnExtendLoan;
        private DataGridView dgvLoans;
        private Label lblLoanCount;
    }
}
