using System;
using System.Collections.Generic;
using System.Text;

namespace ClanBattle.Models.Interfaces
{
    public interface IPrototype<out T>
    {
        T Clone();
    }
}
