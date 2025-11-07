using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace LAB2
{
    // Клас для генерації клану
    public class ClanGenerator
    {
        private UnitFactory _unitFactory;
        private Random _random;

        public ClanGenerator()
        {
            _unitFactory = new UnitFactory();
            _random = new Random();
        }

        public Clan GenerateClan(string clanName)
        {
            var clan = new Clan { Name = clanName };

            // Генерація випадкової кількості юнітів (від 3 до 8 кожного типу)
            int warriorCount = _random.Next(3, 9);
            int elfCount = _random.Next(3, 9);
            int dwarfCount = _random.Next(3, 9);

            // Створення воїнів
            for (int i = 0; i < warriorCount; i++)
            {
                var warrior = _unitFactory.CreateWarrior();
                warrior.Position = new Point(_random.Next(0, 100), _random.Next(0, 100));
                clan.Warriors.Add(warrior);
            }

            // Створення ельфів
            for (int i = 0; i < elfCount; i++)
            {
                var elf = _unitFactory.CreateElf();
                elf.Position = new Point(_random.Next(0, 100), _random.Next(0, 100));
                clan.Elves.Add(elf);
            }

            // Створення гномів
            for (int i = 0; i < dwarfCount; i++)
            {
                var dwarf = _unitFactory.CreateDwarf();
                dwarf.Position = new Point(_random.Next(0, 100), _random.Next(0, 100));
                clan.Dwarves.Add(dwarf);
            }

            // Обрати випадкового главу клану
            SelectClanLeader(clan);

            return clan;
        }

        private void SelectClanLeader(Clan clan)
        {
            var allUnits = clan.GetAllUnits();
            if (allUnits.Count > 0)
            {
                var leaderUnit = allUnits[_random.Next(0, allUnits.Count)];
                ClanLeader.Instance.SetLeader(leaderUnit);
                clan.Leader = ClanLeader.Instance;
            }
        }
    }
}
