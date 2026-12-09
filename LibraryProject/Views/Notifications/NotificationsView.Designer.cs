namespace LibraryProject.Views.Notifications
{
    partial class NotificationsView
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
            lblPageTitle = new Label();
            lblPageDescription = new Label();
            pnlNotificationToolbar = new Panel();
            txtNotificationSearch = new TextBox();
            cmbNotificationFilter = new ComboBox();
            pnlNotificationActions = new Panel();
            btnMarkAsRead = new Button();
            btnMarkAllAsRead = new Button();
            btnRefreshNotifications = new Button();
            dgvNotifications = new DataGridView();
            lblNotificationCount = new Label();
            pnlNotificationToolbar.SuspendLayout();
            pnlNotificationActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNotifications).BeginInit();
            SuspendLayout();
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
            lblPageTitle.Text = "Уведомления";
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
            lblPageDescription.Text = "Просмотр важных событий и уведомлений библиотеки";
            lblPageDescription.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlNotificationToolbar
            // 
            pnlNotificationToolbar.BackColor = Color.Transparent;
            pnlNotificationToolbar.Controls.Add(cmbNotificationFilter);
            pnlNotificationToolbar.Controls.Add(txtNotificationSearch);
            pnlNotificationToolbar.Location = new Point(30, 108);
            pnlNotificationToolbar.Name = "pnlNotificationToolbar";
            pnlNotificationToolbar.Size = new Size(850, 65);
            pnlNotificationToolbar.TabIndex = 2;
            // 
            // txtNotificationSearch
            // 
            txtNotificationSearch.BackColor = Color.White;
            txtNotificationSearch.BorderStyle = BorderStyle.FixedSingle;
            txtNotificationSearch.ForeColor = Color.FromArgb(104, 70, 83);
            txtNotificationSearch.Location = new Point(0, 17);
            txtNotificationSearch.Name = "txtNotificationSearch";
            txtNotificationSearch.Size = new Size(300, 34);
            txtNotificationSearch.TabIndex = 0;
            // 
            // cmbNotificationFilter
            // 
            cmbNotificationFilter.BackColor = Color.White;
            cmbNotificationFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNotificationFilter.FlatStyle = FlatStyle.Flat;
            cmbNotificationFilter.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            cmbNotificationFilter.ForeColor = Color.FromArgb(104, 70, 83);
            cmbNotificationFilter.FormattingEnabled = true;
            cmbNotificationFilter.Items.AddRange(new object[] { "Все уведомления", "Непрочитанные", "Прочитанные", "Сегодня" });
            cmbNotificationFilter.Location = new Point(306, 17);
            cmbNotificationFilter.Name = "cmbNotificationFilter";
            cmbNotificationFilter.Size = new Size(220, 33);
            cmbNotificationFilter.TabIndex = 1;
            // 
            // pnlNotificationActions
            // 
            pnlNotificationActions.BackColor = Color.Transparent;
            pnlNotificationActions.Controls.Add(btnMarkAllAsRead);
            pnlNotificationActions.Controls.Add(btnMarkAsRead);
            pnlNotificationActions.Controls.Add(btnRefreshNotifications);
            pnlNotificationActions.Location = new Point(30, 179);
            pnlNotificationActions.Name = "pnlNotificationActions";
            pnlNotificationActions.Size = new Size(850, 55);
            pnlNotificationActions.TabIndex = 3;
            // 
            // btnMarkAsRead
            // 
            btnMarkAsRead.BackColor = Color.FromArgb(185, 121, 145);
            btnMarkAsRead.Cursor = Cursors.Hand;
            btnMarkAsRead.FlatAppearance.BorderSize = 0;
            btnMarkAsRead.FlatStyle = FlatStyle.Flat;
            btnMarkAsRead.Font = new Font("Segoe UI", 9F);
            btnMarkAsRead.ForeColor = Color.White;
            btnMarkAsRead.Location = new Point(0, 0);
            btnMarkAsRead.Name = "btnMarkAsRead";
            btnMarkAsRead.Size = new Size(280, 40);
            btnMarkAsRead.TabIndex = 0;
            btnMarkAsRead.Text = "Отметить прочитанным";
            btnMarkAsRead.UseVisualStyleBackColor = false;
            // 
            // btnMarkAllAsRead
            // 
            btnMarkAllAsRead.BackColor = Color.FromArgb(233, 184, 201);
            btnMarkAllAsRead.Cursor = Cursors.Hand;
            btnMarkAllAsRead.FlatAppearance.BorderSize = 0;
            btnMarkAllAsRead.FlatStyle = FlatStyle.Flat;
            btnMarkAllAsRead.Font = new Font("Segoe UI", 9F);
            btnMarkAllAsRead.ForeColor = Color.FromArgb(104, 70, 83);
            btnMarkAllAsRead.Location = new Point(286, 0);
            btnMarkAllAsRead.Name = "btnMarkAllAsRead";
            btnMarkAllAsRead.Size = new Size(280, 40);
            btnMarkAllAsRead.TabIndex = 1;
            btnMarkAllAsRead.Text = "Отметить все прочитанными";
            btnMarkAllAsRead.UseVisualStyleBackColor = false;
            // 
            // btnRefreshNotifications
            // 
            btnRefreshNotifications.BackColor = Color.FromArgb(246, 220, 229);
            btnRefreshNotifications.Cursor = Cursors.Hand;
            btnRefreshNotifications.FlatAppearance.BorderSize = 0;
            btnRefreshNotifications.FlatStyle = FlatStyle.Flat;
            btnRefreshNotifications.Font = new Font("Segoe UI", 9F);
            btnRefreshNotifications.ForeColor = Color.FromArgb(104, 70, 83);
            btnRefreshNotifications.Location = new Point(572, 0);
            btnRefreshNotifications.Name = "btnRefreshNotifications";
            btnRefreshNotifications.Size = new Size(280, 40);
            btnRefreshNotifications.TabIndex = 2;
            btnRefreshNotifications.Text = "Обновить";
            btnRefreshNotifications.UseVisualStyleBackColor = false;
            // 
            // dgvNotifications
            // 
            dgvNotifications.AllowUserToAddRows = false;
            dgvNotifications.AllowUserToDeleteRows = false;
            dgvNotifications.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvNotifications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNotifications.BackgroundColor = Color.White;
            dgvNotifications.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(246, 220, 229);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(104, 70, 83);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvNotifications.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvNotifications.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(104, 70, 83);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(233, 184, 201);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(104, 70, 83);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvNotifications.DefaultCellStyle = dataGridViewCellStyle2;
            dgvNotifications.EnableHeadersVisualStyles = false;
            dgvNotifications.Location = new Point(30, 275);
            dgvNotifications.MultiSelect = false;
            dgvNotifications.Name = "dgvNotifications";
            dgvNotifications.RowHeadersVisible = false;
            dgvNotifications.RowHeadersWidth = 62;
            dgvNotifications.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNotifications.Size = new Size(850, 370);
            dgvNotifications.TabIndex = 4;
            dgvNotifications.UseWaitCursor = true;
            // 
            // lblNotificationCount
            // 
            lblNotificationCount.BackColor = Color.Transparent;
            lblNotificationCount.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            lblNotificationCount.ForeColor = Color.FromArgb(185, 121, 145);
            lblNotificationCount.Location = new Point(30, 648);
            lblNotificationCount.Name = "lblNotificationCount";
            lblNotificationCount.Size = new Size(300, 25);
            lblNotificationCount.TabIndex = 5;
            lblNotificationCount.Text = "Всего уведомлений: 0";
            lblNotificationCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // NotificationsView
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 245, 247);
            Controls.Add(lblNotificationCount);
            Controls.Add(dgvNotifications);
            Controls.Add(pnlNotificationActions);
            Controls.Add(pnlNotificationToolbar);
            Controls.Add(lblPageDescription);
            Controls.Add(lblPageTitle);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Name = "NotificationsView";
            Size = new Size(900, 700);
            pnlNotificationToolbar.ResumeLayout(false);
            pnlNotificationToolbar.PerformLayout();
            pnlNotificationActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNotifications).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblPageTitle;
        private Label lblPageDescription;
        private Panel pnlNotificationToolbar;
        private TextBox txtNotificationSearch;
        private ComboBox cmbNotificationFilter;
        private Panel pnlNotificationActions;
        private Button btnRefreshNotifications;
        private Button btnMarkAllAsRead;
        private Button btnMarkAsRead;
        private DataGridView dgvNotifications;
        private Label lblNotificationCount;
    }
}
