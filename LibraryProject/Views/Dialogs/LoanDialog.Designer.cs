namespace LibraryProject.Views.Dialogs
{
    partial class LoanDialog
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
            lblBook = new Label();
            cmbBook = new ComboBox();
            lblReader = new Label();
            cmbReader = new ComboBox();
            lblLoanDays = new Label();
            numLoanDays = new NumericUpDown();
            pnlDialogActions = new Panel();
            btnCancel = new Button();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)numLoanDays).BeginInit();
            pnlDialogActions.SuspendLayout();
            SuspendLayout();
            // 
            // lblDialogTitle
            // 
            lblDialogTitle.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblDialogTitle.ForeColor = Color.FromArgb(104, 70, 83);
            lblDialogTitle.Location = new Point(30, 20);
            lblDialogTitle.Name = "lblDialogTitle";
            lblDialogTitle.Size = new Size(520, 45);
            lblDialogTitle.TabIndex = 0;
            lblDialogTitle.Text = "Оформление выдачи книги";
            // 
            // lblBook
            // 
            lblBook.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblBook.ForeColor = Color.FromArgb(104, 70, 83);
            lblBook.Location = new Point(30, 73);
            lblBook.Name = "lblBook";
            lblBook.Size = new Size(520, 25);
            lblBook.TabIndex = 1;
            lblBook.Text = "Выберите книгу";
            // 
            // cmbBook
            // 
            cmbBook.BackColor = Color.White;
            cmbBook.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBook.ForeColor = Color.FromArgb(104, 70, 83);
            cmbBook.FormattingEnabled = true;
            cmbBook.Location = new Point(30, 103);
            cmbBook.Name = "cmbBook";
            cmbBook.Size = new Size(520, 36);
            cmbBook.TabIndex = 2;
            // 
            // lblReader
            // 
            lblReader.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblReader.ForeColor = Color.FromArgb(104, 70, 83);
            lblReader.Location = new Point(30, 158);
            lblReader.Name = "lblReader";
            lblReader.Size = new Size(520, 25);
            lblReader.TabIndex = 3;
            lblReader.Text = "Выберите читателя";
            // 
            // cmbReader
            // 
            cmbReader.BackColor = Color.White;
            cmbReader.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReader.ForeColor = Color.FromArgb(104, 70, 83);
            cmbReader.FormattingEnabled = true;
            cmbReader.Location = new Point(30, 188);
            cmbReader.Name = "cmbReader";
            cmbReader.Size = new Size(520, 36);
            cmbReader.TabIndex = 4;
            // 
            // lblLoanDays
            // 
            lblLoanDays.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblLoanDays.ForeColor = Color.FromArgb(104, 70, 83);
            lblLoanDays.Location = new Point(30, 245);
            lblLoanDays.Name = "lblLoanDays";
            lblLoanDays.Size = new Size(520, 25);
            lblLoanDays.TabIndex = 5;
            lblLoanDays.Text = "\tСрок выдачи (в днях)";
            // 
            // numLoanDays
            // 
            numLoanDays.BackColor = Color.White;
            numLoanDays.ForeColor = Color.FromArgb(104, 70, 83);
            numLoanDays.Location = new Point(257, 243);
            numLoanDays.Maximum = new decimal(new int[] { 90, 0, 0, 0 });
            numLoanDays.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numLoanDays.Name = "numLoanDays";
            numLoanDays.Size = new Size(293, 34);
            numLoanDays.TabIndex = 6;
            numLoanDays.Value = new decimal(new int[] { 14, 0, 0, 0 });
            // 
            // pnlDialogActions
            // 
            pnlDialogActions.Controls.Add(btnSave);
            pnlDialogActions.Controls.Add(btnCancel);
            pnlDialogActions.Location = new Point(30, 292);
            pnlDialogActions.Name = "pnlDialogActions";
            pnlDialogActions.Size = new Size(520, 50);
            pnlDialogActions.TabIndex = 7;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(233, 184, 201);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatAppearance.BorderSize = 3;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(104, 70, 83);
            btnCancel.Location = new Point(275, 0);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(245, 45);
            btnCancel.TabIndex = 0;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(185, 121, 145);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 3;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(0, 0);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(245, 45);
            btnSave.TabIndex = 1;
            btnSave.Text = "\tОформить выдачу";
            btnSave.UseVisualStyleBackColor = false;
            // 
            // LoanDialog
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 245, 247);
            ClientSize = new Size(578, 344);
            Controls.Add(pnlDialogActions);
            Controls.Add(numLoanDays);
            Controls.Add(lblLoanDays);
            Controls.Add(cmbReader);
            Controls.Add(lblReader);
            Controls.Add(cmbBook);
            Controls.Add(lblBook);
            Controls.Add(lblDialogTitle);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ForeColor = SystemColors.ControlText;
            MaximizeBox = false;
            MaximumSize = new Size(600, 400);
            MinimizeBox = false;
            MinimumSize = new Size(600, 400);
            Name = "LoanDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Оформление выдачи книги";
            ((System.ComponentModel.ISupportInitialize)numLoanDays).EndInit();
            pnlDialogActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblDialogTitle;
        private Label lblBook;
        private ComboBox cmbBook;
        private Label lblReader;
        private ComboBox cmbReader;
        private Label lblLoanDays;
        private NumericUpDown numLoanDays;
        private Panel pnlDialogActions;
        private Button btnSave;
        private Button btnCancel;
    }
}