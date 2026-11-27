using ClanBattle.Models.ClanModel;
using ClanBattle.Models.Commands;
using ClanBattle.Models.Interfaces;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClanBattle.Models.Mediators
{
    public class ClanBattleMediator : IClanMediator
    {
        private readonly Clan _clan;
        private readonly ICommandHandler? _chainHead;
        private readonly Random _random = new();

        public ClanBattleMediator(Clan clan)
        {
            _clan = clan;
            _chainHead = BuildCommandChain();
        }

        private ICommandHandler? BuildCommandChain()
        {
            var allUnits = _clan.Squads
                .SelectMany(s => s.Units)
                .OrderBy(u => u.Id)
                .ToList();

            if (allUnits.Count == 0)
                return null;

            ICommandHandler head = new UnitCommandHandler(allUnits[0], this);
            ICommandHandler current = head;

            for (int i = 1; i < allUnits.Count; i++)
            {
                current = current.SetNext(new UnitCommandHandler(allUnits[i], this));
            }

            return head;
        }

        public void SendCommand(ClanLeader sender, string targetSquadName, ClanCommandType command)
        {
            var request = new CommandRequest(targetSquadName, command);

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[Медіатор] {sender.Title} клану \"{sender.ClanName}\" ({sender.Unit.TypeName} #{sender.Unit.Id}) " +
                              $"віддає команду \"{request.GetCommandLabel()}\" загону \"{targetSquadName}\".");
            Console.WriteLine("Передача команди по ланцюжку від першого гравця до останнього:\n");
            Console.ResetColor();

            _chainHead?.Handle(request);
        }

        public void ExecuteUnitAction(IUnit unit, ClanCommandType command)
        {
            string log = command switch
            {
                ClanCommandType.Forward => unit.State.HandleForward(unit, () => TryMoveUnit(unit, -1), _random),
                ClanCommandType.Backward => unit.State.HandleBackward(unit, () => TryMoveUnit(unit, 1)),
                ClanCommandType.Fight => unit.State.HandleFight(unit, _random),
                _ => string.Empty
            };

            Console.ForegroundColor = unit.State.StateName switch
            {
                "Поранений" => ConsoleColor.DarkYellow,
                "Вийшов з бою" => ConsoleColor.Red,
                _ => ConsoleColor.Green
            };

            Console.WriteLine("  " + log);
            Console.ResetColor();
        }

        private bool TryMoveUnit(IUnit unit, int deltaY)
        {
            int targetX = unit.Position.x;
            int targetY = unit.Position.y + deltaY;

            bool canMove = targetY >= 0
                           && targetY < _clan.FieldHeight
                           && !IsCellOccupied(targetX, targetY);

            if (canMove)
            {
                unit.Position.y = targetY;
            }

            return canMove;
        }

        private bool IsCellOccupied(int x, int y)
        {
            return _clan.Squads
                .SelectMany(s => s.Units)
                .Any(u => u.Position.x == x && u.Position.y == y);
        }
    }
}
