using System;
using System.Collections.Generic;
using System.Linq;

namespace LAB2
{
    // Базовий обробник
    public abstract class CommandHandler
    {
        protected CommandHandler _nextHandler;

        public CommandHandler SetNext(CommandHandler handler)
        {
            _nextHandler = handler;
            return handler;
        }

        public virtual void HandleCommand(Command command, List<Unit> units)
        {
            _nextHandler?.HandleCommand(command, units);
        }
    }

    // Конкретні обробники
    public class WarriorHandler : CommandHandler
    {
        public override void HandleCommand(Command command, List<Unit> units)
        {
            var warriors = units.OfType<Warrior>().ToList();

            if (warriors.Count > 0)
            {
                Console.WriteLine($"⚔ Воїни ({warriors.Count}) отримали команду: {command.Type}");
                foreach (var warrior in warriors)
                {
                    warrior.ExecuteCommand(command);
                }
            }
            base.HandleCommand(command, units);
        }
    }

    public class ElfHandler : CommandHandler
    {
        public override void HandleCommand(Command command, List<Unit> units)
        {
            var elves = units.OfType<Elf>().ToList();

            if (elves.Count > 0)
            {
                Console.WriteLine($"🏹 Ельфи ({elves.Count}) отримали команду: {command.Type}");
                foreach (var elf in elves)
                {
                    elf.ExecuteCommand(command);
                }
            }
            base.HandleCommand(command, units);
        }
    }

    public class DwarfHandler : CommandHandler
    {
        public override void HandleCommand(Command command, List<Unit> units)
        {
            var dwarves = units.OfType<Dwarf>().ToList();

            if (dwarves.Count > 0)
            {
                Console.WriteLine($"⛏ Гноми ({dwarves.Count}) отримали команду: {command.Type}");
                foreach (var dwarf in dwarves)
                {
                    dwarf.ExecuteCommand(command);
                }
            }
            base.HandleCommand(command, units);
        }
    }
}