using System;
using System.IO;
using System.Text;

namespace SmartTextEditor
{
    public class DocumentManager
    {
        public string LoadText(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Шлях до файлу не може бути порожнім.");

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Файл не знайдено: {filePath}");

            return File.ReadAllText(filePath, Encoding.UTF8);
        }

        public void SaveText(string filePath, string content)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Шлях до файлу не може бути порожнім.");

            File.WriteAllText(filePath, content ?? string.Empty, Encoding.UTF8);
        }
    }
}