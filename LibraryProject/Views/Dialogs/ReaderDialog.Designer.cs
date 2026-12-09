namespace LibraryProject.Views.Dialogs
{
    partial class ReaderDialog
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
            lblFullName = new Label();
            txtFullName = new TextBox();
            txtTicketNumber = new TextBox();
            lblTicketNumber = new Label();
            txtPhone = new TextBox();
            lblPhone = new Label();
            txtEmail = new TextBox();
            lblEmail = new Label();
            pnlDialogActions = new Panel();
            btnSave = new Button();
            btnCancel = new Button();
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
            lblDialogTitle.Text = "\tДобавление читателя";
            lblDialogTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblFullName
            // 
            lblFullName.BackColor = Color.Transparent;
            lblFullName.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblFullName.ForeColor = Color.FromArgb(104, 70, 83);
            lblFullName.Location = new Point(30, 72);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(250, 25);
            lblFullName.TabIndex = 1;
            lblFullName.Text = "ФИО читателя";
            // 
            // txtFullName
            // 
            txtFullName.BackColor = Color.White;
            txtFullName.BorderStyle = BorderStyle.FixedSingle;
            txtFullName.ForeColor = Color.FromArgb(104, 70, 83);
            txtFullName.Location = new Point(30, 102);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(520, 34);
            txtFullName.TabIndex = 2;
            // 
            // txtTicketNumber
            // 
            txtTicketNumber.BackColor = Color.White;
            txtTicketNumber.BorderStyle = BorderStyle.FixedSingle;
            txtTicketNumber.ForeColor = Color.FromArgb(104, 70, 83);
            txtTicketNumber.Location = new Point(30, 177);
            txtTicketNumber.Name = "txtTicketNumber";
            txtTicketNumber.Size = new Size(520, 34);
            txtTicketNumber.TabIndex = 4;
            // 
            // lblTicketNumber
            // 
            lblTicketNumber.BackColor = Color.Transparent;
            lblTicketNumber.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblTicketNumber.ForeColor = Color.FromArgb(104, 70, 83);
            lblTicketNumber.Location = new Point(30, 147);
            lblTicketNumber.Name = "lblTicketNumber";
            lblTicketNumber.Size = new Size(350, 25);
            lblTicketNumber.TabIndex = 3;
            lblTicketNumber.Text = "Номер читательского билета";
            // 
            // txtPhone
            // 
            txtPhone.BackColor = Color.White;
            txtPhone.BorderStyle = BorderStyle.FixedSingle;
            txtPhone.ForeColor = Color.FromArgb(104, 70, 83);
            txtPhone.Location = new Point(30, 252);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(520, 34);
            txtPhone.TabIndex = 6;
            // 
            // lblPhone
            // 
            lblPhone.BackColor = Color.Transparent;
            lblPhone.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblPhone.ForeColor = Color.FromArgb(104, 70, 83);
            lblPhone.Location = new Point(30, 222);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(250, 25);
            lblPhone.TabIndex = 5;
            lblPhone.Text = "Номер телефона";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.White;
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.ForeColor = Color.FromArgb(104, 70, 83);
            txtEmail.Location = new Point(30, 327);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(520, 34);
            txtEmail.TabIndex = 8;
            // 
            // lblEmail
            // 
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            lblEmail.ForeColor = Color.FromArgb(104, 70, 83);
            lblEmail.Location = new Point(30, 297);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(250, 25);
            lblEmail.TabIndex = 7;
            lblEmail.Text = "Электронная почта";
            // 
            // pnlDialogActions
            // 
            pnlDialogActions.BackColor = Color.Transparent;
            pnlDialogActions.Controls.Add(btnCancel);
            pnlDialogActions.Controls.Add(btnSave);
            pnlDialogActions.Location = new Point(30, 367);
            pnlDialogActions.Name = "pnlDialogActions";
            pnlDialogActions.Size = new Size(520, 65);
            pnlDialogActions.TabIndex = 9;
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
            // ReaderDialog
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 245, 247);
            ClientSize = new Size(578, 444);
            Controls.Add(pnlDialogActions);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtPhone);
            Controls.Add(lblPhone);
            Controls.Add(txtTicketNumber);
            Controls.Add(lblTicketNumber);
            Controls.Add(txtFullName);
            Controls.Add(lblFullName);
            Controls.Add(lblDialogTitle);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ForeColor = SystemColors.ControlText;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MaximumSize = new Size(600, 500);
            MinimizeBox = false;
            MinimumSize = new Size(600, 500);
            Name = "ReaderDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Информация о читателе";
            pnlDialogActions.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDialogTitle;
        private Label lblFullName;
        private TextBox txtFullName;
        private TextBox txtTicketNumber;
        private Label lblTicketNumber;
        private TextBox txtPhone;
        private Label lblPhone;
        private TextBox txtEmail;
        private Label lblEmail;
        private Panel pnlDialogActions;
        private Button btnCancel;
        private Button btnSave;
    }
}