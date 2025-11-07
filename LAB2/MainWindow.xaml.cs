using System;
using System.Collections.Generic;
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

namespace LAB2
{
    
    public partial class MainWindow : Window
    {
        private ClanGenerator _clanGenerator;
        private Clan _currentClan;

        public MainWindow()
        {
            InitializeComponent();
            _clanGenerator = new ClanGenerator();
        }

        private void GenerateClan_Click(object sender, RoutedEventArgs e)
        {
            _currentClan = _clanGenerator.GenerateClan("Мій Клан");
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            if (_currentClan == null) return;

            // Очистити контейнери
            TextDisplayPanel.Children.Clear();
            GraphicDisplayPanel.Children.Clear();

            // Вивід інформації про главу клану
            LeaderInfoTextBlock.Text = _currentClan.Leader?.GetLeaderInfo() ?? "Глава не обраний";

            // Відображення в текстовому вигляді
            if (DisplayModeTabControl.SelectedIndex == 0)
            {
                DisplayTextInfo();
            }
            // Відображення в графічному вигляді
            else
            {
                DisplayGraphicInfo();
            }
        }

        private void DisplayTextInfo()
        {
            var textBlock = new TextBlock
            {
                TextWrapping = TextWrapping.Wrap,
                FontFamily = new FontFamily("Courier New"),
                FontSize = 12
            };

            textBlock.Inlines.Add(new Run($"=== КЛАН: {_currentClan.Name} ===\n\n") { FontWeight = FontWeights.Bold });

            textBlock.Inlines.Add(new Run($"=== ВОЇНИ ({_currentClan.Warriors.Count}) ===\n") { Foreground = Brushes.Red, FontWeight = FontWeights.Bold });
            for (int i = 0; i < _currentClan.Warriors.Count; i++)
            {
                var warrior = _currentClan.Warriors[i];
                var info = $"{i + 1}. {warrior.GetInfo()}";
                if (_currentClan.Leader != null && warrior == _currentClan.Leader.LeaderUnit)
                    info += " [ГЛАВА КЛАНУ]";
                textBlock.Inlines.Add(new Run(info + "\n"));
            }

            textBlock.Inlines.Add(new Run($"\n=== ЕЛЬФИ ({_currentClan.Elves.Count}) ===\n") { Foreground = Brushes.Green, FontWeight = FontWeights.Bold });
            for (int i = 0; i < _currentClan.Elves.Count; i++)
            {
                var elf = _currentClan.Elves[i];
                var info = $"{i + 1}. {elf.GetInfo()}";
                if (_currentClan.Leader != null && elf == _currentClan.Leader.LeaderUnit)
                    info += " [ГЛАВА КЛАНУ]";
                textBlock.Inlines.Add(new Run(info + "\n"));
            }

            textBlock.Inlines.Add(new Run($"\n=== ГНОМИ ({_currentClan.Dwarves.Count}) ===\n") { Foreground = Brushes.Brown, FontWeight = FontWeights.Bold });
            for (int i = 0; i < _currentClan.Dwarves.Count; i++)
            {
                var dwarf = _currentClan.Dwarves[i];
                var info = $"{i + 1}. {dwarf.GetInfo()}";
                if (_currentClan.Leader != null && dwarf == _currentClan.Leader.LeaderUnit)
                    info += " [ГЛАВА КЛАНУ]";
                textBlock.Inlines.Add(new Run(info + "\n"));
            }

            TextDisplayPanel.Children.Add(new ScrollViewer { Content = textBlock });
        }

        private void DisplayGraphicInfo()
        {
            // Створення Canvas для позиціонування
            var canvas = new Canvas();
            canvas.Width = 600;
            canvas.Height = 600;
            canvas.Background = Brushes.LightGray;

            // Додавання всіх юнітів на карту
            AddUnitsToCanvas(canvas, _currentClan.Warriors, Brushes.Red);
            AddUnitsToCanvas(canvas, _currentClan.Elves, Brushes.Green);
            AddUnitsToCanvas(canvas, _currentClan.Dwarves, Brushes.Brown);

            // Додавання легенди
            AddLegend(canvas);

            GraphicDisplayPanel.Children.Add(canvas);
        }

        private void AddUnitsToCanvas(Canvas canvas, List<Unit> units, Brush color)
        {
            foreach (var unit in units)
            {
                var ellipse = new Ellipse
                {
                    Width = 12,
                    Height = 12,
                    Fill = color,
                    Stroke = Brushes.Black,
                    StrokeThickness = 1,
                    ToolTip = $"{unit.Name}\nЗброя: {unit.Weapon}\nПозиція: ({unit.Position.X:F1}, {unit.Position.Y:F1})\nЗдоров'я: {unit.Health}"
                };

                // Позиціонування на основі координат (масштабування до розмірів canvas)
                Canvas.SetLeft(ellipse, unit.Position.X * 6);
                Canvas.SetTop(ellipse, unit.Position.Y * 6);

                canvas.Children.Add(ellipse);

                // Додавання мітки для глави клану
                if (_currentClan.Leader != null && unit == _currentClan.Leader.LeaderUnit)
                {
                    var crown = new TextBlock
                    {
                        Text = "♛",
                        FontSize = 16,
                        Foreground = Brushes.Gold,
                        ToolTip = "Глава клану"
                    };
                    Canvas.SetLeft(crown, unit.Position.X * 6 - 8);
                    Canvas.SetTop(crown, unit.Position.Y * 6 - 20);
                    canvas.Children.Add(crown);
                }
            }
        }

        private void AddLegend(Canvas canvas)
        {
            var legend = new StackPanel
            {
                Orientation = Orientation.Vertical,
                Background = Brushes.White,
                Opacity = 0.8,
                Margin = new Thickness(10),
                VerticalAlignment = VerticalAlignment.Top,
                HorizontalAlignment = HorizontalAlignment.Left
            };

            AddLegendItem(legend, Brushes.Red, "Воїни");
            AddLegendItem(legend, Brushes.Green, "Ельфи");
            AddLegendItem(legend, Brushes.Brown, "Гноми");
            AddLegendItem(legend, Brushes.Gold, "♛ - Глава клану");

            Canvas.SetLeft(legend, 10);
            Canvas.SetTop(legend, 10);
            canvas.Children.Add(legend);
        }

        private void AddLegendItem(Panel parent, Brush color, string text)
        {
            var stackPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(2)
            };

            if (text.Contains("♛"))
            {
                var crown = new TextBlock
                {
                    Text = "♛",
                    FontSize = 12,
                    Foreground = color,
                    Margin = new Thickness(0, 0, 5, 0)
                };
                stackPanel.Children.Add(crown);
            }
            else
            {
                var rectangle = new Rectangle
                {
                    Width = 12,
                    Height = 12,
                    Fill = color,
                    Stroke = Brushes.Black,
                    StrokeThickness = 1,
                    Margin = new Thickness(0, 0, 5, 0)
                };
                stackPanel.Children.Add(rectangle);
            }

            var textBlock = new TextBlock
            {
                Text = text,
                FontSize = 11,
                VerticalAlignment = VerticalAlignment.Center
            };
            stackPanel.Children.Add(textBlock);

            parent.Children.Add(stackPanel);
        }

        private void DisplayModeTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateDisplay();
        }
    }
}
