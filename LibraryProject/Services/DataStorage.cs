
using System;
using System.IO;
using Newtonsoft.Json;
using LibraryProject.Models;

namespace LibraryProject.Services
{
    public class DataStorage
    {
        private readonly string filePath;

        public DataStorage()
        {
            string folderPath = Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.ApplicationData),
                "LibraryProject"
            );

            Directory.CreateDirectory(folderPath);

            filePath = Path.Combine(
                folderPath,
                "library.json"
            );
        }

        public void Save(Library library)
        {
            if (library == null)
                throw new ArgumentNullException("library");

            string json = JsonConvert.SerializeObject(
                library,
                Newtonsoft.Json.Formatting.Indented
            );

            File.WriteAllText(filePath, json);
        }

        public Library Load()
        {
            if (!File.Exists(filePath))
                return new Library();

            string json = File.ReadAllText(filePath);

            JsonSerializerSettings settings =
                new JsonSerializerSettings
                {
                    ObjectCreationHandling =
                        ObjectCreationHandling.Replace
                };

            Library library =
                JsonConvert.DeserializeObject<Library>(
                    json,
                    settings
                );

            if (library == null)
                return new Library();

            if (library.Loans != null)
            {
                foreach (BookLoan loan in library.Loans)
                {
                    if (string.IsNullOrEmpty(loan.Status))
                        loan.RestoreState("Active");
                    else
                        loan.RestoreState(loan.Status);

                    loan.CheckOverdue(DateTime.Today);
                }
            }

            return library;
        }
    }
}
