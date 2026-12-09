namespace LibraryProject.Views.Dialogs
{
    partial class BookDialog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblDialogTitle = new Label();
            lblTitle = new Label();
            txtTitle = new TextBox();
            lblAuthor = new Label();
            txtAuthor = new TextBox();
            lblGenre = new Label();
            txtGenre = new TextBox();
            lblYear = new Label();
            txtYear = new TextBox();
            lblTotalCopies = new Label();
            txtTotalCopies = new TextBox();
            pnlDialogActions = new Panel();
            btnSave = new Button();
            btnCancel = new Button();
            pnlDialogActions.SuspendLayout();
            SuspendLayout();
            // 
            // lblDialogTitle
            // 
            lblDialogTitle.BackColor = Color.Transparent;
            lblDialogTitle.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblDialogTitle.ForeColor = Color.FromArgb(104, 70, 83);
            lblDialogTitle.Location = new Point(30, 20);
            lblDialogTitle.Name = "lblDialogTitle";
            lblDialogTitle.Size = new Size(520, 45);
            lblDialogTitle.TabIndex = 0;
            lblDialogTitle.Text = "\tДобавление книги";
            lblDialogTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.ForeColor = Color.FromArgb(104, 70, 83);
            lblTitle.Location = new Point(39, 69);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(250, 25);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Название книги";
            // 
            // txtTitle
            // 
            txtTitle.BackColor = Color.White;
            txtTitle.BorderStyle = BorderStyle.FixedSingle;
            txtTitle.Font = new Font("Segoe UI", 10F);
            txtTitle.ForeColor = Color.FromArgb(104, 70, 83);
            txtTitle.Location = new Point(39, 99);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(520, 34);
            txtTitle.TabIndex = 2;
            // 
            // lblAuthor
            // 
            lblAuthor.BackColor = Color.Transparent;
            lblAuthor.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblAuthor.ForeColor = Color.FromArgb(104, 70, 83);
            lblAuthor.Location = new Point(39, 144);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(250, 25);
            lblAuthor.TabIndex = 3;
            lblAuthor.Text = "Автор";
            // 
            // txtAuthor
            // 
            txtAuthor.BackColor = Color.White;
            txtAuthor.BorderStyle = BorderStyle.FixedSingle;
            txtAuthor.Font = new Font("Segoe UI", 10F);
            txtAuthor.ForeColor = Color.FromArgb(104, 70, 83);
            txtAuthor.Location = new Point(39, 174);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(520, 34);
            txtAuthor.TabIndex = 4;
            // 
            // lblGenre
            // 
            lblGenre.BackColor = Color.Transparent;
            lblGenre.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblGenre.ForeColor = Color.FromArgb(104, 70, 83);
            lblGenre.Location = new Point(39, 219);
            lblGenre.Name = "lblGenre";
            lblGenre.Size = new Size(250, 25);
            lblGenre.TabIndex = 5;
            lblGenre.Text = "Жанр";
            // 
            // txtGenre
            // 
            txtGenre.BackColor = Color.White;
            txtGenre.BorderStyle = BorderStyle.FixedSingle;
            txtGenre.Font = new Font("Segoe UI", 10F);
            txtGenre.ForeColor = Color.FromArgb(104, 70, 83);
            txtGenre.Location = new Point(39, 249);
            txtGenre.Name = "txtGenre";
            txtGenre.Size = new Size(520, 34);
            txtGenre.TabIndex = 6;
            // 
            // lblYear
            // 
            lblYear.BackColor = Color.Transparent;
            lblYear.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblYear.ForeColor = Color.FromArgb(104, 70, 83);
            lblYear.Location = new Point(39, 294);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(250, 25);
            lblYear.TabIndex = 7;
            lblYear.Text = "Год издания";
            // 
            // txtYear
            // 
            txtYear.BackColor = Color.White;
            txtYear.BorderStyle = BorderStyle.FixedSingle;
            txtYear.Font = new Font("Segoe UI", 10F);
            txtYear.ForeColor = Color.FromArgb(104, 70, 83);
            txtYear.Location = new Point(39, 324);
            txtYear.MaxLength = 4;
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(520, 34);
            txtYear.TabIndex = 8;
            // 
            // lblTotalCopies
            // 
            lblTotalCopies.BackColor = Color.Transparent;
            lblTotalCopies.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblTotalCopies.ForeColor = Color.FromArgb(104, 70, 83);
            lblTotalCopies.Location = new Point(39, 369);
            lblTotalCopies.Name = "lblTotalCopies";
            lblTotalCopies.Size = new Size(350, 25);
            lblTotalCopies.TabIndex = 9;
            lblTotalCopies.Text = "Общее количество экземпляров";
            // 
            // txtTotalCopies
            // 
            txtTotalCopies.BackColor = Color.White;
            txtTotalCopies.BorderStyle = BorderStyle.FixedSingle;
            txtTotalCopies.Font = new Font("Segoe UI", 10F);
            txtTotalCopies.ForeColor = Color.FromArgb(104, 70, 83);
            txtTotalCopies.Location = new Point(39, 399);
            txtTotalCopies.MaxLength = 5;
            txtTotalCopies.Name = "txtTotalCopies";
            txtTotalCopies.Size = new Size(520, 34);
            txtTotalCopies.TabIndex = 10;
            // 
            // pnlDialogActions
            // 
            pnlDialogActions.BackColor = Color.Transparent;
            pnlDialogActions.Controls.Add(btnCancel);
            pnlDialogActions.Controls.Add(btnSave);
            pnlDialogActions.Location = new Point(39, 439);
            pnlDialogActions.Name = "pnlDialogActions";
            pnlDialogActions.Size = new Size(520, 65);
            pnlDialogActions.TabIndex = 11;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(185, 121, 145);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 3;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(0, 5);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(245, 45);
            btnSave.TabIndex = 0;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(246, 220, 229);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatAppearance.BorderSize = 3;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(104, 70, 83);
            btnCancel.Location = new Point(260, 5);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(245, 45);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // BookDialog
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 245, 247);
            ClientSize = new Size(578, 544);
            Controls.Add(pnlDialogActions);
            Controls.Add(txtTotalCopies);
            Controls.Add(lblTotalCopies);
            Controls.Add(txtYear);
            Controls.Add(lblYear);
            Controls.Add(txtGenre);
            Controls.Add(lblGenre);
            Controls.Add(txtAuthor);
            Controls.Add(lblAuthor);
            Controls.Add(txtTitle);
            Controls.Add(lblTitle);
            Controls.Add(lblDialogTitle);
            ForeColor = SystemColors.ActiveCaptionText;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MaximumSize = new Size(600, 600);
            MinimizeBox = false;
            MinimumSize = new Size(600, 600);
            Name = "BookDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Информация о книге";
            pnlDialogActions.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDialogTitle;
        private Label lblTitle;
        private TextBox txtTitle;
        private Label lblAuthor;
        private TextBox txtAuthor;
        private Label lblGenre;
        private TextBox txtGenre;
        private Label lblYear;
        private TextBox txtYear;
        private Label lblTotalCopies;
        private TextBox txtTotalCopies;
        private Panel pnlDialogActions;
        private Button btnCancel;
        private Button btnSave;
    }
}