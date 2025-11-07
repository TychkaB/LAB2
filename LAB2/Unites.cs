using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB2
{
    internal class Unites
    {
        // Воїн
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
                    Position = this.Position
                };
            }
        }

        // Ельф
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
                    Position = this.Position
                };
            }
        }

        // Гном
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
                    Position = this.Position
                };
            }
        }
    }
}
