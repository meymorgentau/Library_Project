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
            pnlSidebar = new Panel();
            btnExport = new Button();
            btnNotifications = new Button();
            btnHistory = new Button();
            btnLoans = new Button();
            btnReaders = new Button();
            btnBooks = new Button();
            lblAppTitle = new Label();
            pnlContent = new Panel();
            pnlSidebar.SuspendLayout();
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
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(230, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(948, 694);
            pnlContent.TabIndex = 1;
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
    }
}
