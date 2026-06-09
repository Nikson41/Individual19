using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Individual19
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Кількість дисків у поточній грі
        int diskCount;
        // Лічильник виконаних ходів
        int moves;

        /* 
        Конструктор головного вікна.
        Ініціалізує компоненти інтерфейсу та заповнює ComboBox
        можливими значеннями кількості дисків.
        */
        public MainWindow()
        {
            InitializeComponent();

            cbDisks.ItemsSource = Enumerable.Range(3, 7);

            cbDisks.SelectionChanged += cbDisks_SelectionChanged;

            cbDisks.SelectedIndex = 0;

        }


        /* 
        Викликається при зміні кількості дисків.
        Створює нову початкову конфігурацію гри.
        */
        private void cbDisks_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            diskCount = (int)cbDisks.SelectedItem;

            CreateTower();
        }

        /*
         Обробник натискання на диск.
         Дозволяє перетягувати лише верхній диск вибраної вежі.
         */
        private void Disk_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Border disk = sender as Border;

            // Перевірка коректності об'єкта
            if (disk == null)
                return;

            StackPanel parent = disk.Parent as StackPanel;

            if (parent == null)
                return;

            if (parent.Children.Count == 0)
                return;

            // Перетягувати можна лише останній (верхній) диск
            if (parent.Children[parent.Children.Count - 1] != disk)
                return;

            // Запуск механізму Drag&Drop
            DragDrop.DoDragDrop(
                disk,
                disk,
                DragDropEffects.Move);
        }

        /*
            Створює початковий стан гри.
            Формує всі диски програмно під час виконання програми.
         */
        private void CreateTower()
        {
            if (cbDisks.SelectedItem == null)
                return;

            diskCount = (int)cbDisks.SelectedItem;

            // Очищення всіх трьох веж
            towerA.Children.Clear();
            towerB.Children.Clear();
            towerC.Children.Clear();

            // Скидання лічильника ходів
            moves = 0;

            tbMoves.Text = "Ходи: 0";
            tbStatus.Text = "";

            // Масив кольорів для дисків
            Brush[] colors =
            {
                Brushes.Crimson,
                Brushes.DarkOrange,
                Brushes.Gold,
                Brushes.ForestGreen,
                Brushes.DodgerBlue,
                Brushes.MediumPurple,
                Brushes.DeepPink,
                Brushes.Teal,
                Brushes.SaddleBrown
            };

            // Створення дисків від найбільшого до найменшого
            for (int i = diskCount; i >= 1; i--)
            {
                // Створення графічного елемента Border,
                // який виконує роль диска
                Border disk = new Border();

                // Розмір диска залежить від його порядкового номера
                disk.Width = 50 + i * 25;
                disk.Height = 25;

                // Закруглення кутів
                disk.CornerRadius = new CornerRadius(5);

                // Встановлення кольору
                disk.Background =
                    colors[(i - 1) % colors.Length];

                // Рамка диска
                disk.BorderBrush = Brushes.Black;
                disk.BorderThickness = new Thickness(1);

                disk.Margin = new Thickness(2);

                // Підписка на подію натискання
                disk.MouseDown += Disk_MouseDown;

                // Додавання диска до першої вежі
                towerA.Children.Add(disk);
            }
        }

        /*
            Виконується під час перетягування диска над вежею.
            Визначає, чи дозволено виконати хід.
         */
        private void Tower_DragOver(object sender, DragEventArgs e)
        {
            Border disk = e.Data.GetData(typeof(Border)) as Border;

            StackPanel target = sender as StackPanel;

            e.Effects = CanMove(disk, target) ? DragDropEffects.Move: DragDropEffects.None;

            e.Handled = true;
        }

        /*
         
         */
        private bool CanMove(Border disk, StackPanel target)
        {
            if (disk == null || target == null)
                return false;

            // Якщо вежа порожня — хід дозволено
            if (target.Children.Count == 0)
                return true;

            Border topDisk =
                target.Children[target.Children.Count - 1] as Border;

            if (topDisk == null)
                return false;

            return disk.Width < topDisk.Width;
        }

        // Виконується після відпускання диска над вежею.
        private void Tower_Drop(object sender, DragEventArgs e)
        {
            Border disk = e.Data.GetData(typeof(Border)) as Border;

            StackPanel target = sender as StackPanel;

            if (!CanMove(disk, target))
                return;

            MoveDisk(disk, target);
        }

        /*
             Переміщує диск між вежами
             та оновлює кількість ходів.
         */
        private void MoveDisk(Border disk, StackPanel target)
        {
            StackPanel source = disk.Parent as StackPanel;

            // Видалення зі старої вежі
            source.Children.Remove(disk);

            // Додавання до нової вежі
            target.Children.Add(disk);

            moves++;

            tbMoves.Text = $"Ходи: {moves}";

            CheckWin();
        }

        /*
         Перевіряє завершення гри.
         Гра вважається завершеною, якщо всі диски
         перенесено на другу або третю вежу.
         */
        private void CheckWin()
        {
            if (towerB.Children.Count == diskCount || towerC.Children.Count == diskCount)
            {
                tbStatus.Text = "Задачу розв'язано!";
            }
        }

        /*
            Рекурсивний алгоритм автоматичного розв'язання
            задачі Ханойської вежі.
         */
        private async Task SolveTower(int n, StackPanel source, StackPanel target, StackPanel temp)
        {
            // Базовий випадок рекурсії
            if (n == 0)
                return;

            // Перенесення верхніх n-1 дисків
            await SolveTower(
                n - 1,
                source,
                temp,
                target);

            if (source.Children.Count == 0)
                return;

            Border disk = source.Children[source.Children.Count - 1] as Border;

            if (disk == null)
                return;

            // Переміщення поточного диска
            MoveDisk(disk, target);

            // Затримка для демонстрації
            await Task.Delay(700);

            // Перенесення решти дисків
            await SolveTower(
                n - 1,
                temp,
                target,
                source);
        }

        /*
            Кнопка "Нова гра".
            Створює початкову конфігурацію заново.
         */
        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            CreateTower();
        }

        /*
            Кнопка "Авто".
            Запускає автоматичне розв'язання задачі.
         */
        private async void btnDemo_Click(object sender, RoutedEventArgs e)
        {
            CreateTower();

            await SolveTower(
                diskCount,
                towerA,
                towerC,
                towerB);
        }
    }
}
