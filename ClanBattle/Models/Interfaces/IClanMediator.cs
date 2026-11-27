using ClanBattle.Models.ClanModel;
using ClanBattle.Models.Commands;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClanBattle.Models.Interfaces
{
    public interface IClanMediator
    {
        void SendCommand(ClanLeader sender, string targetSquadName, ClanCommandType command);
        void ExecuteUnitAction(IUnit unit, ClanCommandType command);
    }
}
