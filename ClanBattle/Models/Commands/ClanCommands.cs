using ClanBattle.Models.ClanModel;
using ClanBattle.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClanBattle.Models.Commands
{
    public enum ClanCommandType
    {
        Forward,
        Backward,
        Fight
    }

    public class CommandRequest
    {
        public string TargetSquadName { get; }
        public ClanCommandType Command { get; }

        public CommandRequest(string targetSquadName, ClanCommandType command)
        {
            TargetSquadName = targetSquadName;
            Command = command;
        }

        public string GetCommandLabel() => Command switch
        {
            ClanCommandType.Forward => "Вперед",
            ClanCommandType.Backward => "Назад",
            ClanCommandType.Fight => "Битися",
            _ => Command.ToString()
        };
    }

    public abstract class CommandHandlerBase : ICommandHandler
    {
        protected ICommandHandler? _next;

        public ICommandHandler SetNext(ICommandHandler next)
        {
            _next = next;
            return next;
        }

        public abstract void Handle(CommandRequest request);
    }

    public class UnitCommandHandler : CommandHandlerBase
    {
        private readonly IUnit _unit;
        private readonly IClanMediator _mediator;

        public UnitCommandHandler(IUnit unit, IClanMediator mediator)
        {
            _unit = unit;
            _mediator = mediator;
        }

        public override void Handle(CommandRequest request)
        {
            if (_unit.SquadName == request.TargetSquadName)
            {
                _mediator.ExecuteUnitAction(_unit, request.Command);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine($"[Ланцюжок] {_unit.TypeName} #{_unit.Id} ({_unit.SquadName}) — передає команду далі...");
                Console.ResetColor();
            }

            _next?.Handle(request);
        }
    }
}
