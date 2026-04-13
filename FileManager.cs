using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SearchMeanings
{
    using System;
    using System.IO;
    using System.Linq;
    using System.Text;

    public static class FileManager
    {
        // Корневая папка для всех генерируемых данных.
        private static readonly string BaseDirectory = "SearchData";
        private static readonly string[] FolderNames = { "Folder_1", "Folder_2", "Folder_3" };
        private const int ValuesPerFile = 5;
        private const int FilesPerFolder = 10;

        // Минимальное значение для генерации чисел.
        private const int MinValue = 1000;

        // Максимальное значение для генерации чисел.
        private const int MaxValue = 99999;

        // Удаляет старые данные, генерирует новую файловую структуру и прячет одно число (возвращает спрятанное число (строка) для поиска)
        public static string SetupNewData()
        {
            var rnd = new Random();

            // Генерируем число, которое будет спрятано
            var targetValue = rnd.Next(MinValue, MaxValue + 1).ToString();

            // Очистка и создание корневой директории
            if (Directory.Exists(BaseDirectory))
            {
                Directory.Delete(BaseDirectory, true);
            }
            Directory.CreateDirectory(BaseDirectory);

            var targetValuePlaced = false;

            // Цикл по папкам и файлам для генерации данных
            foreach (var folderName in FolderNames)
            {
                var folderPath = Path.Combine(BaseDirectory, folderName);
                Directory.CreateDirectory(folderPath);

                for (int i = 0; i < FilesPerFolder; i++)
                {
                    // Генерируем случайное имя файла
                    var fileName = $"{Path.GetRandomFileName().Replace(".", "")}.txt";
                    var filePath = Path.Combine(folderPath, fileName);
                    var values = new string[ValuesPerFile];

                    // Случайная и однократная попытка спрятать целевое число
                    if (!targetValuePlaced && rnd.Next(0, FilesPerFolder * FolderNames.Length * 2) == 0)
                    {
                        values[rnd.Next(ValuesPerFile)] = targetValue;
                        targetValuePlaced = true;
                    }

                    // Заполнение оставшихся позиций случайными числами
                    for (int j = 0; j < ValuesPerFile; j++)
                    {
                        if (values[j] == null)
                        {
                            values[j] = rnd.Next(MinValue, MaxValue + 1).ToString();
                        }
                    }

                    // Запись 5 значений в файл
                    File.WriteAllLines(filePath, values, Encoding.UTF8);
                }
            }

            // Гарантия, что целевое число будет размещено, если случайный выбор не сработал
            if (!targetValuePlaced)
            {
                var folderIndex = rnd.Next(FolderNames.Length);
                var targetFolder = Path.Combine(BaseDirectory, FolderNames[folderIndex]);
                var allFiles = Directory.GetFiles(targetFolder);

                if (allFiles.Any())
                {
                    var targetFile = allFiles[rnd.Next(allFiles.Length)];
                    // Перезаписываем одно значение на целевое
                    var lines = File.ReadAllLines(targetFile).ToList();
                    lines[rnd.Next(ValuesPerFile)] = targetValue;
                    File.WriteAllLines(targetFile, lines);
                }
            }

            return targetValue; // Возвращаем спрятанное число
        }

        // Ищет заданное число во всех файлах сгенерированной структуры.
        // Возвращает (ИмяПапки, ИмяФайла), если не найдено.
        public static (string folderName, string fileName) SearchValue(string targetValue)
        {
            if (!Directory.Exists(BaseDirectory)) return (null, null);

            var allFolders = Directory.GetDirectories(BaseDirectory);

            foreach (var folderPath in allFolders)
            {
                var folderName = Path.GetFileName(folderPath);
                var allFiles = Directory.GetFiles(folderPath, "*.txt");

                foreach (var filePath in allFiles)
                {
                    // Чтение строк для точного сравнения
                    var lines = File.ReadAllLines(filePath, Encoding.UTF8);

                    // Проверка точного совпадения в любой строке
                    if (lines.Any(line => line.Trim() == targetValue))
                    {
                        // Значение найдено
                        return (folderName, Path.GetFileName(filePath));
                    }
                }
            }

            return (null, null); // Значение не найдено
        }

        // Удаляет корневую папку с данными и все ее содержимое.
        public static void CleanupData()
        {
            if (Directory.Exists(BaseDirectory))
            {
                try
                {
                    Directory.Delete(BaseDirectory, true);
                }
                catch (Exception)
                {

                }
            }
        }
    }
}
