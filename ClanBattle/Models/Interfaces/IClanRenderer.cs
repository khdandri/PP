using ClanBattle.Models.ClanModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClanBattle.Models.Interfaces
{
    public interface IClanRenderer
    {
        void RenderHeader(string title);
        void RenderSquads(IEnumerable<Squad> squads, int fieldWidth, int fieldHeight, IUnit leaderUnit);
        void RenderLeader(ClanLeader leader);
    }
}
