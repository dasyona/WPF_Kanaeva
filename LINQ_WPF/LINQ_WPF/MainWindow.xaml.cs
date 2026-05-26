using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace WpfLinqTasks
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ClearUI();
        }

        private void ClearUI()
        {
            TitleTextBlock.Text = "Выберите задание из меню";
            InputPanel.Children.Clear();
            ResultTextBlock.Text = "Результат будет здесь...";
        }

        /// <summary>
        /// Задание 1: Подсчет количества вхождений слова в тексте (без учета регистра)
        /// </summary>
        private void Task1_Click(object sender, RoutedEventArgs e)
        {
            ClearUI();
            TitleTextBlock.Text = "Задание 1: Поиск слова в тексте";

            string text = "Слон и моська. Слон повстречал моську и СЛОН...";

            var stack = new StackPanel();

            var textBlock = new TextBlock
            {
                Text = "Текст: " + text,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 10)
            };

            var wordLabel = new TextBlock
            {
                Text = "Введите слово для поиска:",
                Margin = new Thickness(0, 5, 0, 5)
            };

            var wordBox = new TextBox
            {
                Margin = new Thickness(0, 0, 0, 10),
                Width = 200
            };

            var searchBtn = new Button
            {
                Content = "Найти",
                Width = 100,
                Margin = new Thickness(0, 0, 0, 10)
            };

            stack.Children.Add(textBlock);
            stack.Children.Add(wordLabel);
            stack.Children.Add(wordBox);
            stack.Children.Add(searchBtn);

            InputPanel.Children.Add(stack);

            searchBtn.Click += (s, ev) =>
            {
                string searchWord = wordBox.Text.Trim();
                if (string.IsNullOrEmpty(searchWord))
                {
                    ResultTextBlock.Text = "Ошибка: введите слово для поиска!";
                    return;
                }

                var words = text.Split(new char[] { ' ', '.', ',', '!', '?', '-', '\n', '\r' },
                                       StringSplitOptions.RemoveEmptyEntries);

                int count = words.Count(w => string.Equals(w, searchWord, StringComparison.OrdinalIgnoreCase));

                ResultTextBlock.Text = $"Были найдены {count} вхождений(е) поискового запроса \"{searchWord}\"";
            };
        }

        /// <summary>
        /// Задание 2: Работа с массивом строк, содержащих символ "/"
        /// </summary>
        private void Task2_Click(object sender, RoutedEventArgs e)
        {
            ClearUI();
            TitleTextBlock.Text = "Задание 2: Работа с массивом строк";

            var stack = new StackPanel();

            var desc = new TextBlock
            {
                Text = "Введите элементы массива через запятую (например: abc,123,def/,ghi,45/jkl,789,mno/)",
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 0, 0, 10)
            };

            var inputBox = new TextBox
            {
                Text = "a1,b2/c,def/,123,hello/,xyZ,789/",
                Margin = new Thickness(0, 0, 0, 10)
            };

            var btn = new Button { Content = "Выполнить", Margin = new Thickness(0, 0, 0, 20), Width = 150 };

            stack.Children.Add(desc);
            stack.Children.Add(inputBox);
            stack.Children.Add(btn);
            InputPanel.Children.Add(stack);

            btn.Click += (s, ev) =>
            {
                string[] array = inputBox.Text.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                StringBuilder result = new StringBuilder();

                // А) Подсчет цифр
                var digits = array.SelectMany(str => str.Where(ch => char.IsDigit(ch))).ToList();
                result.AppendLine($"А) Количество цифр в массиве: {digits.Count}");
                result.AppendLine($"   Все цифры: {string.Join(", ", digits)}");
                result.AppendLine(new string('-', 50));

                // Б) Элементы до "/"
                var beforeSlash = array.TakeWhile(str => !str.Contains("/")).ToList();
                result.AppendLine($"Б) Элементы до первого символа '/':");
                result.AppendLine($"   {string.Join(", ", beforeSlash)}");
                result.AppendLine(new string('-', 50));

                // В) Элементы после "/"
                int firstSlashIndex = -1;
                for (int i = 0; i < array.Length; i++)
                {
                    if (array[i].Contains("/"))
                    {
                        firstSlashIndex = i;
                        break;
                    }
                }

                if (firstSlashIndex != -1 && firstSlashIndex + 1 < array.Length)
                {
                    var afterSlash = array.Skip(firstSlashIndex + 1).ToList();

                    var transformed = afterSlash.Select(str => new string(str.Select(ch => char.IsUpper(ch) ? char.ToLower(ch) : char.ToUpper(ch)).ToArray())).ToList();

                    result.AppendLine($"В) Элементы после символа '/':");
                    result.AppendLine($"   Исходные: {string.Join(", ", afterSlash)}");
                    result.AppendLine($"   С измененным регистром: {string.Join(", ", transformed)}");

                    string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "result_task2.txt");
                    File.WriteAllLines(filePath, transformed);
                    result.AppendLine($"   Результат сохранен в: {filePath}");
                }
                else
                {
                    result.AppendLine("В) Нет элементов после символа '/'");
                }

                ResultTextBlock.Text = result.ToString();
            };
        }

        /// <summary>
        /// Задание 3: Частота чисел в массиве с плавающей запятой
        /// </summary>
        private void Task3_Click(object sender, RoutedEventArgs e)
        {
            ClearUI();
            TitleTextBlock.Text = "Задание 3: Частота чисел";

            var stack = new StackPanel();

            var desc = new TextBlock
            {
                Text = "Введите числа через точку с запятой (пример: 5,1; 1,3; 9,2; 2; 3; 5,1; 3)",
                TextWrapping = TextWrapping.Wrap
            };

            var defaultNumbers = "5,1; 1,3; 9,2; 2; 3; 5,1; 3";
            var inputBox = new TextBox { Text = defaultNumbers, Margin = new Thickness(0, 10, 0, 10) };
            var btn = new Button { Content = "Вычислить", Width = 150, Margin = new Thickness(0, 0, 0, 10) };

            stack.Children.Add(desc);
            stack.Children.Add(inputBox);
            stack.Children.Add(btn);
            InputPanel.Children.Add(stack);

            btn.Click += (s, ev) =>
            {
                try
                {
                    string[] parts = inputBox.Text.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
                    var numbers = new List<double>();

                    foreach (var part in parts)
                    {
                        string cleaned = part.Trim().Replace('.', ',');
                        numbers.Add(double.Parse(cleaned));
                    }

                    var frequency = numbers.GroupBy(n => n)
                                           .Select(g => new { Number = g.Key, Count = g.Count() })
                                           .ToList();

                    StringBuilder result = new StringBuilder();
                    result.AppendLine("а) Число и частота встречаемости:");
                    result.AppendLine("--------------------------------");
                    foreach (var item in frequency)
                    {
                        result.AppendLine($"{item.Number} - {item.Count}");
                    }

                    result.AppendLine("\nб) Новый массив (число * частоту):");
                    result.AppendLine("--------------------------------");

                    var newArray = numbers.Select(num => num * frequency.First(f => f.Number == num).Count).ToList();

                    result.AppendLine("Исходный массив: " + string.Join(", ", numbers));
                    result.AppendLine("Новый массив:    " + string.Join(", ", newArray));

                    ResultTextBlock.Text = result.ToString();
                }
                catch (Exception ex)
                {
                    ResultTextBlock.Text = $"Ошибка ввода: {ex.Message}\nИспользуйте формат: 5,1; 1,3; 9,2; 2; 3; 5,1; 3";
                }
            };
        }

        /// <summary>
        /// Задание 4: Сортировка стран по длине названия, затем по имени
        /// </summary>
        private void Task4_Click(object sender, RoutedEventArgs e)
        {
            ClearUI();
            TitleTextBlock.Text = "Задание 4: Страны с населением больше N";

            var stack = new StackPanel();

            var desc = new TextBlock
            {
                Text = "Список стран (название, население):",
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 0, 5)
            };

            var countriesList = new TextBlock
            {
                Text = "Россия 146023195\nСингапур 6058739\nСША 335028178\nФранция 65790152\nИндия 1408044253\nБразилия 215681045\nЕгипет 105838455",
                FontFamily = new System.Windows.Media.FontFamily("Consolas"),
                Margin = new Thickness(0, 0, 0, 10)
            };

            var nLabel = new TextBlock { Text = "Введите минимальную численность населения:", Margin = new Thickness(0, 5, 0, 5) };
            var nBox = new TextBox { Text = "104000000", Width = 150, Margin = new Thickness(0, 0, 0, 10) };
            var btn = new Button { Content = "Показать результат", Width = 180, Margin = new Thickness(0, 0, 0, 10) };

            stack.Children.Add(desc);
            stack.Children.Add(countriesList);
            stack.Children.Add(nLabel);
            stack.Children.Add(nBox);
            stack.Children.Add(btn);
            InputPanel.Children.Add(stack);

            btn.Click += (s, ev) =>
            {
                if (!int.TryParse(nBox.Text, out int minPopulation))
                {
                    ResultTextBlock.Text = "Ошибка: введите целое число!";
                    return;
                }

                var countries = new List<Country>
                {
                    new Country("Россия", 146023195),
                    new Country("Сингапур", 6058739),
                    new Country("США", 335028178),
                    new Country("Франция", 65790152),
                    new Country("Индия", 1408044253),
                    new Country("Бразилия", 215681045),
                    new Country("Египет", 105838455)
                };

                var result = countries
                    .Where(c => c.Population > minPopulation)
                    .OrderBy(c => c.Name.Length)
                    .ThenBy(c => c.Name)
                    .ToList();

                StringBuilder sb = new StringBuilder();
                sb.AppendLine($"Упорядоченный список стран, у которых численность больше {minPopulation:N0}:");
                sb.AppendLine("----------------------------------------");

                if (result.Count == 0)
                {
                    sb.AppendLine("Нет стран с населением больше указанного значения.");
                }
                else
                {
                    foreach (var country in result)
                    {
                        sb.AppendLine($"{country.Name} {country.Population:N0}");
                    }
                }

                ResultTextBlock.Text = sb.ToString();
            };
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }

    /// <summary>
    /// Класс для хранения информации о стране
    /// </summary>
    public class Country
    {
        public string Name { get; set; }
        public int Population { get; set; }

        public Country(string name, int population)
        {
            Name = name;
            Population = population;
        }
    }
}