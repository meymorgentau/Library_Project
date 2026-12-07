namespace LibraryProject.Views.Books
{
    partial class BooksView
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
            dgvBooks = new DataGridView();
            flpBookCards = new FlowLayoutPanel();
            lblBookCount = new Label();
            pnlBookToolbar = new Panel();
            btnCardView = new Button();
            btnTableView = new Button();
            cmbBookSort = new ComboBox();
            txtBookSearch = new TextBox();
            pnlBookActions = new Panel();
            btnDeleteBook = new Button();
            btnAddBook = new Button();
            btnEditBook = new Button();
            lblPageDescription = new Label();
            lblPageTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            pnlBookToolbar.SuspendLayout();
            pnlBookActions.SuspendLayout();
            SuspendLayout();
            // 
            // dgvBooks
            // 
            dgvBooks.AllowUserToAddRows = false;
            dgvBooks.AllowUserToDeleteRows = false;
            dgvBooks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooks.BackgroundColor = Color.White;
            dgvBooks.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(246, 220, 229);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(104, 70, 83);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvBooks.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(104, 70, 83);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(233, 184, 201);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(104, 70, 83);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvBooks.DefaultCellStyle = dataGridViewCellStyle2;
            dgvBooks.EnableHeadersVisualStyles = false;
            dgvBooks.GridColor = Color.FromArgb(246, 220, 229);
            dgvBooks.Location = new Point(30, 249);
            dgvBooks.MultiSelect = false;
            dgvBooks.Name = "dgvBooks";
            dgvBooks.ReadOnly = true;
            dgvBooks.RowHeadersVisible = false;
            dgvBooks.RowHeadersWidth = 62;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBooks.Size = new Size(850, 400);
            dgvBooks.TabIndex = 5;
            // 
            // flpBookCards
            // 
            flpBookCards.AutoScroll = true;
            flpBookCards.Location = new Point(30, 249);
            flpBookCards.Name = "flpBookCards";
            flpBookCards.Padding = new Padding(10);
            flpBookCards.Size = new Size(850, 400);
            flpBookCards.TabIndex = 7;
            flpBookCards.Visible = false;
            // 
            // lblBookCount
            // 
            lblBookCount.BackColor = Color.Transparent;
            lblBookCount.ForeColor = Color.FromArgb(185, 121, 145);
            lblBookCount.Location = new Point(30, 652);
            lblBookCount.Name = "lblBookCount";
            lblBookCount.Size = new Size(300, 25);
            lblBookCount.TabIndex = 8;
            lblBookCount.Text = "Книжных наименований: 0";
            lblBookCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlBookToolbar
            // 
            pnlBookToolbar.BackColor = Color.FromArgb(255, 245, 247);
            pnlBookToolbar.Controls.Add(btnCardView);
            pnlBookToolbar.Controls.Add(btnTableView);
            pnlBookToolbar.Controls.Add(cmbBookSort);
            pnlBookToolbar.Controls.Add(txtBookSearch);
            pnlBookToolbar.Location = new Point(30, 108);
            pnlBookToolbar.Name = "pnlBookToolbar";
            pnlBookToolbar.Size = new Size(850, 65);
            pnlBookToolbar.TabIndex = 9;
            // 
            // btnCardView
            // 
            btnCardView.BackColor = Color.FromArgb(246, 220, 229);
            btnCardView.Cursor = Cursors.Hand;
            btnCardView.FlatAppearance.BorderSize = 0;
            btnCardView.FlatStyle = FlatStyle.Flat;
            btnCardView.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnCardView.ForeColor = Color.FromArgb(104, 70, 83);
            btnCardView.Location = new Point(706, 11);
            btnCardView.Name = "btnCardView";
            btnCardView.Size = new Size(145, 40);
            btnCardView.TabIndex = 3;
            btnCardView.Text = "Карточки";
            btnCardView.UseVisualStyleBackColor = false;
            // 
            // btnTableView
            // 
            btnTableView.BackColor = Color.FromArgb(185, 121, 145);
            btnTableView.Cursor = Cursors.Hand;
            btnTableView.FlatAppearance.BorderSize = 0;
            btnTableView.FlatStyle = FlatStyle.Flat;
            btnTableView.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnTableView.ForeColor = Color.White;
            btnTableView.Location = new Point(555, 11);
            btnTableView.Name = "btnTableView";
            btnTableView.Size = new Size(145, 40);
            btnTableView.TabIndex = 2;
            btnTableView.Text = "Таблица";
            btnTableView.UseVisualStyleBackColor = false;
            // 
            // cmbBookSort
            // 
            cmbBookSort.BackColor = Color.White;
            cmbBookSort.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBookSort.FlatStyle = FlatStyle.Flat;
            cmbBookSort.ForeColor = Color.FromArgb(104, 70, 83);
            cmbBookSort.FormattingEnabled = true;
            cmbBookSort.Items.AddRange(new object[] { "Без сортировки", "", "По названию", "", "По автору", "", "По году издания", "", "По количеству экземпляров" });
            cmbBookSort.Location = new Point(287, 13);
            cmbBookSort.Name = "cmbBookSort";
            cmbBookSort.Size = new Size(262, 36);
            cmbBookSort.TabIndex = 1;
            // 
            // txtBookSearch
            // 
            txtBookSearch.BackColor = Color.White;
            txtBookSearch.BorderStyle = BorderStyle.FixedSingle;
            txtBookSearch.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtBookSearch.ForeColor = Color.FromArgb(104, 70, 83);
            txtBookSearch.Location = new Point(0, 11);
            txtBookSearch.Name = "txtBookSearch";
            txtBookSearch.Size = new Size(281, 34);
            txtBookSearch.TabIndex = 0;
            // 
            // pnlBookActions
            // 
            pnlBookActions.BackColor = Color.Transparent;
            pnlBookActions.Controls.Add(btnDeleteBook);
            pnlBookActions.Controls.Add(btnAddBook);
            pnlBookActions.Controls.Add(btnEditBook);
            pnlBookActions.Location = new Point(30, 179);
            pnlBookActions.Name = "pnlBookActions";
            pnlBookActions.Size = new Size(850, 55);
            pnlBookActions.TabIndex = 10;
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
            // lblPageDescription
            // 
            lblPageDescription.BackColor = Color.Transparent;
            lblPageDescription.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblPageDescription.ForeColor = Color.FromArgb(185, 121, 145);
            lblPageDescription.Location = new Point(30, 75);
            lblPageDescription.Name = "lblPageDescription";
            lblPageDescription.Size = new Size(650, 30);
            lblPageDescription.TabIndex = 11;
            lblPageDescription.Text = "Управление книжным фондом библиотеки";
            lblPageDescription.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPageTitle
            // 
            lblPageTitle.BackColor = Color.Transparent;
            lblPageTitle.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblPageTitle.ForeColor = Color.FromArgb(104, 70, 83);
            lblPageTitle.Location = new Point(30, 25);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(600, 45);
            lblPageTitle.TabIndex = 12;
            lblPageTitle.Text = "Каталог книг";
            lblPageTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // BooksView
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 245, 247);
            Controls.Add(lblPageTitle);
            Controls.Add(lblPageDescription);
            Controls.Add(pnlBookActions);
            Controls.Add(pnlBookToolbar);
            Controls.Add(lblBookCount);
            Controls.Add(flpBookCards);
            Controls.Add(dgvBooks);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Name = "BooksView";
            Size = new Size(900, 700);
            Load += BooksView_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            pnlBookToolbar.ResumeLayout(false);
            pnlBookToolbar.PerformLayout();
            pnlBookActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvBooks;
        private FlowLayoutPanel flpBookCards;
        private Label lblBookCount;
        private Panel pnlBookToolbar;
        private Button btnCardView;
        private Button btnTableView;
        private ComboBox cmbBookSort;
        private TextBox txtBookSearch;
        private Panel pnlBookActions;
        private Button btnDeleteBook;
        private Button btnAddBook;
        private Button btnEditBook;
        private Label lblPageDescription;
        private Label lblPageTitle;
    }
}
