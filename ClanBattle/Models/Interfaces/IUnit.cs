using System;
using System.Collections.Generic;
using System.Text;

namespace ClanBattle.Models.Interfaces
{
    public interface IUnit : IPrototype<IUnit>
    {
        int Id { get; set; }
        string TypeName { get; }
        int Health { get; }
        char MapSymbol { get; }
        ConsoleColor DisplayColor { get; }
        IWeapons Weapon { get; }          
        IMovement Movement { get; }
        ICoordinates Position { get; set; }
        string SquadName { get; set; }
        IUnitState State { get; set; }
        string GetFullInfo();
        string PerformMove(string direction, bool moved);
        string PerformAttack();
    }
}
