using System;
using System.Collections.Generic;
using System.Text;
using ClanBattle.Models.Commands;

namespace ClanBattle.Models.Interfaces
{
    public interface ICommandHandler
    {
        ICommandHandler SetNext(ICommandHandler next);
        void Handle(CommandRequest request);
    }
}
