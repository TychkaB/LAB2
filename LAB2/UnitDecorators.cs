using System;

namespace LAB2
{
    // Базовий декоратор
    public abstract class UnitDecorator : Unit
    {
        protected Unit _unit;

        protected UnitDecorator(Unit unit)
        {
            _unit = unit;
            // Копіюємо базові властивості
            Name = unit.Name;
            Weapon = unit.Weapon;
            MovementType = unit.MovementType;
            Health = unit.Health;
            Damage = unit.Damage;
            Position = unit.Position;
            IsAlive = unit.IsAlive;
        }

        public override string GetInfo()
        {
            return _unit.GetInfo();
        }

        public override Unit Clone()
        {
            var clonedUnit = _unit.Clone();
            return CreateDecoratedUnit(clonedUnit);
        }

        protected abstract Unit CreateDecoratedUnit(Unit unit);

        public override void ExecuteCommand(Command command)
        {
            _unit.ExecuteCommand(command);
        }

        public override void TakeDamage(int damage, Unit attacker)
        {
            _unit.TakeDamage(damage, attacker);
        }
    }

    // Конкретні декоратори
    public class ColorDecorator : UnitDecorator
    {
        public string Color { get; set; }

        public ColorDecorator(Unit unit, string color) : base(unit)
        {
            Color = color;
        }

        public override string GetInfo()
        {
            return $"{_unit.GetInfo()}, Колір: {Color}";
        }

        protected override Unit CreateDecoratedUnit(Unit unit)
        {
            return new ColorDecorator(unit, Color);
        }
    }

    public class HeightDecorator : UnitDecorator
    {
        public int Height { get; set; }

        public HeightDecorator(Unit unit, int height) : base(unit)
        {
            Height = height;
        }

        public override string GetInfo()
        {
            return $"{_unit.GetInfo()}, Зріст: {Height}см";
        }

        protected override Unit CreateDecoratedUnit(Unit unit)
        {
            return new HeightDecorator(unit, Height);
        }
    }

    public class ClothingDecorator : UnitDecorator
    {
        public string ClothingType { get; set; }

        public ClothingDecorator(Unit unit, string clothingType) : base(unit)
        {
            ClothingType = clothingType;
        }

        public override string GetInfo()
        {
            return $"{_unit.GetInfo()}, Одяг: {ClothingType}";
        }

        protected override Unit CreateDecoratedUnit(Unit unit)
        {
            return new ClothingDecorator(unit, ClothingType);
        }
    }
}