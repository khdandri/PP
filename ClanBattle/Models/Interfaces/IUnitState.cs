using System;
using System.Collections.Generic;
using System.Text;

namespace ClanBattle.Models.Interfaces
{
    public interface IUnitState
    {
        string StateName { get; }
        bool IsOutOfBattle { get; }
        string HandleForward(IUnit unit, Func<bool> tryMove, Random random);
        string HandleBackward(IUnit unit, Func<bool> tryMove);
        string HandleFight(IUnit unit, Random random);
    }
}
