
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using LibraryProject.Models;
using LibraryProject.Controllers;
using LibraryProject.Patterns.Strategy;

namespace LibraryProject.Views.Export
{
    public partial class ExportView : UserControl
    {
        private readonly Library library;
        private readonly ExportController exportController;

        public ExportView(Library library)
        {
            InitializeComponent();

            if (library == null)
                throw new ArgumentNullException("library");

            this.library = library;
            exportController = new ExportController();

            // Временно оставляем только поддерживаемые типы данных
            cmbDataType.Items.Clear();
            cmbDataType.Items.Add("Книги");
            cmbDataType.Items.Add("Читатели");
            cmbDataType.Items.Add("Выдачи");

            cmbDataType.SelectedIndex = 0;
            cmbExportFormat.SelectedIndex = 0;

            btnExport.Click += btnExport_Click;
        }

        // Выполнение экспорта
        private void btnExport_Click(object sender, EventArgs e)
        {
            if (cmbDataType.SelectedIndex < 0 ||
                cmbExportFormat.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Выберите тип данных и формат файла.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            object data = null;
            string extension = "";
            string filter = "";

            // Получение выбранных данных
            switch (cmbDataType.Text)
            {
                case "Книги":
                    data = library.Books;
                    break;

                case "Читатели":
                    data = library.Readers;
                    break;

                case "Выдачи":
                    data = library.Loans;
                    break;
            }

            // Выбор стратегии и расширения файла
            switch (cmbExportFormat.SelectedIndex)
            {
                case 0:
                    exportController.SetStrategy(
                        new CsvExportStrategy()
                    );

                    extension = "csv";
                    filter = "CSV-файлы (*.csv)|*.csv";
                    break;

                case 1:
                    exportController.SetStrategy(
                        new JsonExportStrategy()
                    );

                    extension = "json";
                    filter = "JSON-файлы (*.json)|*.json";
                    break;

                case 2:
                    exportController.SetStrategy(
                        new TxtExportStrategy()
                    );

                    extension = "txt";
                    filter = "Текстовые файлы (*.txt)|*.txt";
                    break;
            }

            if (data == null)
            {
                MessageBox.Show(
                    "Не удалось получить данные для экспорта.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            // Окно выбора места сохранения
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = filter;
                dialog.DefaultExt = extension;
                dialog.AddExtension = true;
                dialog.FileName = "LibraryExport";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    exportController.Export(data, dialog.FileName);

                    MessageBox.Show(
                        "Данные успешно экспортированы!\n\nФайл:\n" +
                        dialog.FileName,
                        "Экспорт завершён",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Не удалось выполнить экспорт.\n\n" + ex.Message,
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void lblDataType_Click(object sender, EventArgs e)
        {
        }

    }
}
