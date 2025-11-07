using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static LAB2.Unites;

namespace LAB2
{
    // Конкретна фабрика юнітів
    public class UnitFactory : IUnitFactory
    {
        private Warrior _warriorPrototype;
        private Elf _elfPrototype;
        private Dwarf _dwarfPrototype;

        public UnitFactory()
        {
            // Створюємо прототипи для кожного типу юніта
            _warriorPrototype = new Warrior();
            _elfPrototype = new Elf();
            _dwarfPrototype = new Dwarf();
        }

        public Unit CreateWarrior()
        {
            return _warriorPrototype.Clone();
        }

        public Unit CreateElf()
        {
            return _elfPrototype.Clone();
        }

        public Unit CreateDwarf()
        {
            return _dwarfPrototype.Clone();
        }
    }
}
