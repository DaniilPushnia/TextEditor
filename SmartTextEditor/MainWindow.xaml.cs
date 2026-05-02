using Microsoft.Win32;
using System;
using System.Windows;
using System.Windows.Controls;

namespace SmartTextEditor
{
    public partial class MainWindow : Window
    {
        private DocumentManager _documentManager = new DocumentManager();
        private string _currentFilePath = null;
        private bool _isModified = false;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void MenuItemOpen_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Текстові файли (*.txt)|*.txt|Всі файли (*.*)|*.*";

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    EditorTextBox.Text = _documentManager.LoadText(openFileDialog.FileName);
                    _currentFilePath = openFileDialog.FileName;
                    _isModified = false;
                    UpdateStatusBar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Помилка при відкритті файлу: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void MenuItemSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_currentFilePath))
            {
                MenuItemSaveAs_Click(sender, e);
            }
            else
            {
                SaveToFile(_currentFilePath);
            }
        }

        private void MenuItemSaveAs_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Текстові файли (*.txt)|*.txt|Всі файли (*.*)|*.*";

            if (saveFileDialog.ShowDialog() == true)
            {
                SaveToFile(saveFileDialog.FileName);
            }
        }

        private void SaveToFile(string path)
        {
            try
            {
                _documentManager.SaveText(path, EditorTextBox.Text);
                _currentFilePath = path;
                _isModified = false;
                UpdateStatusBar();
                MessageBox.Show("Файл успішно збережено!", "Успіх", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при збереженні: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void MenuItemClear_Click(object sender, RoutedEventArgs e)
        {
            EditorTextBox.Clear();
            _currentFilePath = null;
            _isModified = false;
            UpdateStatusBar();
        }

        private void MenuItemExit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void EditorTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            _isModified = true;

            // Подсчет слов и символов
            int charCount = EditorTextBox.Text.Length;
            int wordCount = EditorTextBox.Text.Split(new char[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;

            if (StatusWordCount != null)
            {
                StatusWordCount.Text = $"Слів: {wordCount} | Символів: {charCount}";
            }
            UpdateStatusBar();
        }

        private void UpdateStatusBar()
        {
            if (StatusFilePath != null)
            {
                string statusText = string.IsNullOrEmpty(_currentFilePath) ? "Новий файл" : _currentFilePath;
                if (_isModified) statusText += " *";
                StatusFilePath.Text = statusText;
            }
        }
    }
}