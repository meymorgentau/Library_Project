
using System;
using System.Linq;
using System.Windows.Forms;
using LibraryProject.Controllers;

namespace LibraryProject.Views.Notifications
{
    public partial class NotificationsView : UserControl
    {
        private readonly NotificationController controller;

        public NotificationsView(NotificationController controller)
        {
            InitializeComponent();

            if (controller == null)
                throw new ArgumentNullException("controller");

            this.controller = controller;

            cmbNotificationFilter.SelectedIndex = 0;

            txtNotificationSearch.TextChanged +=
                txtNotificationSearch_TextChanged;

            cmbNotificationFilter.SelectedIndexChanged +=
                cmbNotificationFilter_SelectedIndexChanged;

            btnMarkAsRead.Click += btnMarkAsRead_Click;
            btnMarkAllAsRead.Click += btnMarkAllAsRead_Click;
            btnRefreshNotifications.Click += btnRefreshNotifications_Click;

            VisibleChanged += NotificationsView_VisibleChanged;

            RefreshNotifications();
        }

        // Обновление таблицы уведомлений
        private void RefreshNotifications()
        {
            var notifications = controller.GetAllNotifications();

            string search = txtNotificationSearch.Text.Trim().ToLower();

            if (!string.IsNullOrWhiteSpace(search))
            {
                notifications = notifications
                    .Where(n =>
                        (n.Title ?? "").ToLower().Contains(search) ||
                        (n.Message ?? "").ToLower().Contains(search))
                    .ToList();
            }

            string filter = cmbNotificationFilter.Text;

            if (filter == "Непрочитанные")
            {
                notifications = notifications
                    .Where(n => !n.IsRead)
                    .ToList();
            }
            else if (filter == "Прочитанные")
            {
                notifications = notifications
                    .Where(n => n.IsRead)
                    .ToList();
            }
            else if (filter == "Сегодня")
            {
                notifications = notifications
                    .Where(n => n.Date.Date == DateTime.Today)
                    .ToList();
            }

            // Создаём отдельные строки для отображения
            var displayData = notifications.Select(n => new
            {
                Id = n.Id,
                Title = n.Title,
                Message = n.Message,
                Date = n.Date.ToString("dd.MM.yyyy HH:mm"),
                IsRead = n.IsRead ? "Да" : "Нет"
            }).ToList();

            dgvNotifications.DataSource = null;
            dgvNotifications.AutoGenerateColumns = true;
            dgvNotifications.DataSource = displayData;

            if (dgvNotifications.Columns["Id"] != null)
                dgvNotifications.Columns["Id"].Visible = false;

            if (dgvNotifications.Columns["Title"] != null)
                dgvNotifications.Columns["Title"].HeaderText = "Заголовок";

            if (dgvNotifications.Columns["Message"] != null)
            {
                dgvNotifications.Columns["Message"].HeaderText = "Сообщение";
                dgvNotifications.Columns["Message"].AutoSizeMode =
                    DataGridViewAutoSizeColumnMode.Fill;
            }

            if (dgvNotifications.Columns["Date"] != null)
                dgvNotifications.Columns["Date"].HeaderText = "Дата";

            if (dgvNotifications.Columns["IsRead"] != null)
                dgvNotifications.Columns["IsRead"].HeaderText = "Прочитано";

            lblNotificationCount.Text =
                "Найдено уведомлений: " + notifications.Count;
        }

        // Поиск
        private void txtNotificationSearch_TextChanged(
            object sender, EventArgs e)
        {
            RefreshNotifications();
        }

        // Фильтрация
        private void cmbNotificationFilter_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            RefreshNotifications();
        }

        // Отметить выбранное уведомление прочитанным
        private void btnMarkAsRead_Click(object sender, EventArgs e)
        {
            if (dgvNotifications.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Выберите уведомление.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            int id = Convert.ToInt32(
                dgvNotifications.SelectedRows[0].Cells["Id"].Value
            );

            controller.MarkAsRead(id);

            RefreshNotifications();
        }

        // Отметить все уведомления прочитанными
        private void btnMarkAllAsRead_Click(object sender, EventArgs e)
        {
            if (controller.GetUnreadNotifications().Count == 0)
            {
                MessageBox.Show(
                    "Нет непрочитанных уведомлений.",
                    "Информация",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            DialogResult result = MessageBox.Show(
                "Отметить все уведомления как прочитанные?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                controller.MarkAllAsRead();
                RefreshNotifications();
            }
        }

        // Ручное обновление
        private void btnRefreshNotifications_Click(
            object sender, EventArgs e)
        {
            RefreshNotifications();
        }

        // Обновление при открытии раздела
        private void NotificationsView_VisibleChanged(
            object sender, EventArgs e)
        {
            if (Visible)
                RefreshNotifications();
        }
    }
}
