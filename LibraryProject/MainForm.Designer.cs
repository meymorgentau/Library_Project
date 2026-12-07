namespace LibraryProject
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            pnlSidebar = new Panel();
            lblAppTitle = new Label();
            pnlContent = new Panel();
            btnBooks = new Button();
            btnReaders = new Button();
            btnLoans = new Button();
            btnHistory = new Button();
            btnNotifications = new Button();
            btnExport = new Button();
            lblPageTitle = new Label();
            lblPageDescription = new Label();
            pnlBookToolbar = new Panel();
            txtBookSearch = new TextBox();
            cmbBookSort = new ComboBox();
            btnTableView = new Button();
            btnCardView = new Button();
            pnlBookActions = new Panel();
            btnAddBook = new Button();
            btnEditBook = new Button();
            btnDeleteBook = new Button();
            dgvBooks = new DataGridView();
            lblBookCount = new Label();
            pnlSidebar.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlBookToolbar.SuspendLayout();
            pnlBookActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(246, 220, 229);
            pnlSidebar.Controls.Add(btnExport);
            pnlSidebar.Controls.Add(btnNotifications);
            pnlSidebar.Controls.Add(btnHistory);
            pnlSidebar.Controls.Add(btnLoans);
            pnlSidebar.Controls.Add(btnReaders);
            pnlSidebar.Controls.Add(btnBooks);
            pnlSidebar.Controls.Add(lblAppTitle);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(230, 694);
            pnlSidebar.TabIndex = 0;
            // 
            // lblAppTitle
            // 
            lblAppTitle.BackColor = Color.Transparent;
            lblAppTitle.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblAppTitle.ForeColor = Color.FromArgb(104, 70, 83);
            lblAppTitle.Location = new Point(6, 20);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new Size(221, 45);
            lblAppTitle.TabIndex = 0;
            lblAppTitle.Text = "БИБЛИОТЕКА";
            lblAppTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblAppTitle.Click += lblAppTitle_Click;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.White;
            pnlContent.Controls.Add(lblBookCount);
            pnlContent.Controls.Add(dgvBooks);
            pnlContent.Controls.Add(pnlBookActions);
            pnlContent.Controls.Add(pnlBookToolbar);
            pnlContent.Controls.Add(lblPageDescription);
            pnlContent.Controls.Add(lblPageTitle);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(230, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(20);
            pnlContent.Size = new Size(948, 694);
            pnlContent.TabIndex = 1;
            // 
            // btnBooks
            // 
            btnBooks.BackColor = Color.FromArgb(233, 184, 201);
            btnBooks.Cursor = Cursors.Hand;
            btnBooks.FlatAppearance.BorderSize = 0;
            btnBooks.FlatAppearance.MouseDownBackColor = Color.FromArgb(185, 121, 145);
            btnBooks.FlatAppearance.MouseOverBackColor = Color.FromArgb(246, 220, 229);
            btnBooks.FlatStyle = FlatStyle.Flat;
            btnBooks.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnBooks.ForeColor = Color.FromArgb(104, 70, 83);
            btnBooks.Location = new Point(5, 100);
            btnBooks.Name = "btnBooks";
            btnBooks.Padding = new Padding(15, 0, 0, 0);
            btnBooks.Size = new Size(215, 45);
            btnBooks.TabIndex = 1;
            btnBooks.Text = "Книги";
            btnBooks.TextAlign = ContentAlignment.MiddleLeft;
            btnBooks.UseVisualStyleBackColor = false;
            // 
            // btnReaders
            // 
            btnReaders.Cursor = Cursors.Hand;
            btnReaders.FlatAppearance.BorderSize = 0;
            btnReaders.FlatAppearance.MouseDownBackColor = Color.FromArgb(185, 121, 145);
            btnReaders.FlatAppearance.MouseOverBackColor = Color.FromArgb(233, 184, 201);
            btnReaders.FlatStyle = FlatStyle.Flat;
            btnReaders.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnReaders.ForeColor = Color.FromArgb(104, 70, 83);
            btnReaders.Location = new Point(5, 155);
            btnReaders.Name = "btnReaders";
            btnReaders.Padding = new Padding(15, 0, 0, 0);
            btnReaders.Size = new Size(215, 45);
            btnReaders.TabIndex = 2;
            btnReaders.Text = "Читатели";
            btnReaders.TextAlign = ContentAlignment.MiddleLeft;
            btnReaders.UseVisualStyleBackColor = true;
            // 
            // btnLoans
            // 
            btnLoans.Cursor = Cursors.Hand;
            btnLoans.FlatAppearance.BorderSize = 0;
            btnLoans.FlatAppearance.MouseDownBackColor = Color.FromArgb(185, 121, 145);
            btnLoans.FlatAppearance.MouseOverBackColor = Color.FromArgb(233, 184, 201);
            btnLoans.FlatStyle = FlatStyle.Flat;
            btnLoans.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnLoans.ForeColor = Color.FromArgb(104, 70, 83);
            btnLoans.Location = new Point(5, 210);
            btnLoans.Name = "btnLoans";
            btnLoans.Padding = new Padding(15, 0, 0, 0);
            btnLoans.Size = new Size(215, 45);
            btnLoans.TabIndex = 3;
            btnLoans.Text = "Выдача и возврат";
            btnLoans.TextAlign = ContentAlignment.MiddleLeft;
            btnLoans.UseVisualStyleBackColor = true;
            // 
            // btnHistory
            // 
            btnHistory.Cursor = Cursors.Hand;
            btnHistory.FlatAppearance.BorderSize = 0;
            btnHistory.FlatAppearance.MouseDownBackColor = Color.FromArgb(185, 121, 145);
            btnHistory.FlatAppearance.MouseOverBackColor = Color.FromArgb(233, 184, 201);
            btnHistory.FlatStyle = FlatStyle.Flat;
            btnHistory.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnHistory.ForeColor = Color.FromArgb(104, 70, 83);
            btnHistory.Location = new Point(5, 265);
            btnHistory.Name = "btnHistory";
            btnHistory.Padding = new Padding(15, 0, 0, 0);
            btnHistory.Size = new Size(215, 45);
            btnHistory.TabIndex = 4;
            btnHistory.Text = "История операций";
            btnHistory.TextAlign = ContentAlignment.MiddleLeft;
            btnHistory.UseVisualStyleBackColor = true;
            // 
            // btnNotifications
            // 
            btnNotifications.Cursor = Cursors.Hand;
            btnNotifications.FlatAppearance.BorderSize = 0;
            btnNotifications.FlatAppearance.MouseDownBackColor = Color.FromArgb(185, 121, 145);
            btnNotifications.FlatAppearance.MouseOverBackColor = Color.FromArgb(233, 184, 201);
            btnNotifications.FlatStyle = FlatStyle.Flat;
            btnNotifications.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnNotifications.ForeColor = Color.FromArgb(104, 70, 83);
            btnNotifications.Location = new Point(5, 320);
            btnNotifications.Name = "btnNotifications";
            btnNotifications.Padding = new Padding(15, 0, 0, 0);
            btnNotifications.Size = new Size(215, 45);
            btnNotifications.TabIndex = 5;
            btnNotifications.Text = "Уведомления";
            btnNotifications.TextAlign = ContentAlignment.MiddleLeft;
            btnNotifications.UseVisualStyleBackColor = true;
            // 
            // btnExport
            // 
            btnExport.Cursor = Cursors.Hand;
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.FlatAppearance.MouseDownBackColor = Color.FromArgb(185, 121, 145);
            btnExport.FlatAppearance.MouseOverBackColor = Color.FromArgb(233, 184, 201);
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnExport.ForeColor = Color.FromArgb(104, 70, 83);
            btnExport.Location = new Point(5, 375);
            btnExport.Name = "btnExport";
            btnExport.Padding = new Padding(15, 0, 0, 0);
            btnExport.Size = new Size(215, 45);
            btnExport.TabIndex = 6;
            btnExport.Text = "Экспорт";
            btnExport.TextAlign = ContentAlignment.MiddleLeft;
            btnExport.UseVisualStyleBackColor = true;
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
            lblPageTitle.Text = "Каталог книг";
            lblPageTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPageDescription
            // 
            lblPageDescription.BackColor = Color.Transparent;
            lblPageDescription.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblPageDescription.ForeColor = Color.FromArgb(185, 121, 145);
            lblPageDescription.Location = new Point(30, 75);
            lblPageDescription.Name = "lblPageDescription";
            lblPageDescription.Size = new Size(650, 30);
            lblPageDescription.TabIndex = 1;
            lblPageDescription.Text = "Управление книжным фондом библиотеки";
            lblPageDescription.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlBookToolbar
            // 
            pnlBookToolbar.BackColor = Color.FromArgb(255, 245, 247);
            pnlBookToolbar.Controls.Add(btnCardView);
            pnlBookToolbar.Controls.Add(btnTableView);
            pnlBookToolbar.Controls.Add(cmbBookSort);
            pnlBookToolbar.Controls.Add(txtBookSearch);
            pnlBookToolbar.Location = new Point(30, 125);
            pnlBookToolbar.Name = "pnlBookToolbar";
            pnlBookToolbar.Size = new Size(850, 65);
            pnlBookToolbar.TabIndex = 2;
            // 
            // txtBookSearch
            // 
            txtBookSearch.BackColor = Color.White;
            txtBookSearch.BorderStyle = BorderStyle.FixedSingle;
            txtBookSearch.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtBookSearch.ForeColor = Color.FromArgb(104, 70, 83);
            txtBookSearch.Location = new Point(15, 17);
            txtBookSearch.Name = "txtBookSearch";
            txtBookSearch.Size = new Size(300, 34);
            txtBookSearch.TabIndex = 0;
            // 
            // cmbBookSort
            // 
            cmbBookSort.BackColor = Color.White;
            cmbBookSort.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBookSort.FlatStyle = FlatStyle.Flat;
            cmbBookSort.ForeColor = Color.FromArgb(104, 70, 83);
            cmbBookSort.FormattingEnabled = true;
            cmbBookSort.Items.AddRange(new object[] { "Без сортировки", "", "По названию", "", "По автору", "", "По году издания", "", "По количеству экземпляров" });
            cmbBookSort.Location = new Point(330, 17);
            cmbBookSort.Name = "cmbBookSort";
            cmbBookSort.Size = new Size(190, 33);
            cmbBookSort.TabIndex = 1;
            // 
            // btnTableView
            // 
            btnTableView.BackColor = Color.FromArgb(185, 121, 145);
            btnTableView.Cursor = Cursors.Hand;
            btnTableView.FlatAppearance.BorderSize = 0;
            btnTableView.FlatStyle = FlatStyle.Flat;
            btnTableView.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnTableView.ForeColor = Color.White;
            btnTableView.Location = new Point(535, 12);
            btnTableView.Name = "btnTableView";
            btnTableView.Size = new Size(145, 40);
            btnTableView.TabIndex = 2;
            btnTableView.Text = "Таблица";
            btnTableView.UseVisualStyleBackColor = false;
            // 
            // btnCardView
            // 
            btnCardView.BackColor = Color.FromArgb(246, 220, 229);
            btnCardView.Cursor = Cursors.Hand;
            btnCardView.FlatAppearance.BorderSize = 0;
            btnCardView.FlatStyle = FlatStyle.Flat;
            btnCardView.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnCardView.ForeColor = Color.FromArgb(104, 70, 83);
            btnCardView.Location = new Point(686, 11);
            btnCardView.Name = "btnCardView";
            btnCardView.Size = new Size(145, 40);
            btnCardView.TabIndex = 3;
            btnCardView.Text = "Карточки";
            btnCardView.UseVisualStyleBackColor = false;
            // 
            // pnlBookActions
            // 
            pnlBookActions.BackColor = Color.Transparent;
            pnlBookActions.Controls.Add(btnDeleteBook);
            pnlBookActions.Controls.Add(btnAddBook);
            pnlBookActions.Controls.Add(btnEditBook);
            pnlBookActions.Location = new Point(30, 200);
            pnlBookActions.Name = "pnlBookActions";
            pnlBookActions.Size = new Size(850, 55);
            pnlBookActions.TabIndex = 3;
            // 
            // btnAddBook
            // 
            btnAddBook.BackColor = Color.FromArgb(185, 121, 145);
            btnAddBook.Cursor = Cursors.Hand;
            btnAddBook.FlatAppearance.BorderSize = 0;
            btnAddBook.FlatStyle = FlatStyle.Flat;
            btnAddBook.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnAddBook.ForeColor = Color.White;
            btnAddBook.Location = new Point(1, 8);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(280, 40);
            btnAddBook.TabIndex = 0;
            btnAddBook.Text = "+ Добавить книгу";
            btnAddBook.UseVisualStyleBackColor = false;
            // 
            // btnEditBook
            // 
            btnEditBook.BackColor = Color.FromArgb(233, 184, 201);
            btnEditBook.Cursor = Cursors.Hand;
            btnEditBook.FlatAppearance.BorderSize = 0;
            btnEditBook.FlatStyle = FlatStyle.Flat;
            btnEditBook.ForeColor = Color.FromArgb(104, 70, 83);
            btnEditBook.Location = new Point(287, 8);
            btnEditBook.Name = "btnEditBook";
            btnEditBook.Size = new Size(280, 40);
            btnEditBook.TabIndex = 1;
            btnEditBook.Text = "Редактировать";
            btnEditBook.UseVisualStyleBackColor = false;
            // 
            // btnDeleteBook
            // 
            btnDeleteBook.BackColor = Color.FromArgb(246, 220, 229);
            btnDeleteBook.Cursor = Cursors.Hand;
            btnDeleteBook.FlatAppearance.BorderSize = 0;
            btnDeleteBook.FlatStyle = FlatStyle.Flat;
            btnDeleteBook.ForeColor = Color.FromArgb(104, 70, 83);
            btnDeleteBook.Location = new Point(571, 8);
            btnDeleteBook.Name = "btnDeleteBook";
            btnDeleteBook.Size = new Size(280, 40);
            btnDeleteBook.TabIndex = 2;
            btnDeleteBook.Text = "Удалить";
            btnDeleteBook.UseVisualStyleBackColor = false;
            // 
            // dgvBooks
            // 
            dgvBooks.AllowUserToAddRows = false;
            dgvBooks.AllowUserToDeleteRows = false;
            dgvBooks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooks.BackgroundColor = Color.White;
            dgvBooks.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(246, 220, 229);
            dataGridViewCellStyle3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(104, 70, 83);
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvBooks.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(104, 70, 83);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(233, 184, 201);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(104, 70, 83);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvBooks.DefaultCellStyle = dataGridViewCellStyle4;
            dgvBooks.EnableHeadersVisualStyles = false;
            dgvBooks.GridColor = Color.FromArgb(246, 220, 229);
            dgvBooks.Location = new Point(30, 261);
            dgvBooks.MultiSelect = false;
            dgvBooks.Name = "dgvBooks";
            dgvBooks.ReadOnly = true;
            dgvBooks.RowHeadersVisible = false;
            dgvBooks.RowHeadersWidth = 62;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.Size = new Size(850, 400);
            dgvBooks.TabIndex = 4;
            // 
            // lblBookCount
            // 
            lblBookCount.BackColor = Color.Transparent;
            lblBookCount.ForeColor = Color.FromArgb(185, 121, 145);
            lblBookCount.Location = new Point(31, 664);
            lblBookCount.Name = "lblBookCount";
            lblBookCount.Size = new Size(300, 25);
            lblBookCount.TabIndex = 5;
            lblBookCount.Text = "Книжных наименований: 0";
            lblBookCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 245, 247);
            ClientSize = new Size(1178, 694);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            MinimumSize = new Size(1000, 650);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Информационная система библиотеки";
            pnlSidebar.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            pnlBookToolbar.ResumeLayout(false);
            pnlBookToolbar.PerformLayout();
            pnlBookActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Label lblAppTitle;
        private Panel pnlContent;
        private Button btnBooks;
        private Button btnExport;
        private Button btnNotifications;
        private Button btnHistory;
        private Button btnLoans;
        private Button btnReaders;
        private Label lblPageTitle;
        private Label lblPageDescription;
        private Panel pnlBookToolbar;
        private TextBox txtBookSearch;
        private ComboBox cmbBookSort;
        private Button btnTableView;
        private Button btnCardView;
        private Panel pnlBookActions;
        private Button btnAddBook;
        private Button btnDeleteBook;
        private Button btnEditBook;
        private DataGridView dgvBooks;
        private Label lblBookCount;
    }
}
