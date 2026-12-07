
using System;
using LibraryProject.Patterns.Strategy;

namespace LibraryProject.Controllers
{
    public class ExportController
    {
        private IExportStrategy exportStrategy;

        // Установка выбранной стратегии
        public void SetStrategy(IExportStrategy strategy)
        {
            if (strategy == null)
            {
                throw new ArgumentNullException("strategy");
            }

            exportStrategy = strategy;
        }

        // Выполнение экспорта
        public void Export(object data, string filePath)
        {
            if (exportStrategy == null)
            {
                throw new InvalidOperationException(
                    "Сначала необходимо выбрать формат экспорта.");
            }

            if (data == null)
            {
                throw new ArgumentNullException("data");
            }

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException(
                    "Не указан путь сохранения файла.");
            }

            exportStrategy.Export(data, filePath);
        }
    }
}
