using ClanBattle.Models.ClanModel;
using ClanBattle.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClanBattle.Models.Mementos
{
    public class UnitSnapshot
    {
        public int UnitId { get; }
        public int X { get; }
        public int Y { get; }
        public IUnitState State { get; }

        public UnitSnapshot(int unitId, int x, int y, IUnitState state)
        {
            UnitId = unitId;
            X = x;
            Y = y;
            State = state;
        }
    }

    public class ClanMemento : IMemento
    {
        public string Name { get; }
        public DateTime CreatedAt { get; }
        public IReadOnlyList<UnitSnapshot> UnitSnapshots { get; }

        private readonly int _healthyCount;
        private readonly int _woundedCount;
        private readonly int _outOfBattleCount;

        public ClanMemento(string name, IEnumerable<UnitSnapshot> snapshots)
        {
            Name = name;
            CreatedAt = DateTime.Now;
            UnitSnapshots = snapshots.ToList().AsReadOnly();

            _healthyCount = UnitSnapshots.Count(u => u.State.StateName == "Здоровий");
            _woundedCount = UnitSnapshots.Count(u => u.State.StateName == "Поранений");
            _outOfBattleCount = UnitSnapshots.Count(u => u.State.IsOutOfBattle);
        }

        public string GetInfo()
        {
            return $"[{CreatedAt:HH:mm:ss}] «{Name}» — Здорових: {_healthyCount}, Поранених: {_woundedCount}, Вийшли з бою: {_outOfBattleCount}";
        }
    }

    public class CheckpointCaretaker
    {
        private readonly List<IMemento> _checkpoints = new();

        public bool HasCheckpoints => _checkpoints.Count > 0;

        public IReadOnlyList<IMemento> GetCheckpoints() => _checkpoints.AsReadOnly();

        public IMemento Save(Clan clan, string? customName = null)
        {
            string name = string.IsNullOrWhiteSpace(customName)
                ? $"Контрольна точка #{_checkpoints.Count + 1}"
                : customName.Trim();

            IMemento memento = clan.CreateMemento(name);
            _checkpoints.Add(memento);
            return memento;
        }

        public bool Restore(Clan clan, int index)
        {
            if (index < 0 || index >= _checkpoints.Count)
                return false;

            clan.Restore(_checkpoints[index]);
            return true;
        }

        public bool RestoreLast(Clan clan)
        {
            if (_checkpoints.Count == 0)
                return false;

            clan.Restore(_checkpoints[^1]);
            return true;
        }

        public void Clear()
        {
            _checkpoints.Clear();
        }
    }
}
