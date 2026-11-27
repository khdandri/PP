using System;
using System.Collections.Generic;
using System.Text;

namespace ClanBattle.Models.Interfaces
{
    public interface IMovement
    {
        string Name { get; }
        int Speed { get; }
        string Move();
    }
}
