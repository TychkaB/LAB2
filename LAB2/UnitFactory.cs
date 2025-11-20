

namespace LAB2
{
    
        public interface IUnitFactory
        {
            Unit CreateWarrior();
            Unit CreateElf();
            Unit CreateDwarf();
        }
    
    public class UnitFactory : IUnitFactory
    {
        private Warrior _warriorPrototype;
        private Elf _elfPrototype;
        private Dwarf _dwarfPrototype;

        public UnitFactory()
        {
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