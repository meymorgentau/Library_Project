namespace LibraryProject.Views.Dialogs
{
    partial class ExtendLoanDialog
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
            lblCurrentDueDate = new Label();
            lblExtensionDays = new Label();
            numExtensionDays = new NumericUpDown();
            pnlDialogActions = new Panel();
            btnConfirmExtension = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numExtensionDays).BeginInit();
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
            lblDialogTitle.Text = "\tПродление срока выдачи";
            // 
            // lblBookInfo
            // 
            lblBookInfo.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblBookInfo.ForeColor = Color.FromArgb(104, 70, 83);
            lblBookInfo.Location = new Point(30, 100);
            lblBookInfo.Name = "lblBookInfo";
            lblBookInfo.Size = new Size(520, 30);
            lblBookInfo.TabIndex = 1;
            lblBookInfo.Text = "Книга: Название книги";
            // 
            // lblReaderInfo
            // 
            lblReaderInfo.ForeColor = Color.FromArgb(104, 70, 83);
            lblReaderInfo.Location = new Point(30, 150);
            lblReaderInfo.Name = "lblReaderInfo";
            lblReaderInfo.Size = new Size(520, 30);
            lblReaderInfo.TabIndex = 2;
            lblReaderInfo.Text = "\tЧитатель: ФИО читателя";
            // 
            // lblCurrentDueDate
            // 
            lblCurrentDueDate.ForeColor = Color.FromArgb(104, 70, 83);
            lblCurrentDueDate.Location = new Point(30, 205);
            lblCurrentDueDate.Name = "lblCurrentDueDate";
            lblCurrentDueDate.Size = new Size(520, 25);
            lblCurrentDueDate.TabIndex = 3;
            lblCurrentDueDate.Text = "Текущая дата возврата: 23.12.2026";
            // 
            // lblExtensionDays
            // 
            lblExtensionDays.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblExtensionDays.ForeColor = Color.FromArgb(104, 70, 83);
            lblExtensionDays.Location = new Point(30, 260);
            lblExtensionDays.Name = "lblExtensionDays";
            lblExtensionDays.Size = new Size(520, 25);
            lblExtensionDays.TabIndex = 4;
            lblExtensionDays.Text = "Продлить на (дней):";
            // 
            // numExtensionDays
            // 
            numExtensionDays.BackColor = Color.White;
            numExtensionDays.ForeColor = Color.FromArgb(104, 70, 83);
            numExtensionDays.Location = new Point(232, 260);
            numExtensionDays.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            numExtensionDays.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numExtensionDays.Name = "numExtensionDays";
            numExtensionDays.Size = new Size(318, 34);
            numExtensionDays.TabIndex = 5;
            numExtensionDays.Value = new decimal(new int[] { 14, 0, 0, 0 });
            // 
            // pnlDialogActions
            // 
            pnlDialogActions.Controls.Add(btnCancel);
            pnlDialogActions.Controls.Add(btnConfirmExtension);
            pnlDialogActions.Location = new Point(30, 300);
            pnlDialogActions.Name = "pnlDialogActions";
            pnlDialogActions.Size = new Size(520, 48);
            pnlDialogActions.TabIndex = 6;
            // 
            // btnConfirmExtension
            // 
            btnConfirmExtension.BackColor = Color.FromArgb(185, 121, 145);
            btnConfirmExtension.Cursor = Cursors.Hand;
            btnConfirmExtension.FlatAppearance.BorderSize = 3;
            btnConfirmExtension.FlatStyle = FlatStyle.Flat;
            btnConfirmExtension.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnConfirmExtension.ForeColor = Color.White;
            btnConfirmExtension.Location = new Point(0, 0);
            btnConfirmExtension.Name = "btnConfirmExtension";
            btnConfirmExtension.Size = new Size(245, 45);
            btnConfirmExtension.TabIndex = 0;
            btnConfirmExtension.Text = "Продлить выдачу";
            btnConfirmExtension.UseVisualStyleBackColor = false;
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
            // ExtendLoanDialog
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 245, 247);
            ClientSize = new Size(562, 358);
            Controls.Add(pnlDialogActions);
            Controls.Add(numExtensionDays);
            Controls.Add(lblExtensionDays);
            Controls.Add(lblCurrentDueDate);
            Controls.Add(lblReaderInfo);
            Controls.Add(lblBookInfo);
            Controls.Add(lblDialogTitle);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ForeColor = SystemColors.ControlText;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MaximumSize = new Size(584, 414);
            MinimizeBox = false;
            MinimumSize = new Size(584, 414);
            Name = "ExtendLoanDialog";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Продление срока выдачи";
            ((System.ComponentModel.ISupportInitialize)numExtensionDays).EndInit();
            pnlDialogActions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblDialogTitle;
        private Label lblBookInfo;
        private Label lblReaderInfo;
        private Label lblCurrentDueDate;
        private Label lblExtensionDays;
        private NumericUpDown numExtensionDays;
        private Panel pnlDialogActions;
        private Button btnCancel;
        private Button btnConfirmExtension;
    }
}