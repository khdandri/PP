using ClanBattle.Models.Interfaces;
using ClanBattle.Models.Mementos;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClanBattle.Models.ClanModel
{
    public class Clan
    {
        public string Name { get; }
        public int FieldWidth { get; }
        public int FieldHeight { get; }
        public List<Squad> Squads { get; }
        public ClanLeader Leader { get; set; } = null!;
        public IClanMediator Mediator { get; set; } = null!;

        public Clan(string name, int fieldWidth, int fieldHeight)
        {
            Name = name;
            FieldWidth = fieldWidth;
            FieldHeight = fieldHeight;
            Squads = new List<Squad>();
        }

        public IMemento CreateMemento(string checkpointName)
        {
            var snapshots = Squads
                .SelectMany(s => s.Units)
                .Select(u => new UnitSnapshot(u.Id, u.Position.x, u.Position.y, u.State))
                .ToList();

            return new ClanMemento(checkpointName, snapshots);
        }

        public void Restore(IMemento memento)
        {
            if (memento is not ClanMemento clanMemento)
                throw new ArgumentException("Невідомий формат контрольної точки.", nameof(memento));

            var unitsById = Squads
                .SelectMany(s => s.Units)
                .ToDictionary(u => u.Id);

            foreach (var snapshot in clanMemento.UnitSnapshots)
            {
                if (unitsById.TryGetValue(snapshot.UnitId, out var unit))
                {
                    unit.Position.x = snapshot.X;
                    unit.Position.y = snapshot.Y;
                    unit.State = snapshot.State;
                }
            }
        }
    }
}
