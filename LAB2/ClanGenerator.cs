using System;
using System.Collections.Generic;
using System.Windows;

namespace LAB2
{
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

            int warriorCount = _random.Next(3, 9);
            int elfCount = _random.Next(3, 9);
            int dwarfCount = _random.Next(3, 9);

            CreateUnits(clan.Warriors, warriorCount, () => _unitFactory.CreateWarrior());
            CreateUnits(clan.Elves, elfCount, () => _unitFactory.CreateElf());
            CreateUnits(clan.Dwarves, dwarfCount, () => _unitFactory.CreateDwarf());

            SelectClanLeader(clan);

            return clan;
        }

        private void CreateUnits(List<Unit> unitList, int count, Func<Unit> createUnit)
        {
            for (int i = 0; i < count; i++)
            {
                var unit = createUnit();
                unit.Position = new Point(_random.Next(10, 90), _random.Next(10, 90));
                unitList.Add(unit);
            }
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