using ClanBattle.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClanBattle.Models.Units
{
    public class Warrior : Unit
    {
        public Warrior(IWeapons weapon, IMovement movement)
            : base("Воїн", 120, 'W', weapon, movement) { }

        public override Unit Clone()
        {
            return new Warrior(Weapon, Movement)
            {
                Id = Id,
                Position = new ICoordinates { x = Position.x, y = Position.y }
            };
        }
    }

    public class Elf : Unit
    {
        public Elf(IWeapons weapon, IMovement movement)
            : base("Ельф", 85, 'E', weapon, movement) { }

        public override Unit Clone()
        {
            return new Elf(Weapon, Movement)
            {
                Id = Id,
                Position = new ICoordinates { x = Position.x, y = Position.y }
            };
        }
    }

    public class Dwarf : Unit
    {
        public Dwarf(IWeapons weapon, IMovement movement)
            : base("Гном", 150, 'D', weapon, movement) { }

        public override Unit Clone()
        {
            return new Dwarf(Weapon, Movement)
            {
                Id = Id,
                Position = new ICoordinates { x = Position.x, y = Position.y }
            };
        }
    }
}
