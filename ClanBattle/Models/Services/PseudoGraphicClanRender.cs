using ClanBattle.Models.ClanModel;
using ClanBattle.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClanBattle.Models.Services
{
    public class PseudoGraphicClanRenderer : IClanRenderer
    {
        public void RenderHeader(string title)
        {
            Console.WriteLine($"=== {title} (Псевдографічний вивід) ===\n");
        }

        public void RenderSquads(IEnumerable<Squad> squads, int fieldWidth, int fieldHeight, IUnit leaderUnit)
        {
            var grid = new IUnit?[fieldHeight, fieldWidth];

            foreach (var squad in squads)
            {
                Console.WriteLine($"{squad.FrontPosition}: {squad.Name} ({squad.Units.Count} бійців)");
                foreach (var unit in squad.Units)
                {
                    grid[unit.Position.y, unit.Position.x] = unit;
                }
            }

            Console.WriteLine();
            Console.WriteLine("┌" + new string('─', fieldWidth * 3) + "┐");

            for (int y = 0; y < fieldHeight; y++)
            {
                Console.Write("│");
                for (int x = 0; x < fieldWidth; x++)
                {
                    var unit = grid[y, x];
                    if (unit == null)
                    {
                        Console.Write(" . ");
                    }
                    else if (unit.State.IsOutOfBattle)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkGray;
                        Console.Write(unit.Id == leaderUnit.Id ? "*x*" : "[x]");
                        Console.ResetColor();
                    }
                    else if (unit.Id == leaderUnit.Id)
                    {
                        Console.ForegroundColor = unit.State.StateName == "Поранений" ? ConsoleColor.DarkYellow : ConsoleColor.Yellow;
                        Console.Write($"*{unit.MapSymbol}*");
                        Console.ResetColor();
                    }
                    else if (unit.State.StateName == "Поранений")
                    {
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        Console.Write($"!{unit.MapSymbol}!");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.ForegroundColor = unit.DisplayColor;
                        Console.Write($"[{unit.MapSymbol}]");
                        Console.ResetColor();
                    }
                }
                Console.WriteLine("│");
            }

            Console.WriteLine("└" + new string('─', fieldWidth * 3) + "┘");
            Console.WriteLine("Легенда: [W]/[E]/[D] - здоровий, !X! - поранений, [x] - вийшов з бою, *X* - Глава, . - пусто\n");
        }

        public void RenderLeader(ClanLeader leader)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("╔══════════════════════════════════════════╗");
            Console.WriteLine($"║ ГЛАВА КЛАНУ: {leader.ClanName,-27} ║");
            Console.WriteLine("╚══════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine($"  {leader.Unit.GetFullInfo()}");
            Console.WriteLine($"  Бонус аури: +{leader.CommandBonus}% до бойового духу\n");
        }
    }
}
