using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace LAB2
{
    public interface IClanMediator
    {
        void SendCommand(Command command, string squadType);
        void RegisterSquad(string squadType, List<Unit> units);
        event Action<string> OnGameEvent;
        event Action OnUnitsChanged;
        Clan EnemyClan { get; set; }
        void ForceUpdate();
        string GetBattleStatus();
    }

    public class ClanMediator : IClanMediator
    {
        private Dictionary<string, List<Unit>> _squads = new Dictionary<string, List<Unit>>();
        private CommandHandler _commandHandler;
        private Random _random = new Random();

        public event Action<string> OnGameEvent;
        public event Action OnUnitsChanged;
        public Clan EnemyClan { get; set; }

        public ClanMediator()
        {
            SetupCommandHandlers();
        }

        private void SetupCommandHandlers()
        {
            var warriorHandler = new WarriorHandler();
            var elfHandler = new ElfHandler();
            var dwarfHandler = new DwarfHandler();

            warriorHandler.SetNext(elfHandler).SetNext(dwarfHandler);
            _commandHandler = warriorHandler;
        }

        public void RegisterSquad(string squadType, List<Unit> units)
        {
            _squads[squadType] = units;
            OnGameEvent?.Invoke($"✅ Зареєстровано загін {squadType}: {units.Count} юнітів");
        }

        public void SendCommand(Command command, string squadType)
        {
            OnGameEvent?.Invoke($"\n🎯 КОМАНДА: {command.Type.ToUpper()} для {squadType.ToUpper()}");

            // Автоматично генеруємо цілі, якщо вони не вказані
            Command enhancedCommand = EnhanceCommandWithTargets(command, squadType);

            List<Unit> targetUnits = GetUnitsForSquad(squadType);

            if (targetUnits.Any())
            {
                _commandHandler.HandleCommand(enhancedCommand, targetUnits);
                OnGameEvent?.Invoke($"✅ Команду виконано для {targetUnits.Count} юнітів");
            }
            else
            {
                OnGameEvent?.Invoke("❌ Немає живих юнітів для виконання команди");
            }

            // Сповіщаємо про зміни
            OnUnitsChanged?.Invoke();
        }

        private List<Unit> GetUnitsForSquad(string squadType)
        {
            if (squadType == "all")
            {
                return _squads.Values.SelectMany(units => units).Where(u => u.IsAlive).ToList();
            }
            else if (_squads.ContainsKey(squadType))
            {
                return _squads[squadType].Where(u => u.IsAlive).ToList();
            }
            return new List<Unit>();
        }

        private Command EnhanceCommandWithTargets(Command originalCommand, string squadType)
        {
            if (originalCommand.Type == "битися" && (!originalCommand.AttackTargets.Any() || EnemyClan != null))
            {
                var enemyUnits = EnemyClan?.GetAllUnits().Where(u => u.IsAlive).ToList() ?? new List<Unit>();
                if (enemyUnits.Any())
                {
                    var attackTargets = enemyUnits.OrderBy(x => _random.Next()).Take(5).ToList();
                    OnGameEvent?.Invoke($"🎯 Згенеровано {attackTargets.Count} цілей для атаки");
                    return new Command(originalCommand.Type, originalCommand.TargetSquad, originalCommand.TargetPosition, attackTargets);
                }
                else
                {
                    OnGameEvent?.Invoke("✅ Всі вороги вже мертві!");
                }
            }
            else if ((originalCommand.Type == "вперед" || originalCommand.Type == "назад") &&
                     (originalCommand.TargetPosition.X < 0 || originalCommand.TargetPosition.Y < 0))
            {
                Point target;
                if (originalCommand.Type == "вперед")
                {
                    // Рухаємося до ворогів
                    target = GetAverageEnemyPosition();
                    if (target.X < 0) target = new Point(180, 50); // Запасна ціль
                }
                else
                {
                    // Відступаємо до безпечної зони
                    target = new Point(_random.Next(0, 50), _random.Next(0, 100));
                }

                OnGameEvent?.Invoke($"🗺 Встановлено ціль для руху: ({target.X:F0}, {target.Y:F0})");
                return new Command(originalCommand.Type, originalCommand.TargetSquad, target, originalCommand.AttackTargets);
            }

            return originalCommand;
        }

        private Point GetAverageEnemyPosition()
        {
            var aliveEnemies = EnemyClan?.GetAllUnits().Where(u => u.IsAlive).ToList();
            if (aliveEnemies != null && aliveEnemies.Any())
            {
                double avgX = aliveEnemies.Average(u => u.Position.X);
                double avgY = aliveEnemies.Average(u => u.Position.Y);
                return new Point(avgX, avgY);
            }
            return new Point(-1, -1);
        }

        // Метод для примусового оновлення
        public void ForceUpdate()
        {
            OnUnitsChanged?.Invoke();
        }

        // Метод для отримання статистики
        public string GetBattleStatus()
        {
            if (_squads.Count == 0 || EnemyClan == null)
                return "Гра не розпочата";

            int aliveAllies = _squads.Values.SelectMany(units => units).Count(u => u.IsAlive);
            int aliveEnemies = EnemyClan.GetAllUnits().Count(u => u.IsAlive);

            return $"Наші: {aliveAllies} | Вороги: {aliveEnemies}";
        }
    }
}