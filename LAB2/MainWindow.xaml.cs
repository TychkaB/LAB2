using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Threading.Tasks;

namespace LAB2
{
    public partial class MainWindow : Window
    {
        private ClanGenerator _clanGenerator;
        private Clan _currentClan;
        private Clan _enemyClan;
        private ClanMediator _clanMediator;
        private Random _random;
        private int _actionCount;

        // Колекції для анімаційного відображення
        private ObservableCollection<AnimatedUnit> _allyUnits = new ObservableCollection<AnimatedUnit>();
        private ObservableCollection<AnimatedUnit> _enemyUnits = new ObservableCollection<AnimatedUnit>();

        // Словники для зберігання візуальних елементів
        private Dictionary<Unit, FrameworkElement> _allyVisuals = new Dictionary<Unit, FrameworkElement>();
        private Dictionary<Unit, FrameworkElement> _enemyVisuals = new Dictionary<Unit, FrameworkElement>();

        public MainWindow()
        {
            InitializeComponent();
            _clanGenerator = new ClanGenerator();
            _clanMediator = new ClanMediator();
            _random = new Random();
            _actionCount = 0;

            LeaderInfoTextBlock.Text = "Натисніть кнопку для генерації кланів";
            ActionInfoTextBlock.Text = "Оберіть дію...";
            UpdateControlStates(false);

            // Підписка на події медіатора
            _clanMediator.OnGameEvent += OnGameEvent;
            _clanMediator.OnUnitsChanged += OnUnitsChanged;
        }

        // Допоміжний метод замість GetValueOrDefault
        private FrameworkElement GetVisualElement(Unit unit, bool isEnemy)
        {
            var dictionary = isEnemy ? _enemyVisuals : _allyVisuals;
            return dictionary.ContainsKey(unit) ? dictionary[unit] : null;
        }

        private void OnGameEvent(string message)
        {
            Dispatcher.Invoke(() =>
            {
                ActionInfoTextBlock.Text = message;
            });
        }

        private void OnUnitsChanged()
        {
            Dispatcher.Invoke(() =>
            {
                UpdateDisplay();
            });
        }

        private void UpdateControlStates(bool isClanGenerated)
        {
            MoveForwardButton.IsEnabled = isClanGenerated;
            MoveBackButton.IsEnabled = isClanGenerated;
            MoveLeftButton.IsEnabled = isClanGenerated;
            MoveRightButton.IsEnabled = isClanGenerated;
            AttackButton.IsEnabled = isClanGenerated;
            SpecialAttackButton.IsEnabled = isClanGenerated;
            DefendButton.IsEnabled = isClanGenerated;
            RetreatButton.IsEnabled = isClanGenerated;
            RegroupButton.IsEnabled = isClanGenerated;
        }

        private void GenerateClan_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string[] clanNames = { "Громові Воїни", "Лісові Ельфи", "Кам'яні Гноми", "Вогняні Лицарі", "Місячні Мисливці" };
                string[] enemyClanNames = { "Темні Магі", "Криваві Орки", "Мертві Легіони", "Тіньові Ассасини", "Дикі Звірі" };

                string randomClanName = clanNames[new Random().Next(clanNames.Length)];
                string randomEnemyName = enemyClanNames[new Random().Next(enemyClanNames.Length)];

                // Генеруємо обидва клани
                _currentClan = _clanGenerator.GenerateClan(randomClanName);
                _enemyClan = _clanGenerator.GenerateClan(randomEnemyName);

                // Розташовуємо ворогів на правій стороні карти
                PositionEnemiesOnRightSide();

                // Реєструємо загони в медіаторі
                _clanMediator.RegisterSquad("warriors", _currentClan.Warriors);
                _clanMediator.RegisterSquad("elves", _currentClan.Elves);
                _clanMediator.RegisterSquad("dwarves", _currentClan.Dwarves);
                _clanMediator.EnemyClan = _enemyClan;

                _actionCount = 0;
                UpdateDisplay();
                UpdateControlStates(true);

                ActionInfoTextBlock.Text = $"Клани згенеровані!\nНаш клан: {_currentClan.Name}\nВорожий клан: {_enemyClan.Name}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при генерації клану: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PositionEnemiesOnRightSide()
        {
            foreach (var unit in _enemyClan.GetAllUnits())
            {
                // Розташовуємо ворогів на правій стороні карти (координати X від 60 до 90, Y від 10 до 90)
                unit.Position = new Point(_random.Next(60, 90), _random.Next(10, 90));
            }
        }

        // Методи руху з анімаціями
        private void MoveForward_Click(object sender, RoutedEventArgs e)
        {
            ExecuteAction("вперед", () =>
            {
                int moveDistance = _random.Next(5, 15);
                string result = $"Наші юніти просунулися вперед на {moveDistance} одиниць\n";

                foreach (var unit in _currentClan.GetAllUnits())
                {
                    if (unit.IsAlive)
                    {
                        double newY = Math.Max(0, unit.Position.Y - moveDistance);
                        Point newPosition = new Point(unit.Position.X, newY);

                        var visualElement = GetVisualElement(unit, false);
                        UnitMovementAnimation.AnimateToTarget(unit, newPosition, visualElement);

                        result += $"{unit.Name} → ({unit.Position.X:F1}, {unit.Position.Y:F1})\n";
                    }
                }
                return result;
            });
        }

        private void MoveBack_Click(object sender, RoutedEventArgs e)
        {
            ExecuteAction("назад", () =>
            {
                int moveDistance = _random.Next(5, 15);
                string result = $"Наші юніти відступили назад на {moveDistance} одиниць\n";

                foreach (var unit in _currentClan.GetAllUnits())
                {
                    if (unit.IsAlive)
                    {
                        double newY = Math.Min(100, unit.Position.Y + moveDistance);
                        Point newPosition = new Point(unit.Position.X, newY);

                        var visualElement = GetVisualElement(unit, false);
                        UnitMovementAnimation.AnimateToTarget(unit, newPosition, visualElement);

                        result += $"{unit.Name} → ({unit.Position.X:F1}, {unit.Position.Y:F1})\n";
                    }
                }
                return result;
            });
        }

        private void MoveLeft_Click(object sender, RoutedEventArgs e)
        {
            ExecuteAction("вліво", () =>
            {
                int moveDistance = _random.Next(5, 15);
                string result = $"Наші юніти змістилися вліво на {moveDistance} одиниць\n";

                foreach (var unit in _currentClan.GetAllUnits())
                {
                    if (unit.IsAlive)
                    {
                        double newX = Math.Max(0, unit.Position.X - moveDistance);
                        Point newPosition = new Point(newX, unit.Position.Y);

                        var visualElement = GetVisualElement(unit, false);
                        UnitMovementAnimation.AnimateToTarget(unit, newPosition, visualElement);

                        result += $"{unit.Name} → ({unit.Position.X:F1}, {unit.Position.Y:F1})\n";
                    }
                }
                return result;
            });
        }

        private void MoveRight_Click(object sender, RoutedEventArgs e)
        {
            ExecuteAction("вправо", () =>
            {
                int moveDistance = _random.Next(5, 15);
                string result = $"Наші юніти змістилися вправо на {moveDistance} одиниць\n";

                foreach (var unit in _currentClan.GetAllUnits())
                {
                    if (unit.IsAlive)
                    {
                        double newX = Math.Min(100, unit.Position.X + moveDistance);
                        Point newPosition = new Point(newX, unit.Position.Y);

                        var visualElement = GetVisualElement(unit, false);
                        UnitMovementAnimation.AnimateToTarget(unit, newPosition, visualElement);

                        result += $"{unit.Name} → ({unit.Position.X:F1}, {unit.Position.Y:F1})\n";
                    }
                }
                return result;
            });
        }

        // Анімація атаки
        private void AnimateUnitAttack(Unit unit, bool isEnemy)
        {
            var visualElement = GetVisualElement(unit, isEnemy);

            if (visualElement != null)
            {
                // Анімація масштабу
                var scaleAnimation = new DoubleAnimation(1.3, TimeSpan.FromSeconds(0.1));
                scaleAnimation.AutoReverse = true;

                if (visualElement.RenderTransform is ScaleTransform scaleTransform)
                {
                    scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnimation);
                    scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnimation);
                }
            }
        }

        // Допоміжні методи для атаки з рухом
        private Point CalculateAttackPosition(Unit attacker, Unit target)
        {
            // Розраховуємо позицію для атаки (на межі радіусу атаки)
            double directionX = target.Position.X - attacker.Position.X;
            double directionY = target.Position.Y - attacker.Position.Y;
            double distance = Math.Sqrt(directionX * directionX + directionY * directionY);

            if (distance < 1) return attacker.Position; // Запобігаємо діленню на 0

            // Нормалізуємо вектор
            directionX /= distance;
            directionY /= distance;

            // Позиція для атаки (трохи далі від цілі)
            double attackDistance = Math.Max(35, distance - 5); // Не підходимо дуже близько
            return new Point(
                Math.Max(0, Math.Min(100, target.Position.X - directionX * attackDistance)),
                Math.Max(0, Math.Min(100, target.Position.Y - directionY * attackDistance))
            );
        }

        private (int damage, bool killed) ExecuteImmediateAttack(Unit attacker, Unit target)
        {
            int damage = attacker.Damage;
            target.TakeDamage(damage, attacker);

            // Анімація атаки
            var attackerVisual = GetVisualElement(attacker, false);
            UnitMovementAnimation.AnimateAttack(attacker, attackerVisual);

            UpdateUnitVisual(target, true);

            bool killed = !target.IsAlive;
            return (damage, killed);
        }

        private async Task<(int damage, bool killed)> AttackWithMovement(Unit attacker, Unit target)
        {
            var attackerVisual = GetVisualElement(attacker, false);

            if (attackerVisual != null)
            {
                // Розраховуємо позицію для атаки
                Point attackPosition = CalculateAttackPosition(attacker, target);

                // Створюємо TaskCompletionSource для очікування завершення анімації
                var tcs = new TaskCompletionSource<bool>();

                // Анімуємо рух до цілі
                Dispatcher.Invoke(() =>
                {
                    UnitMovementAnimation.AnimateToTarget(attacker, attackPosition, attackerVisual,
                        () => {
                            tcs.SetResult(true);
                        });
                });

                await tcs.Task;

                // Після завершення руху - атака
                return ExecuteImmediateAttack(attacker, target);
            }

            return (0, false);
        }

        // Справжня атака з анімаціями та рухом
        private async void Attack_Click(object sender, RoutedEventArgs e)
        {
            if (_currentClan == null || _enemyClan == null) return;

            try
            {
                _actionCount++;
                AttackButton.IsEnabled = false; // Блокуємо кнопку під час атаки

                var aliveAllies = _currentClan.GetAllUnits().Where(u => u.IsAlive).ToList();
                var aliveEnemies = _enemyClan.GetAllUnits().Where(u => u.IsAlive).ToList();

                if (!aliveEnemies.Any())
                {
                    ActionInfoTextBlock.Text = "✅ Всі вороги вже мертві! Перемога!";
                    AttackButton.IsEnabled = true;
                    return;
                }

                string result = "⚔️ АТАКА ПОЧАТА!\n\n";
                ActionInfoTextBlock.Text = result;

                int totalDamage = 0;
                int enemiesKilled = 0;
                int alliesKilled = 0;

                // Атака наших юнітів
                foreach (var attacker in aliveAllies)
                {
                    var nearestEnemy = aliveEnemies
                        .Where(enemy => enemy.IsAlive)
                        .OrderBy(enemy => attacker.GetDistanceTo(enemy))
                        .FirstOrDefault();

                    if (nearestEnemy != null)
                    {
                        if (IsUnitInRange(attacker, nearestEnemy))
                        {
                            // Безпосередня атака
                            result += $"{attacker.Name} ⚔️ атакує {nearestEnemy.Name}\n";
                            ActionInfoTextBlock.Text = result;

                            var attackResult = ExecuteImmediateAttack(attacker, nearestEnemy);
                            totalDamage += attackResult.damage;
                            if (attackResult.killed) enemiesKilled++;
                        }
                        else
                        {
                            // Рух + атака
                            result += $"{attacker.Name} 🏃 рухається до {nearestEnemy.Name}\n";
                            ActionInfoTextBlock.Text = result;

                            var attackResult = await AttackWithMovement(attacker, nearestEnemy);
                            totalDamage += attackResult.damage;
                            if (attackResult.killed) enemiesKilled++;
                        }
                        await Task.Delay(200); // Невелика пауза між атаками
                    }
                }

                // Контратака ворогів
                result += "\n🛡 Контратака ворогів:\n";
                ActionInfoTextBlock.Text = result;

                foreach (var enemyAttacker in aliveEnemies.Where(enemy => enemy.IsAlive))
                {
                    var nearestAlly = aliveAllies
                        .Where(ally => ally.IsAlive)
                        .OrderBy(ally => enemyAttacker.GetDistanceTo(ally))
                        .FirstOrDefault();

                    if (nearestAlly != null && IsUnitInRange(enemyAttacker, nearestAlly))
                    {
                        // Анімація атаки ворога
                        AnimateUnitAttack(enemyAttacker, true);

                        int damage = enemyAttacker.Damage;
                        nearestAlly.TakeDamage(damage, enemyAttacker);

                        // Оновлюємо відображення нашого юніта
                        UpdateUnitVisual(nearestAlly, false);

                        if (!nearestAlly.IsAlive)
                        {
                            alliesKilled++;
                            result += $"{enemyAttacker.Name} 💀 вбив {nearestAlly.Name}\n";
                        }
                        else
                        {
                            result += $"{enemyAttacker.Name} 💀 атакував {nearestAlly.Name} (-{damage} HP)\n";
                        }
                        ActionInfoTextBlock.Text = result;
                    }
                    await Task.Delay(150); // Пауза між контратаками
                }

                result += $"\n📊 Підсумок: нанесено {totalDamage} шкоди, вбито {enemiesKilled} ворогів, втрачено {alliesKilled} юнітів";
                ActionInfoTextBlock.Text = result;

                // Перевіряємо перемогу/поразку
                CheckBattleResult();
                UpdateDisplay();
            }
            catch (Exception ex)
            {
                ActionInfoTextBlock.Text = $"[ПОМИЛКА] Атака: {ex.Message}";
            }
            finally
            {
                AttackButton.IsEnabled = true; // Розблоковуємо кнопку
            }
        }

        private void SpecialAttack_Click(object sender, RoutedEventArgs e)
        {
            ExecuteAction("спеціальна атака", () =>
            {
                if (_currentClan.Leader?.LeaderUnit != null && _currentClan.Leader.LeaderUnit.IsAlive)
                {
                    var aliveEnemies = _enemyClan.GetAllUnits().Where(u => u.IsAlive).ToList();
                    if (!aliveEnemies.Any())
                    {
                        return "✅ Всі вороги вже мертві!";
                    }

                    var leader = _currentClan.Leader.LeaderUnit;
                    string result = $"👑 Лідер {leader.Name} проводить спеціальну атаку!\n";

                    // Анімація для лідера
                    AnimateUnitAttack(leader, false);

                    // Лідер атакує кількох ворогів одночасно
                    var targets = aliveEnemies.OrderBy(x => _random.Next()).Take(3).ToList();
                    int totalDamage = 0;
                    int enemiesKilled = 0;

                    foreach (var target in targets)
                    {
                        if (target.IsAlive && IsUnitInRange(leader, target))
                        {
                            int damage = leader.Damage * 2; // Подвійний урон для спецатаки
                            target.TakeDamage(damage, leader);
                            totalDamage += damage;

                            // Оновлюємо відображення ворога
                            UpdateUnitVisual(target, true);

                            if (!target.IsAlive)
                            {
                                enemiesKilled++;
                                result += $"⚡ Вбив {target.Name} спеціальною атакою!\n";
                            }
                            else
                            {
                                result += $"⚡ Атакував {target.Name} (-{damage} HP)\n";
                            }
                        }
                    }

                    result += $"\n📊 Загалом: {enemiesKilled} вбито, {totalDamage} шкоди";
                    return result;
                }
                return "❌ Лідер не знайдений або мертвий для спеціальної атаки";
            });
        }

        // Стратегічні методи
        private void Defend_Click(object sender, RoutedEventArgs e)
        {
            ExecuteAction("оборона", () =>
            {
                int healedCount = 0;
                foreach (var unit in _currentClan.GetAllUnits())
                {
                    if (unit.IsAlive)
                    {
                        int healAmount = _random.Next(5, 15);
                        unit.Health = Math.Min(unit.Health + healAmount, GetMaxHealth(unit));
                        healedCount++;

                        // Оновлюємо відображення здоров'я
                        UpdateUnitVisual(unit, false);
                    }
                }
                return $"🛡 Наші юніти переходять в оборону! Здоров'я покращено для {healedCount} юнітів.";
            });
        }

        private void Retreat_Click(object sender, RoutedEventArgs e)
        {
            ExecuteAction("відступ", () =>
            {
                int retreatedCount = 0;
                // Відступ до лівої частини карти
                foreach (var unit in _currentClan.GetAllUnits())
                {
                    if (unit.IsAlive)
                    {
                        Point newPosition = new Point(_random.Next(0, 30), _random.Next(0, 100));
                        var visualElement = GetVisualElement(unit, false);
                        UnitMovementAnimation.AnimateToTarget(unit, newPosition, visualElement);
                        retreatedCount++;
                    }
                }
                return $"🏃 Наші юніти відступають! Позиції змінені для {retreatedCount} юнітів.";
            });
        }

        private void Regroup_Click(object sender, RoutedEventArgs e)
        {
            ExecuteAction("перегрупування", () =>
            {
                if (_currentClan.Leader?.LeaderUnit != null && _currentClan.Leader.LeaderUnit.IsAlive)
                {
                    var leaderPos = _currentClan.Leader.LeaderUnit.Position;
                    int regroupedCount = 0;
                    foreach (var unit in _currentClan.GetAllUnits())
                    {
                        if (unit.IsAlive && unit != _currentClan.Leader.LeaderUnit)
                        {
                            Point newPosition = new Point(
                                Math.Max(0, Math.Min(100, leaderPos.X + _random.Next(-10, 10))),
                                Math.Max(0, Math.Min(100, leaderPos.Y + _random.Next(-10, 10)))
                            );

                            var visualElement = GetVisualElement(unit, false);
                            UnitMovementAnimation.AnimateToTarget(unit, newPosition, visualElement);
                            regroupedCount++;
                        }
                    }
                    return $"🔄 Наші юніти перегруповуються навколо лідера! Перегруповано {regroupedCount} юнітів.";
                }
                return "❌ Лідер не знайдений або мертвий для перегрупування";
            });
        }

        private void ExecuteAction(string actionName, Func<string> action)
        {
            if (_currentClan == null || _enemyClan == null) return;

            try
            {
                _actionCount++;
                string result = action();
                ActionInfoTextBlock.Text = $"[Дія #{_actionCount}] {actionName.ToUpper()}:\n{result}";

                // Оновлюємо відображення
                UpdateDisplay();

                // Перевіряємо перемогу/поразку
                CheckBattleResult();
            }
            catch (Exception ex)
            {
                ActionInfoTextBlock.Text = $"[ПОМИЛКА] {actionName}: {ex.Message}";
            }
        }

        private void CheckBattleResult()
        {
            var aliveAllies = _currentClan.GetAllUnits().Count(u => u.IsAlive);
            var aliveEnemies = _enemyClan.GetAllUnits().Count(u => u.IsAlive);

            if (aliveAllies == 0 && aliveEnemies == 0)
            {
                ActionInfoTextBlock.Text += "\n\n⚔️ НІЧИЯ! Всі юніти мертві.";
            }
            else if (aliveAllies == 0)
            {
                ActionInfoTextBlock.Text += $"\n\n💀 ПОРАЗКА! Наш клан знищений. Залишилось ворогів: {aliveEnemies}";
            }
            else if (aliveEnemies == 0)
            {
                ActionInfoTextBlock.Text += $"\n\n🎉 ПЕРЕМОГА! Ворожий клан знищений. Залишилось наших: {aliveAllies}";
            }
        }

        // Допоміжні методи
        private bool IsUnitInRange(Unit attacker, Unit target)
        {
            double distance = attacker.GetDistanceTo(target);
            return distance <= 40; // Радіус атаки 40 одиниць
        }

        private int GetMaxHealth(Unit unit)
        {
            if (unit is Warrior) return 100;
            if (unit is Elf) return 80;
            if (unit is Dwarf) return 120;
            return 100;
        }

        private void UpdateDisplay()
        {
            if (_currentClan == null || _enemyClan == null) return;

            try
            {
                TextDisplayPanel.Children.Clear();
                StatsDisplayPanel.Children.Clear();

                LeaderInfoTextBlock.Text = _currentClan.Leader?.GetLeaderInfo() ?? "Глава не обраний";

                switch (DisplayModeTabControl.SelectedIndex)
                {
                    case 0: DisplayTextInfo(); break;
                    case 1: UpdateAnimatedView(); break;
                    case 2: DisplayStatsInfo(); break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при оновленні відображення: {ex.Message}", "Помилка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateAnimatedView()
        {
            if (_currentClan == null || _enemyClan == null) return;

            // Очищаємо Canvas
            GameCanvas.Children.Clear();
            _allyVisuals.Clear();
            _enemyVisuals.Clear();

            // Додаємо наших юнітів
            foreach (var unit in _currentClan.GetAllUnits())
            {
                AddUnitToCanvas(unit, false);
            }

            // Додаємо ворожих юнітів
            foreach (var unit in _enemyClan.GetAllUnits())
            {
                AddUnitToCanvas(unit, true);
            }

            // Оновлюємо заголовок
            BattleTitle.Text = $"БИТВА: {_currentClan.Name} vs {_enemyClan.Name}";
        }

        private void AddUnitToCanvas(Unit unit, bool isEnemy)
        {
            var unitVisual = CreateUnitVisual(unit, isEnemy);
            GameCanvas.Children.Add(unitVisual);

            if (isEnemy)
            {
                _enemyVisuals[unit] = unitVisual;
            }
            else
            {
                _allyVisuals[unit] = unitVisual;
            }
        }

        private FrameworkElement CreateUnitVisual(Unit unit, bool isEnemy)
        {
            var stackPanel = new StackPanel();

            // Основний елемент юніта
            var ellipse = new Ellipse
            {
                Width = unit.IsAlive ? 16 : 10,
                Height = unit.IsAlive ? 16 : 10,
                Stroke = Brushes.Black,
                StrokeThickness = unit.IsAlive ? 1.5 : 1,
                RenderTransform = new ScaleTransform()
            };

            // Визначаємо колір за типом юніта
            if (unit is Warrior)
                ellipse.Fill = isEnemy ? Brushes.DarkRed : Brushes.Blue;
            else if (unit is Elf)
                ellipse.Fill = isEnemy ? Brushes.Red : Brushes.Green;
            else if (unit is Dwarf)
                ellipse.Fill = isEnemy ? Brushes.IndianRed : Brushes.DarkBlue;

            if (!unit.IsAlive)
            {
                ellipse.Fill = Brushes.Gray;
                ellipse.Stroke = Brushes.DarkGray;
            }

            stackPanel.Children.Add(ellipse);

            // Індикатор здоров'я (тільки для живих)
            if (unit.IsAlive)
            {
                var healthColor = unit.Health > 50 ? Brushes.Green : unit.Health > 25 ? Brushes.Orange : Brushes.Red;
                var healthIndicator = new Ellipse
                {
                    Width = 6,
                    Height = 6,
                    Fill = healthColor,
                    Stroke = Brushes.Black,
                    StrokeThickness = 0.5,
                    Margin = new Thickness(4, -8, 0, 0)
                };
                stackPanel.Children.Add(healthIndicator);
            }

            // Корона для лідера (тільки для наших живих лідерів)
            if (!isEnemy && _currentClan.Leader?.LeaderUnit == unit && unit.IsAlive)
            {
                var crown = new TextBlock
                {
                    Text = "♛",
                    FontSize = 20,
                    Foreground = Brushes.Gold,
                    FontWeight = FontWeights.Bold,
                    Margin = new Thickness(-10, -35, 0, 0)
                };
                stackPanel.Children.Add(crown);
            }

            // Ім'я юніта
            var nameLabel = new TextBlock
            {
                Text = unit.Name.Substring(0, 2),
                FontSize = 7,
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold,
                Background = Brushes.Black,
                Padding = new Thickness(2, 0, 2, 0),
                Margin = new Thickness(-8, -5, 0, 0)
            };
            stackPanel.Children.Add(nameLabel);

            // Позиціонуємо на Canvas
            Canvas.SetLeft(stackPanel, unit.Position.X * 8 - 8);
            Canvas.SetTop(stackPanel, unit.Position.Y * 6 - 8);

            return stackPanel;
        }

        private void UpdateUnitVisual(Unit unit, bool isEnemy)
        {
            var visualElement = GetVisualElement(unit, isEnemy);

            if (visualElement is StackPanel stackPanel)
            {
                // Оновлюємо позицію
                Canvas.SetLeft(stackPanel, unit.Position.X * 8 - 8);
                Canvas.SetTop(stackPanel, unit.Position.Y * 6 - 8);

                // Оновлюємо стан (живий/мертвий)
                var ellipse = stackPanel.Children[0] as Ellipse;
                if (ellipse != null)
                {
                    ellipse.Width = unit.IsAlive ? 16 : 10;
                    ellipse.Height = unit.IsAlive ? 16 : 10;
                    ellipse.StrokeThickness = unit.IsAlive ? 1.5 : 1;

                    if (!unit.IsAlive)
                    {
                        ellipse.Fill = Brushes.Gray;
                        ellipse.Stroke = Brushes.DarkGray;
                    }

                    // Оновлюємо індикатор здоров'я
                    if (stackPanel.Children.Count > 1 && stackPanel.Children[1] is Ellipse healthIndicator)
                    {
                        var healthColor = unit.Health > 50 ? Brushes.Green : unit.Health > 25 ? Brushes.Orange : Brushes.Red;
                        healthIndicator.Fill = healthColor;
                        healthIndicator.Visibility = unit.IsAlive ? Visibility.Visible : Visibility.Collapsed;
                    }
                }
            }
        }

        private void DisplayTextInfo()
        {
            var border = new Border
            {
                Background = Brushes.White,
                BorderBrush = Brushes.LightGray,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(5),
                Padding = new Thickness(15),
                Margin = new Thickness(5)
            };

            var textBlock = new TextBlock
            {
                TextWrapping = TextWrapping.Wrap,
                FontFamily = new FontFamily("Courier New"),
                FontSize = 12,
                Margin = new Thickness(5)
            };

            // Заголовок
            textBlock.Inlines.Add(new Run($"=== НАШ КЛАН: {_currentClan.Name} ===\n")
            {
                FontWeight = FontWeights.Bold,
                FontSize = 16,
                Foreground = Brushes.DarkBlue
            });
            textBlock.Inlines.Add(new Run($"Загальна кількість юнітів: {_currentClan.TotalUnits} | Живих: {_currentClan.AliveUnits}\n")
            {
                FontWeight = FontWeights.Bold
            });

            textBlock.Inlines.Add(new Run($"\n=== ВОРОЖИЙ КЛАН: {_enemyClan.Name} ===\n")
            {
                FontWeight = FontWeights.Bold,
                FontSize = 16,
                Foreground = Brushes.DarkRed
            });
            textBlock.Inlines.Add(new Run($"Загальна кількість юнітів: {_enemyClan.TotalUnits} | Живих: {_enemyClan.AliveUnits}\n")
            {
                FontWeight = FontWeights.Bold
            });

            textBlock.Inlines.Add(new Run($"\nКількість виконаних дій: {_actionCount}\n\n"));

            // Наші юніти
            textBlock.Inlines.Add(new Run($"--- НАШІ ЮНІТИ ---\n")
            {
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.DarkGreen
            });
            DisplayUnitTypeInfo(textBlock, "⚔️ ВОЇНИ", _currentClan.Warriors, Brushes.Blue);
            DisplayUnitTypeInfo(textBlock, "🏹 ЕЛЬФИ", _currentClan.Elves, Brushes.Green);
            DisplayUnitTypeInfo(textBlock, "⛏️ ГНОМИ", _currentClan.Dwarves, Brushes.Brown);

            // Ворожі юніти
            textBlock.Inlines.Add(new Run($"--- ВОРОЖІ ЮНІТИ ---\n")
            {
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.DarkRed
            });
            DisplayUnitTypeInfo(textBlock, "⚔️ ВОЇНИ", _enemyClan.Warriors, Brushes.DarkRed);
            DisplayUnitTypeInfo(textBlock, "🏹 ЕЛЬФИ", _enemyClan.Elves, Brushes.DarkOrange);
            DisplayUnitTypeInfo(textBlock, "⛏️ ГНОМИ", _enemyClan.Dwarves, Brushes.SaddleBrown);

            border.Child = textBlock;
            TextDisplayPanel.Children.Add(border);
        }

        private void DisplayUnitTypeInfo(TextBlock textBlock, string title, List<Unit> units, Brush color)
        {
            textBlock.Inlines.Add(new Run($"{title} ({units.Count})\n")
            {
                Foreground = color,
                FontWeight = FontWeights.Bold,
                FontSize = 14
            });

            for (int i = 0; i < units.Count; i++)
            {
                var unit = units[i];
                var healthColor = unit.Health > 50 ? Brushes.Green : unit.Health > 25 ? Brushes.Orange : Brushes.Red;
                var status = unit.IsAlive ? "🟢" : "💀";

                var info = $"{i + 1}. {status} {unit.Name} | Зброя: {unit.Weapon} | Здоров'я: ";
                textBlock.Inlines.Add(new Run(info));
                textBlock.Inlines.Add(new Run($"{unit.Health}") { Foreground = healthColor });
                textBlock.Inlines.Add(new Run($" | Урон: {unit.Damage} | Позиція: ({unit.Position.X:F1}, {unit.Position.Y:F1})"));

                if (_currentClan.Leader != null && unit == _currentClan.Leader.LeaderUnit)
                    textBlock.Inlines.Add(new Run(" 👑 ГЛАВА КЛАНУ") { Foreground = Brushes.Gold, FontWeight = FontWeights.Bold });

                textBlock.Inlines.Add(new Run("\n"));
            }
            textBlock.Inlines.Add(new Run("\n"));
        }

        private void DisplayStatsInfo()
        {
            var statsPanel = new StackPanel { Margin = new Thickness(10) };

            // Статистика бою
            var battleStats = new GroupBox
            {
                Header = "⚔️ Статистика бою",
                Margin = new Thickness(5),
                Padding = new Thickness(10),
                BorderBrush = Brushes.Gray
            };
            var battleStack = new StackPanel();

            battleStack.Children.Add(CreateStatRow("Наш клан:", _currentClan.Name));
            battleStack.Children.Add(CreateStatRow("Ворожий клан:", _enemyClan.Name));
            battleStack.Children.Add(CreateStatRow("Наші живі юніти:", $"{_currentClan.AliveUnits}/{_currentClan.TotalUnits}"));
            battleStack.Children.Add(CreateStatRow("Ворожі живі юніти:", $"{_enemyClan.AliveUnits}/{_enemyClan.TotalUnits}"));
            battleStack.Children.Add(CreateStatRow("Кількість дій:", _actionCount.ToString()));

            // Визначаємо переможця
            string battleStatus = "Бій триває";
            if (_currentClan.AliveUnits == 0 && _enemyClan.AliveUnits == 0)
                battleStatus = "⚔️ Нічия";
            else if (_currentClan.AliveUnits == 0)
                battleStatus = "💀 Поразка";
            else if (_enemyClan.AliveUnits == 0)
                battleStatus = "🎉 Перемога";

            battleStack.Children.Add(CreateStatRow("Статус бою:", battleStatus));

            battleStats.Content = battleStack;
            statsPanel.Children.Add(battleStats);

            StatsDisplayPanel.Children.Add(statsPanel);
        }

        private StackPanel CreateStatRow(string label, string value)
        {
            var stack = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(2) };
            stack.Children.Add(new TextBlock { Text = label, FontWeight = FontWeights.Bold, Width = 200 });
            stack.Children.Add(new TextBlock { Text = value, Foreground = Brushes.DarkBlue });
            return stack;
        }

        private void DisplayModeTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateDisplay();
        }
    }
}