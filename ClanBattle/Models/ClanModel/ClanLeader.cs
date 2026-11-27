using ClanBattle.Models.Commands;
using ClanBattle.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClanBattle.Models.ClanModel
{
    public sealed class ClanLeader
    {
        private static readonly Dictionary<string, ClanLeader> _instances = new();
        private static readonly object _lock = new();

        public string ClanName { get; }
        public IUnit Unit { get; }
        public string Title { get; }
        public int CommandBonus { get; }

        private ClanLeader(string clanName, IUnit unit, string title, int commandBonus)
        {
            ClanName = clanName;
            Unit = unit;
            Title = title;
            CommandBonus = commandBonus;
        }

        public static ClanLeader Initialize(string clanName, IUnit selectedUnit, string title = "Глава клану", int commandBonus = 15)
        {
            lock (_lock)
            {
                if (!_instances.TryGetValue(clanName, out var leader))
                {
                    leader = new ClanLeader(clanName, selectedUnit, title, commandBonus);
                    _instances[clanName] = leader;
                }

                return leader;
            }
        }

        public static ClanLeader GetInstance(string clanName)
        {
            lock (_lock)
            {
                if (_instances.TryGetValue(clanName, out var leader))
                {
                    return leader;
                }

                throw new InvalidOperationException($"Главу для клану \"{clanName}\" ще не ініціалізовано.");
            }
        }


        private IClanMediator? _mediator;

        public void SetMediator(IClanMediator mediator)
        {
            _mediator = mediator;
        }

        public void GiveCommand(string targetSquadName, ClanCommandType command)
        {
            if (_mediator == null)
                throw new InvalidOperationException($"Для глави клану \"{ClanName}\" не налаштовано медіатор.");

            _mediator.SendCommand(this, targetSquadName, command);
        }
        public static void Reset()
        {
            lock (_lock)
            {
                _instances.Clear();
            }
        }
    }
}
