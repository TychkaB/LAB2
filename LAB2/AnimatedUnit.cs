using System.Windows.Media;

namespace LAB2
{
    public class AnimatedUnit
    {
        public Unit Unit { get; set; }
        public bool IsEnemy { get; set; }
        public Color Color { get; set; }
        public Color OriginalColor { get; set; }
        public Brush HealthColor { get; set; }
        public string ShortName { get; set; }
        public bool IsLeader { get; set; }

        // Координати для анімації
        public double TargetX => Unit.Position.X * 8 - 8;
        public double TargetY => Unit.Position.Y * 6 - 8;
        public double HealthIndicatorX => Unit.Position.X * 8 + 4;
        public double HealthIndicatorY => Unit.Position.Y * 6 - 8;
        public double CrownX => Unit.Position.X * 8 - 10;
        public double CrownY => Unit.Position.Y * 6 - 35;
        public double NameX => Unit.Position.X * 8 - 8;
        public double NameY => Unit.Position.Y * 6 - 5;

        // Властивості для анімацій
        public bool IsAnimating { get; set; }
        public bool IsAttacking { get; set; }
        public System.Windows.Visibility IsLeaderVisibility =>
            IsLeader && Unit.IsAlive ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;

        public AnimatedUnit(Unit unit, bool isEnemy = false, bool isLeader = false)
        {
            Unit = unit;
            IsEnemy = isEnemy;
            IsLeader = isLeader;

            // Визначаємо колір за типом юніта
            if (unit is Warrior)
                Color = isEnemy ? Colors.DarkRed : Colors.Blue;
            else if (unit is Elf)
                Color = isEnemy ? Colors.Red : Colors.Green;
            else if (unit is Dwarf)
                Color = isEnemy ? Colors.IndianRed : Colors.DarkBlue;

            OriginalColor = Color;

            // Визначаємо колір здоров'я
            UpdateHealthColor();

            // Скорочена назва
            ShortName = unit.Name.Substring(0, 2);
        }

        public void UpdateHealthColor()
        {
            HealthColor = Unit.Health > 50 ? Brushes.Green : Unit.Health > 25 ? Brushes.Orange : Brushes.Red;
        }

        public void StartMoveAnimation()
        {
            IsAnimating = true;
            // Анімація запуститься автоматично через DataTrigger
        }

        public void StartAttackAnimation()
        {
            IsAttacking = true;
            // Анімація запуститься автоматично через DataTrigger
        }

        public void ResetAnimations()
        {
            IsAnimating = false;
            IsAttacking = false;
        }
    }
}