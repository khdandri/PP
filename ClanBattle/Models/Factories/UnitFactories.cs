using ClanBattle.Models.Equipment;
using ClanBattle.Models.Interfaces;
using ClanBattle.Models.Movement;
using ClanBattle.Models.Units;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClanBattle.Models.Factories
{
    public class WarriorFactory : IUnitFactory
    {
        public string SquadName => "Загін воїнів";
        public IWeapons CreateWeapon() => new Sword();
        public IMovement CreateMovement() => new Marching();
        public IUnit CreateUnit() => new Warrior(CreateWeapon(), CreateMovement());
    }

    public class ElfFactory : IUnitFactory
    {
        public string SquadName => "Загін ельфів";
        public IWeapons CreateWeapon() => new Bow();
        public IMovement CreateMovement() => new AgileRun();
        public IUnit CreateUnit() => new Elf(CreateWeapon(), CreateMovement());
    }

    public class DwarfFactory : IUnitFactory
    {
        public string SquadName => "Загін гномів";
        public IWeapons CreateWeapon() => new Axe();
        public IMovement CreateMovement() => new HeavyStride();
        public IUnit CreateUnit() => new Dwarf(CreateWeapon(), CreateMovement());
    }
}
