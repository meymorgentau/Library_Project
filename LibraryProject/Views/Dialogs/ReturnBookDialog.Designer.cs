namespace LibraryProject.Views.Dialogs
{
    partial class ReturnBookDialog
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
            lblBookInfo = new Label();
            lblReaderInfo = new Label();
            lblIssueDate = new Label();
            lblDueDate = new Label();
            pnlDialogActions = new Panel();
            btnConfirmReturn = new Button();
            btnCancel = new Button();
            pnlDialogActions.SuspendLayout();
            SuspendLayout();
            // 
            // lblDialogTitle
            // 
            lblDialogTitle.BackColor = Color.Transparent;
            lblDialogTitle.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblDialogTitle.ForeColor = Color.FromArgb(104, 70, 83);
            lblDialogTitle.Location = new Point(30, 9);
            lblDialogTitle.Name = "lblDialogTitle";
            lblDialogTitle.Size = new Size(520, 45);
            lblDialogTitle.TabIndex = 0;
            lblDialogTitle.Text = "Возврат книги";
            // 
            // lblBookInfo
            // 
            lblBookInfo.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblBookInfo.ForeColor = Color.FromArgb(104, 70, 83);
            lblBookInfo.Location = new Point(30, 77);
            lblBookInfo.Name = "lblBookInfo";
            lblBookInfo.Size = new Size(520, 30);
            lblBookInfo.TabIndex = 1;
            lblBookInfo.Text = "Книга: Название книги";
            // 
            // lblReaderInfo
            // 
            lblReaderInfo.ForeColor = Color.FromArgb(104, 70, 83);
            lblReaderInfo.Location = new Point(30, 127);
            lblReaderInfo.Name = "lblReaderInfo";
            lblReaderInfo.Size = new Size(520, 30);
            lblReaderInfo.TabIndex = 2;
            lblReaderInfo.Text = "Читатель: ФИО читателя";
            // 
            // lblIssueDate
            // 
            lblIssueDate.ForeColor = Color.FromArgb(104, 70, 83);
            lblIssueDate.Location = new Point(30, 182);
            lblIssueDate.Name = "lblIssueDate";
            lblIssueDate.Size = new Size(520, 25);
            lblIssueDate.TabIndex = 3;
            lblIssueDate.Text = "Дата выдачи: 09.12.2026";
            // 
            // lblDueDate
            // 
            lblDueDate.ForeColor = Color.FromArgb(104, 70, 83);
            lblDueDate.Location = new Point(30, 227);
            lblDueDate.Name = "lblDueDate";
            lblDueDate.Size = new Size(520, 25);
            lblDueDate.TabIndex = 4;
            lblDueDate.Text = "Вернуть до: 23.12.2026";
            // 
            // pnlDialogActions
            // 
            pnlDialogActions.Controls.Add(btnCancel);
            pnlDialogActions.Controls.Add(btnConfirmReturn);
            pnlDialogActions.Location = new Point(30, 264);
            pnlDialogActions.Name = "pnlDialogActions";
            pnlDialogActions.Size = new Size(520, 65);
            pnlDialogActions.TabIndex = 5;
            // 
            // btnConfirmReturn
            // 
            btnConfirmReturn.BackColor = Color.FromArgb(185, 121, 145);
            btnConfirmReturn.Cursor = Cursors.Hand;
            btnConfirmReturn.FlatAppearance.BorderSize = 3;
            btnConfirmReturn.FlatStyle = FlatStyle.Flat;
            btnConfirmReturn.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnConfirmReturn.ForeColor = Color.White;
            btnConfirmReturn.Location = new Point(0, 0);
            btnConfirmReturn.Name = "btnConfirmReturn";
            btnConfirmReturn.Size = new Size(245, 45);
            btnConfirmReturn.TabIndex = 0;
            btnConfirmReturn.Text = "Подтвердить возврат";
            btnConfirmReturn.UseVisualStyleBackColor = false;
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
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // ReturnBookDialog
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 245, 247);
            ClientSize = new Size(568, 327);
            Controls.Add(pnlDialogActions);
            Controls.Add(lblDueDate);
            Controls.Add(lblIssueDate);
            Controls.Add(lblReaderInfo);
            Controls.Add(lblBookInfo);
            Controls.Add(lblDialogTitle);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MaximumSize = new Size(590, 383);
            MinimizeBox = false;
            MinimumSize = new Size(590, 383);
            Name = "ReturnBookDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Возврат книги";
            pnlDialogActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblDialogTitle;
        private Label lblBookInfo;
        private Label lblReaderInfo;
        private Label lblIssueDate;
        private Label lblDueDate;
        private Panel pnlDialogActions;
        private Button btnCancel;
        private Button btnConfirmReturn;
    }
}