using System;
using System.Collections.Generic;
using static LAB2.Unites;

namespace LAB2
{
    // Implementor
    public interface IDisplayImplementor
    {
        string GetUnitDisplay(Unit unit, bool isLeader);
        string GetClanInfo(Clan clan);
    }

    // Concrete Implementors
    public class TextDisplayImplementor : IDisplayImplementor
    {
        public string GetUnitDisplay(Unit unit, bool isLeader)
        {
            string leaderMark = isLeader ? " [ГЛАВА КЛАНУ]" : "";
            return $"{unit.GetInfo()}{leaderMark}";
        }

        public string GetClanInfo(Clan clan)
        {
            return $"=== КЛАН: {clan.Name} ===";
        }
    }

    public class GraphicDisplayImplementor : IDisplayImplementor
    {
        public string GetUnitDisplay(Unit unit, bool isLeader)
        {
            string symbol = GetUnitSymbol(unit);
            string leaderSymbol = isLeader ? "👑" : "";
            return $"[{symbol}{leaderSymbol}] {unit.Name} - Позиція: ({unit.Position.X}, {unit.Position.Y})";
        }

        public string GetClanInfo(Clan clan)
        {
            return $"🎯 КЛАН: {clan.Name}";
        }

        private string GetUnitSymbol(Unit unit)
        {
            if (unit is Warrior) return "⚔";
            if (unit is Elf) return "🏹";
            if (unit is Dwarf) return "⛏";
            return "❓";
        }
    }

    // Abstraction
    public abstract class Display
    {
        protected IDisplayImplementor _implementor;

        protected Display(IDisplayImplementor implementor)
        {
            _implementor = implementor;
        }

        public abstract string DisplayClan(Clan clan);
    }

    // Refined Abstraction
    public class ClanDisplay : Display
    {
        public ClanDisplay(IDisplayImplementor implementor) : base(implementor) { }

        public override string DisplayClan(Clan clan)
        {
            var result = _implementor.GetClanInfo(clan) + "\n\n";

            result += $"=== ВОЇНИ ({clan.Warriors.Count}) ===\n";
            foreach (var warrior in clan.Warriors)
            {
                bool isLeader = clan.Leader?.LeaderUnit == warrior;
                result += _implementor.GetUnitDisplay(warrior, isLeader) + "\n";
            }

            result += $"\n=== ЕЛЬФИ ({clan.Elves.Count}) ===\n";
            foreach (var elf in clan.Elves)
            {
                bool isLeader = clan.Leader?.LeaderUnit == elf;
                result += _implementor.GetUnitDisplay(elf, isLeader) + "\n";
            }

            result += $"\n=== ГНОМИ ({clan.Dwarves.Count}) ===\n";
            foreach (var dwarf in clan.Dwarves)
            {
                bool isLeader = clan.Leader?.LeaderUnit == dwarf;
                result += _implementor.GetUnitDisplay(dwarf, isLeader) + "\n";
            }

            return result;
        }
    }
}