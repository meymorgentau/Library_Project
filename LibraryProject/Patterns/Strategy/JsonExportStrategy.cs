
using LibraryProject.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;

namespace LibraryProject.Patterns.Strategy
{
    public class JsonExportStrategy : IExportStrategy
    {
        public void Export(object data, string filePath)
        {
            if (!(data is List<Book>) &&
                !(data is List<Reader>) &&
                !(data is List<BookLoan>))
            {
                throw new ArgumentException(
                    "Неподдерживаемый тип данных для экспорта.");
            }

            string json = JsonConvert.SerializeObject(
                data,
                Newtonsoft.Json.Formatting.Indented
            );

            File.WriteAllText(
                filePath,
                json,
                Encoding.UTF8
            );
        }
    }
}
