namespace LibraryProject.Views.Books
{
    partial class BookCardView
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
            lblBookTitle = new Label();
            lblBookAuthor = new Label();
            lblBookGenre = new Label();
            lblBookYear = new Label();
            lblTotalCopies = new Label();
            lblAvailableCopies = new Label();
            SuspendLayout();
            // 
            // lblBookTitle
            // 
            lblBookTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblBookTitle.ForeColor = Color.FromArgb(104, 70, 83);
            lblBookTitle.Location = new Point(12, 12);
            lblBookTitle.Name = "lblBookTitle";
            lblBookTitle.Size = new Size(220, 45);
            lblBookTitle.TabIndex = 0;
            lblBookTitle.Text = "Название книги";
            lblBookTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBookAuthor
            // 
            lblBookAuthor.BackColor = Color.Transparent;
            lblBookAuthor.ForeColor = Color.FromArgb(185, 121, 145);
            lblBookAuthor.Location = new Point(12, 65);
            lblBookAuthor.Name = "lblBookAuthor";
            lblBookAuthor.Size = new Size(220, 25);
            lblBookAuthor.TabIndex = 1;
            lblBookAuthor.Text = "Автор: Имя автора";
            lblBookAuthor.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblBookGenre
            // 
            lblBookGenre.ForeColor = Color.FromArgb(104, 70, 83);
            lblBookGenre.Location = new Point(12, 100);
            lblBookGenre.Name = "lblBookGenre";
            lblBookGenre.Size = new Size(220, 22);
            lblBookGenre.TabIndex = 2;
            lblBookGenre.Text = "Жанр: Фэнтези";
            lblBookGenre.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblBookYear
            // 
            lblBookYear.ForeColor = Color.FromArgb(104, 70, 83);
            lblBookYear.Location = new Point(12, 127);
            lblBookYear.Name = "lblBookYear";
            lblBookYear.Size = new Size(220, 22);
            lblBookYear.TabIndex = 3;
            lblBookYear.Text = "Год издания: 2020";
            lblBookYear.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTotalCopies
            // 
            lblTotalCopies.ForeColor = Color.FromArgb(104, 70, 83);
            lblTotalCopies.Location = new Point(12, 160);
            lblTotalCopies.Name = "lblTotalCopies";
            lblTotalCopies.Size = new Size(220, 22);
            lblTotalCopies.TabIndex = 4;
            lblTotalCopies.Text = "\tВсего экземпляров: 5";
            // 
            // lblAvailableCopies
            // 
            lblAvailableCopies.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblAvailableCopies.ForeColor = Color.FromArgb(185, 121, 145);
            lblAvailableCopies.Location = new Point(12, 187);
            lblAvailableCopies.Name = "lblAvailableCopies";
            lblAvailableCopies.Size = new Size(220, 25);
            lblAvailableCopies.TabIndex = 5;
            lblAvailableCopies.Text = "Доступно: 3";
            // 
            // BookCardView
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(lblAvailableCopies);
            Controls.Add(lblTotalCopies);
            Controls.Add(lblBookYear);
            Controls.Add(lblBookGenre);
            Controls.Add(lblBookAuthor);
            Controls.Add(lblBookTitle);
            Name = "BookCardView";
            Size = new Size(248, 228);
            ResumeLayout(false);
        }

        #endregion

        private Label lblBookTitle;
        private Label lblBookAuthor;
        private Label lblBookGenre;
        private Label lblBookYear;
        private Label lblTotalCopies;
        private Label lblAvailableCopies;
    }
}
