using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
namespace LAB2
{


    // Базовий клас для всіх юнітів
    public abstract class Unit
    {
        public string Name { get; set; }
        public string Weapon { get; set; }
        public string MovementType { get; set; }
        public int Health { get; set; }
        public int Damage { get; set; }
        public Point Position { get; set; }
        public bool IsAlive { get; set; } = true;

        public abstract Unit Clone();

        public virtual string GetInfo()
        {
            return $"{Name} | Зброя: {Weapon} | Рух: {MovementType} | Здоров'я: {Health} | Урон: {Damage} | Позиція: ({Position.X:F1}, {Position.Y:F1})";
        }

        // Новий метод для виконання команд
        public virtual void ExecuteCommand(Command command)
        {
            if (!IsAlive) return;

            switch (command.Type.ToLower())
            {
                case "вперед":
                    MoveToTarget(command.TargetPosition);
                    break;
                case "назад":
                    RetreatFromTarget(command.TargetPosition);
                    break;
                case "битися":
                    AttackTargets(command.AttackTargets);
                    break;
                case "оборона":
                    Defend();
                    break;
                case "відступ":
                    Retreat();
                    break;
                default:
                    Console.WriteLine($"{Name} не розпізнав команду: {command.Type}");
                    break;
            }
        }

        protected virtual void MoveToTarget(Point target)
        {
            if (target.X < 0 || target.Y < 0)
            {
                // Якщо ціль не вказана - рухаємося вперед по осі X
                double newX = Position.X + 15;
                if (newX > 200) newX = 200;
                Position = new Point(newX, Position.Y);
                Console.WriteLine($"{Name} рухається вперед до позиції ({Position.X:F1}, {Position.Y:F1})");
            }
            else
            {
                // Рухаємося до конкретної цілі
                double dx = target.X - Position.X;
                double dy = target.Y - Position.Y;
                double distance = Math.Sqrt(dx * dx + dy * dy);

                if (distance > 5) // Мінімальна дистанція для руху
                {
                    // Рухаємося на 10% відстані до цілі
                    double moveDistance = Math.Min(15, distance * 0.3);
                    Position = new Point(
                        Position.X + (dx / distance) * moveDistance,
                        Position.Y + (dy / distance) * moveDistance
                    );
                    Console.WriteLine($"{Name} рухається до цілі ({target.X:F1}, {target.Y:F1}). Нова позиція: ({Position.X:F1}, {Position.Y:F1})");
                }
                else
                {
                    Console.WriteLine($"{Name} вже досяг цілі!");
                }
            }
        }

        protected virtual void RetreatFromTarget(Point target)
        {
            if (target.X < 0 || target.Y < 0)
            {
                // Якщо ціль не вказана - відступаємо назад по осі X
                double newX = Position.X - 15;
                if (newX < 0) newX = 0;
                Position = new Point(newX, Position.Y);
                Console.WriteLine($"{Name} відступає до позиції ({Position.X:F1}, {Position.Y:F1})");
            }
            else
            {
                // Відступаємо від цілі
                double dx = Position.X - target.X;
                double dy = Position.Y - target.Y;
                double distance = Math.Sqrt(dx * dx + dy * dy);

                if (distance > 0)
                {
                    // Відступаємо на 15 одиниць від цілі
                    Position = new Point(
                        Position.X + (dx / distance) * 15,
                        Position.Y + (dy / distance) * 15
                    );

                    // Обмежуємо межі карти
                    if (Position.X < 0) Position = new Point(0, Position.Y);
                    if (Position.X > 200) Position = new Point(200, Position.Y);
                    if (Position.Y < 0) Position = new Point(Position.X, 0);
                    if (Position.Y > 100) Position = new Point(Position.X, 100);

                    Console.WriteLine($"{Name} відступає від цілі ({target.X:F1}, {target.Y:F1}). Нова позиція: ({Position.X:F1}, {Position.Y:F1})");
                }
            }
        }

        protected virtual void AttackTargets(List<Unit> targets)
        {
            if (targets == null || targets.Count == 0)
            {
                Console.WriteLine($"{Name} атакує зброєю {Weapon} в повітря!");
                return;
            }

            bool attacked = false;
            foreach (var target in targets)
            {
                if (target.IsAlive && IsInRange(target))
                {
                    target.TakeDamage(Damage, this);
                    attacked = true;
                }
                else if (target.IsAlive)
                {
                    Console.WriteLine($"{Name} не може дістатися до {target.Name} - ціль занадто далеко! Дистанція: {GetDistanceTo(target):F1}");
                }
            }

            if (!attacked)
            {
                Console.WriteLine($"{Name} не знайшов цілей в радіусі атаки!");
            }
        }

        // Змінюємо protected на public для доступу зовні
        public virtual bool IsInRange(Unit target)
        {
            double distance = GetDistanceTo(target);
            return distance <= 40; // Радіус атаки 40 одиниць
        }

        public double GetDistanceTo(Unit target)
        {
            double dx = target.Position.X - Position.X;
            double dy = target.Position.Y - Position.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        public virtual void TakeDamage(int damage, Unit attacker)
        {
            Health -= damage;
            if (Health <= 0)
            {
                Health = 0;
                IsAlive = false;
                Console.WriteLine($"💀 {Name} помер від атаки {attacker.Name}!");
            }
            else
            {
                Console.WriteLine($"{Name} отримав {damage} шкоди від {attacker.Name}. Залишилось здоров'я: {Health}");
            }
        }

        // Додаткові методи для команд
        protected virtual void Defend()
        {
            // Лікування при обороні
            int healAmount = 10;
            Health += healAmount;
            Console.WriteLine($"{Name} переходить в оборону! Здоров'я +{healAmount} (тепер: {Health})");
        }

        protected virtual void Retreat()
        {
            // Швидкий відступ
            Position = new Point(Math.Max(0, Position.X - 25), Position.Y);
            Console.WriteLine($"{Name} відступає! Нова позиція: ({Position.X:F1}, {Position.Y:F1})");
        }
    }

    // Конкретні класи юнітів
    public class Warrior : Unit
    {
        public Warrior()
        {
            Name = "Воїн";
            Weapon = "Меч";
            MovementType = "Пішки";
            Health = 100;
            Damage = 25;
        }

        public override Unit Clone()
        {
            return new Warrior()
            {
                Name = this.Name,
                Weapon = this.Weapon,
                MovementType = this.MovementType,
                Health = this.Health,
                Damage = this.Damage,
                Position = this.Position,
                IsAlive = this.IsAlive
            };
        }

        public override void ExecuteCommand(Command command)
        {
            if (!IsAlive) return;

            Console.WriteLine($"⚔ Воїн {Name} виконує команду: {command.Type}");
            base.ExecuteCommand(command);
        }
    }

    public class Elf : Unit
    {
        public Elf()
        {
            Name = "Ельф";
            Weapon = "Лук";
            MovementType = "Стрибками";
            Health = 80;
            Damage = 30;
        }

        public override Unit Clone()
        {
            return new Elf()
            {
                Name = this.Name,
                Weapon = this.Weapon,
                MovementType = this.MovementType,
                Health = this.Health,
                Damage = this.Damage,
                Position = this.Position,
                IsAlive = this.IsAlive
            };
        }

        public override void ExecuteCommand(Command command)
        {
            if (!IsAlive) return;

            Console.WriteLine($"🏹 Ельф {Name} виконує команду: {command.Type}");
            base.ExecuteCommand(command);
        }
    }

    public class Dwarf : Unit
    {
        public Dwarf()
        {
            Name = "Гном";
            Weapon = "Сокира";
            MovementType = "Повільно";
            Health = 120;
            Damage = 35;
        }

        public override Unit Clone()
        {
            return new Dwarf()
            {
                Name = this.Name,
                Weapon = this.Weapon,
                MovementType = this.MovementType,
                Health = this.Health,
                Damage = this.Damage,
                Position = this.Position,
                IsAlive = this.IsAlive
            };
        }

        public override void ExecuteCommand(Command command)
        {
            if (!IsAlive) return;

            Console.WriteLine($"⛏ Гном {Name} виконує команду: {command.Type}");
            base.ExecuteCommand(command);
        }
    }
    public class Clan
    {
        public string Name { get; set; }
        public List<Unit> Warriors { get; set; } = new List<Unit>();
        public List<Unit> Elves { get; set; } = new List<Unit>();
        public List<Unit> Dwarves { get; set; } = new List<Unit>();
        public ClanLeader Leader { get; set; }

        public List<Unit> GetAllUnits()
        {
            var allUnits = new List<Unit>();
            allUnits.AddRange(Warriors);
            allUnits.AddRange(Elves);
            allUnits.AddRange(Dwarves);
            return allUnits;
        }

        public int TotalUnits => Warriors.Count + Elves.Count + Dwarves.Count;

        public int AliveUnits => GetAllUnits().Count(u => u.IsAlive);
    }
}
