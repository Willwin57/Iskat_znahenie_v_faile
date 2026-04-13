using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SearchMeanings
{
    public partial class MainWindow : Window
    {
        // Конструктор главного окна.
        public MainWindow()
        {
            InitializeComponent();

            // Подписываемся на события загрузки и закрытия окна
            this.Loaded += MainWindow_Loaded;
            this.Closing += MainWindow_Closing;
        }

        // Генерирует файлы с данными при загрузке окна
        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Блокируем кнопку на время генерации
            SearchButton.IsEnabled = false;

            try
            {
                // Асинхронный запуск генерации и получение спрятанного числа
                var tempTargetValue = await Task.Run(() => FileManager.SetupNewData());

                // Информируем пользователя о числе, которое можно найти
                MessageBox.Show(
                    $"Для демонстрации поиска сгенерированы новые файлы с числовыми значениями.\n" +
                    $"В одном из файлов гарантированно находится число:\n\n" +
                    $"{tempTargetValue}\n\n" +
                    $"Для проверки введите это число в поле.",
                    "Генерация данных завершена",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (System.Exception ex)
            {
                // Обработка ошибки генерации
                MessageBox.Show($"Ошибка при начальной генерации данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                // Разблокируем кнопку
                SearchButton.IsEnabled = true;
            }
        }

        // Удаляет сгенерированную папку с данными при закрытии программы.
        private void MainWindow_Closing(object sender, CancelEventArgs e)
        {
            // Вызываем метод очистки данных
            FileManager.CleanupData();
        }

        // Запускает асинхронный поиск введенного числа в файлах.
        private async void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            var targetValue = SearchValueTextBox.Text.Trim();

            // Проверка: введенное значение должно быть числом
            if (string.IsNullOrEmpty(targetValue) || !int.TryParse(targetValue, out _))
            {
                MessageBox.Show("Введите **числовое** значение для поиска.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Блокируем кнопку на время поиска
            SearchButton.IsEnabled = false;

            try
            {
                // Асинхронный запуск поиска в отдельном потоке
                var result = await Task.Run(() => FileManager.SearchValue(targetValue));

                // Вывод результата
                if (result.folderName != null)
                {
                    // Найдено
                    var message = $"Число '{targetValue}' найдено!\n\n" +
                                  $"Папка: {result.folderName}\n" +
                                  $"Файл: {result.fileName}";

                    MessageBox.Show(message, "Результат поиска", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Не найдено
                    MessageBox.Show($"Число '{targetValue}' НЕ найдено в текущем наборе файлов.", "Результат поиска", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Произошла ошибка при поиске: {ex.Message}", "Критическая ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                // Разблокируем кнопку
                SearchButton.IsEnabled = true;
            }
        }
    }
}