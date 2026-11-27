using ClanBattle.Models.ClanModel;
using ClanBattle.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClanBattle.Models.Visualizers
{
    public abstract class ClanVisualizer
    {
        protected readonly Clan _clan;
        protected readonly IClanRenderer _renderer;

        protected ClanVisualizer(Clan clan, IClanRenderer renderer)
        {
            _clan = clan;
            _renderer = renderer;
        }

        public abstract void Display();
    }

    public class FullClanVisualizer : ClanVisualizer
    {
        public FullClanVisualizer(Clan clan, IClanRenderer renderer)
            : base(clan, renderer) { }

        public override void Display()
        {
            _renderer.RenderHeader($"КЛАН: {_clan.Name} — Повний склад");
            _renderer.RenderSquads(_clan.Squads, _clan.FieldWidth, _clan.FieldHeight, _clan.Leader.Unit);
            _renderer.RenderLeader(_clan.Leader);
        }
    }

    public class SquadVisualizer : ClanVisualizer
    {
        private readonly string _squadName;

        public SquadVisualizer(Clan clan, string squadName, IClanRenderer renderer)
            : base(clan, renderer)
        {
            _squadName = squadName;
        }

        public override void Display()
        {
            var filteredSquads = _clan.Squads.Where(s => s.Name == _squadName).ToList();
            _renderer.RenderHeader($"КЛАН: {_clan.Name} — Лише {_squadName}");
            _renderer.RenderSquads(filteredSquads, _clan.FieldWidth, _clan.FieldHeight, _clan.Leader.Unit);
        }
    }
}
