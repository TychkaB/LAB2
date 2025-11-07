using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
namespace LAB2
{
   

    // Базовий клас для всіх юнітів
    public abstract class Unit
    {
        public string Name { get; protected set; }
        public string Weapon { get; protected set; }
        public string MovementType { get; protected set; }
        public int Health { get; set; }
        public int Damage { get; set; }
        public Point Position { get; set; }

        public abstract Unit Clone();

        public virtual string GetInfo()
        {
            return $"{Name} | Зброя: {Weapon} | Переміщення: {MovementType} | Здоров'я: {Health} | Урон: {Damage} | Позиція: ({Position.X}, {Position.Y})";
        }
    }

    // Інтерфейс для фабрики юнітів
    public interface IUnitFactory
    {
        Unit CreateWarrior();
        Unit CreateElf();
        Unit CreateDwarf();
    }

    // Базовий клас для клану
    public class Clan
    {
        public string Name { get; set; }
        public List<Unit> Warriors { get; set; }
        public List<Unit> Elves { get; set; }
        public List<Unit> Dwarves { get; set; }
        public ClanLeader Leader { get; set; }

        public Clan()
        {
            Warriors = new List<Unit>();
            Elves = new List<Unit>();
            Dwarves = new List<Unit>();
        }

        public List<Unit> GetAllUnits()
        {
            var allUnits = new List<Unit>();
            allUnits.AddRange(Warriors);
            allUnits.AddRange(Elves);
            allUnits.AddRange(Dwarves);
            return allUnits;
        }
    }
}
