using ClanBattle.Models.ClanModel;
using ClanBattle.Models.Decorators;
using ClanBattle.Models.Factories;
using ClanBattle.Models.Interfaces;
using ClanBattle.Models.Mediators;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClanBattle.Models.Services
{
    public class ClanGenerator
    {
        private readonly Random _random = new();

        public Clan GenerateClan(string clanName, int minUnitsPerSquad = 3, int maxUnitsPerSquad = 7)
        {
            const int fieldWidth = 18;
            const int fieldHeight = 5;

            var clan = new Clan(clanName, fieldWidth, fieldHeight);

            var frontZones = new List<(string ZoneName, int MinX, int MaxX)>
            {
                ("Лівий фланг", 0, 5),
                ("Центр фронту", 6, 11),
                ("Правий фланг", 12, 17)
            };

            var factories = new List<IUnitFactory>
            {
                new WarriorFactory(),
                new ElfFactory(),
                new DwarfFactory()
            };

            factories = factories.OrderBy(_ => _random.Next()).ToList();

            var allUnits = new List<IUnit>();
            var occupiedCells = new HashSet<(int, int)>();
            int nextUnitId = 1;

            for (int i = 0; i < factories.Count; i++)
            {
                var factory = factories[i];
                var zone = frontZones[i];
                var squad = new Squad(factory.SquadName, zone.ZoneName);

                int unitCount = _random.Next(minUnitsPerSquad, maxUnitsPerSquad + 1);

                IUnit prototype = factory.CreateUnit();

                for (int j = 0; j < unitCount; j++)
                {
                    IUnit unit = prototype.Clone();
                    unit.Id = nextUnitId++;
                    unit.SquadName = squad.Name;
                    unit.Position = GenerateUniqueCoordinates(zone.MinX, zone.MaxX, 0, fieldHeight - 1, occupiedCells);

                    unit = ApplyRandomDecorators(unit); 

                    squad.Units.Add(unit);
                    allUnits.Add(unit);
                }

                clan.Squads.Add(squad);
            }

            // Випадковий вибір глави клану серед усіх гравців та ініціалізація Singleton
            IUnit chosenLeaderUnit = allUnits[_random.Next(allUnits.Count)];
            clan.Leader = ClanLeader.Initialize(clan.Name, chosenLeaderUnit);

            // Ініціалізуємо Mediator та будуємо ланцюжок відповідальності для загонів клану
            var mediator = new ClanBattleMediator(clan);
            clan.Mediator = mediator;
            clan.Leader.SetMediator(mediator);

            return clan;
        }

        private IUnit ApplyRandomDecorators(IUnit unit)
        {
            var colors = new (string Name, ConsoleColor Color)[]
            {
        ("Червоний", ConsoleColor.Red),
        ("Синій", ConsoleColor.Cyan),
        ("Зелений", ConsoleColor.Green),
        ("Пурпуровий", ConsoleColor.Magenta)
            };

            var clothingTypes = new[]
            {
        "Латні обладунки",
        "Ельфійський плащ",
        "Кольчуга",
        "Шкіряний жилет"
    };

            var selectedColor = colors[_random.Next(colors.Length)];
            int height = unit.TypeName switch
            {
                "Гном" => _random.Next(120, 146),
                "Ельф" => _random.Next(175, 201),
                _ => _random.Next(165, 191)
            };
            string clothing = clothingTypes[_random.Next(clothingTypes.Length)];

            IUnit decorated = new ColorDecorator(unit, selectedColor.Name, selectedColor.Color);
            decorated = new HeightDecorator(decorated, height);
            decorated = new ClothingDecorator(decorated, clothing);

            return decorated;
        }

        private ICoordinates GenerateUniqueCoordinates(int minX, int maxX, int minY, int maxY, HashSet<(int, int)> occupied)
        {
            while (true)
            {
                int x = _random.Next(minX, maxX + 1);
                int y = _random.Next(minY, maxY + 1);

                if (occupied.Add((x, y)))
                {
                    return new ICoordinates { x = x, y = y };
                }
            }
        }



    }
}
