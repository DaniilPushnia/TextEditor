using System;
using System.IO;
using Xunit;
using SmartTextEditor; // Подключаем нашу основную программу

namespace SmartTextEditor.Tests
{
    public class DocumentManagerTests
    {
        // Создаем объект нашего менеджера для проверок
        private readonly DocumentManager _manager = new DocumentManager();

        [Fact]
        public void LoadText_EmptyPath_ThrowsArgumentException()
        {
            // Перевіряємо, чи видасть програма помилку, якщо дати їй порожній шлях
            Assert.Throws<ArgumentException>(() => _manager.LoadText(""));
        }

        [Fact]
        public void LoadText_FileNotFound_ThrowsFileNotFoundException()
        {
            // Перевіряємо, чи видасть програма правильну помилку, якщо файлу не існує
            Assert.Throws<FileNotFoundException>(() => _manager.LoadText("dummy_file_that_does_not_exist.txt"));
        }

        [Fact]
        public void SaveAndLoadText_ValidData_WorksCorrectly()
        {
            // Створюємо тимчасовий файл для тесту
            string tempFile = Path.GetTempFileName();
            string expectedContent = "Тестовий рядок для перевірки збереження.";

            try
            {
                // ДІЯ: Зберігаємо текст, а потім читаємо його назад
                _manager.SaveText(tempFile, expectedContent);
                string actualContent = _manager.LoadText(tempFile);

                // ПЕРЕВІРКА: Чи збігається те, що ми зберегли, з тим, що прочитали?
                Assert.Equal(expectedContent, actualContent);
            }
            finally
            {
                // Прибираємо за собою (видаляємо тимчасовий файл)
                if (File.Exists(tempFile))
                    File.Delete(tempFile);
            }
        }
    }
}