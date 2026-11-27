using System;
using System.Collections.Generic;
using System.Text;

namespace ClanBattle.Models.Interfaces
{
    public interface IUnitFactory
    {
        string SquadName { get; }
        IWeapons CreateWeapon();
        IMovement CreateMovement();
        IUnit CreateUnit();
    }
}
