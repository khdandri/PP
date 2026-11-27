using ClanBattle.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClanBattle.Models.ClanModel
{
    public class Squad
    {
        public string Name { get; }
        public string FrontPosition { get; }
        public List<IUnit> Units { get; } = new List<IUnit>();
        public bool HasActiveUnits => Units.Any(u => !u.State.IsOutOfBattle);
        public Squad(string name, string frontPosition)
        {
            Name = name;
            FrontPosition = frontPosition;
            Units = new List<IUnit>();
        }
    }
}
