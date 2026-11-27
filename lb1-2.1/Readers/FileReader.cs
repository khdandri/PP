using lb1.Interfaces;
using lb1.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace lb1.Readers
{
    public class FileReader : IDataReader
    {
        private readonly string _filePath;

        public FileReader(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Шлях до файлу не може бути порожнім.", nameof(filePath));

            _filePath = filePath;
        }

        public string ReadContent()
        {
            if (!File.Exists(_filePath))
                throw new FileNotFoundException($"Файл не знайдено: {_filePath}");

            return File.ReadAllText(_filePath);
        }
    }
}
