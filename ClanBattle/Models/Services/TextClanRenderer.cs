using ClanBattle.Models.ClanModel;
using ClanBattle.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClanBattle.Models.Services
{
    public class TextClanRenderer : IClanRenderer
    {
        public void RenderHeader(string title)
        {
            Console.WriteLine($"=== {title} (Текстовий вивід) ===\n");
        }

        public void RenderSquads(IEnumerable<Squad> squads, int fieldWidth, int fieldHeight, IUnit leaderUnit)
        {
            foreach (var squad in squads)
            {
                Console.WriteLine($"--- {squad.Name} | Позиція: {squad.FrontPosition} | Бійців: {squad.Units.Count} ---");
                foreach (var unit in squad.Units)
                {
                    string leaderMark = unit.Id == leaderUnit.Id ? " [ГЛАВА]" : "";
                    Console.WriteLine($"  {unit.GetFullInfo()}{leaderMark}");
                }
                Console.WriteLine();
            }
        }

        public void RenderLeader(ClanLeader leader)
        {
            Console.WriteLine("==========================================");
            Console.WriteLine($"ГЛАВА КЛАНУ ({leader.ClanName}): {leader.Title}");
            Console.WriteLine($"  Характеристики: {leader.Unit.GetFullInfo()}");
            Console.WriteLine($"  Бонус аури:     +{leader.CommandBonus}% до бойового духу клану");
            Console.WriteLine("==========================================");
        }
    }
}
