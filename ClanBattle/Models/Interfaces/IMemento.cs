using System;
using System.Collections.Generic;
using System.Text;

namespace ClanBattle.Models.Interfaces
{
    public interface IMemento
    {
        string Name { get; }
        DateTime CreatedAt { get; }
        string GetInfo();
    }
}
