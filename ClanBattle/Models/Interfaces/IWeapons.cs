using System;
using System.Collections.Generic;
using System.Text;

namespace ClanBattle.Models.Interfaces
{
    public interface IWeapons
    {
        string Name { get; }
        int Damage { get; }
        string Attack();
    }
}
